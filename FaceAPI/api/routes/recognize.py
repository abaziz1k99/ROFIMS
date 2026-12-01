"""POST /recognize — identify the most prominent face in an uploaded image.

Responsibilities of this layer (thin):
    * accept and validate the upload (type, size),
    * decode and (optionally) persist the query frame,
    * delegate to :class:`RecognitionService`,
    * translate domain errors → HTTP status codes,
    * shape the Pydantic response.

All heavy lifting lives in the service / core layers.
"""

from __future__ import annotations

import logging
import uuid
from pathlib import Path

import aiofiles
from fastapi import APIRouter, Depends, File, Form, HTTPException, Request, UploadFile, status
from sqlalchemy.orm import Session

from api.auth import require_auth
from api.schemas import CandidateOut, RecognitionResponse
from config import settings
from database.connection import get_db
from services.recognition_service import (
    NoFaceError,
    RecognitionError,
    RecognitionService,
)
from utils.image_utils import decode_image, validate_upload

logger = logging.getLogger(__name__)

router = APIRouter(tags=["recognition"])

_ALLOWED_SOURCES = {"cctv", "manual", "portal"}


def get_recognition_service(request: Request) -> RecognitionService:
    """Return the process-wide RecognitionService built at app startup.

    The service (with its loaded embedder + FAISS index) is stored on
    ``app.state`` so the expensive models load exactly once.
    """
    service = getattr(request.app.state, "recognition_service", None)
    if service is None:  # pragma: no cover - startup guarantees this
        raise HTTPException(
            status_code=status.HTTP_503_SERVICE_UNAVAILABLE,
            detail="Recognition service not initialized.",
        )
    return service


@router.post(
    "/recognize",
    response_model=RecognitionResponse,
    status_code=status.HTTP_200_OK,
    summary="Recognize a face from a single image",
)
async def recognize(
    request: Request,
    file: UploadFile = File(..., description="Query image (jpg/png/webp)."),
    source_type: str = Form("manual", description="cctv | manual | portal"),
    db: Session = Depends(get_db),
    service: RecognitionService = Depends(get_recognition_service),
    _: dict = Depends(require_auth),
) -> RecognitionResponse:
    """Identify an employee from an uploaded face image.

    Returns 200 with ``matched=false`` when the best candidate is below the
    configured cosine threshold — that is a valid (audited) outcome, not an
    error. Genuine failures map to 4xx/5xx as documented below.

    Raises:
        HTTPException 400: no face detected in the image.
        HTTPException 422: invalid/corrupt image format.
        HTTPException 413: file exceeds the size limit.
        HTTPException 500: vector-search or database error.
    """
    if source_type not in _ALLOWED_SOURCES:
        raise HTTPException(
            status_code=status.HTTP_422_UNPROCESSABLE_ENTITY,
            detail=f"source_type must be one of {sorted(_ALLOWED_SOURCES)}.",
        )

    # 1) Read + validate the upload (extension, magic bytes, size).
    raw = await file.read()
    validate_upload(
        filename=file.filename or "upload",
        content=raw,
        allowed_types=settings.ALLOWED_IMAGE_TYPES,
        max_bytes=settings.max_image_size_bytes,
    )

    # 2) Decode to a BGR ndarray.
    image_bgr = decode_image(raw)

    # 3) Persist the query frame for the audit trail (best-effort).
    query_path = await _save_query_image(raw, file.filename)

    # 4) Delegate to the service and translate domain errors.
    try:
        result = service.recognize(
            db=db,
            image_bgr=image_bgr,
            query_image_path=query_path,
            source_type=source_type,
        )
    except NoFaceError as exc:
        raise HTTPException(
            status_code=status.HTTP_400_BAD_REQUEST, detail=str(exc)
        ) from exc
    except RecognitionError as exc:
        logger.exception("Recognition failed")
        raise HTTPException(
            status_code=status.HTTP_500_INTERNAL_SERVER_ERROR,
            detail="Recognition failed due to an internal error.",
        ) from exc

    # 5) Shape the response.
    return RecognitionResponse(
        matched=result.matched,
        employee_id=result.employee_id,
        confidence=result.confidence,
        matched_photo_path=result.matched_photo_path,
        processing_ms=result.processing_ms,
        threshold=settings.RECOGNITION_THRESHOLD,
        log_id=result.log_id,
        candidates=[
            CandidateOut(
                employee_id=c.employee_id,
                confidence=round(c.confidence, 4),
            )
            for c in result.candidates
        ],
    )


async def _save_query_image(raw: bytes, filename: str | None) -> str:
    """Save the query frame under the photo storage root; return its path.

    Stored under ``<PHOTO_STORAGE_PATH>/queries/`` with a UUID name to avoid
    collisions and path-traversal from the client-supplied filename.
    """
    suffix = Path(filename or "").suffix.lower() or ".jpg"
    queries_dir = settings.PHOTO_STORAGE_PATH / "queries"
    queries_dir.mkdir(parents=True, exist_ok=True)
    out_path = queries_dir / f"{uuid.uuid4().hex}{suffix}"
    async with aiofiles.open(out_path, "wb") as fh:
        await fh.write(raw)
    return str(out_path)
