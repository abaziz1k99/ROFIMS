"""POST /enroll/{employee_id} — enroll one or more face photos for an employee."""

from __future__ import annotations

import logging

from fastapi import (
    APIRouter,
    Depends,
    File,
    Form,
    HTTPException,
    Request,
    UploadFile,
    status,
)
from sqlalchemy.orm import Session

from api.auth import require_auth
from api.schemas import EnrollResponse, PhotoEnrollResult
from config import settings
from database.connection import get_db
from services.enrollment_service import (
    EnrollmentError,
    EnrollmentService,
    MaxPhotosError,
    PhotoInput,
)
from utils.image_utils import decode_image, validate_upload

logger = logging.getLogger(__name__)

router = APIRouter(tags=["enrollment"])

_ALLOWED_SOURCES = {"enrollment", "id_card", "manual"}


def get_enrollment_service(request: Request) -> EnrollmentService:
    """Return the process-wide EnrollmentService built at app startup."""
    service = getattr(request.app.state, "enrollment_service", None)
    if service is None:  # pragma: no cover - startup guarantees this
        raise HTTPException(
            status_code=status.HTTP_503_SERVICE_UNAVAILABLE,
            detail="Enrollment service not initialized.",
        )
    return service


@router.post(
    "/enroll/{employee_id}",
    response_model=EnrollResponse,
    status_code=status.HTTP_201_CREATED,
    summary="Enroll face photo(s) for an employee",
)
async def enroll(
    request: Request,
    employee_id: int,
    files: list[UploadFile] = File(..., description="One or more face images."),
    source: str = Form("enrollment", description="enrollment | id_card | manual"),
    db: Session = Depends(get_db),
    service: EnrollmentService = Depends(get_enrollment_service),
    _: dict = Depends(require_auth),
) -> EnrollResponse:
    """Detect, quality-check, embed, and store face photos for an employee.

    ``employee_id`` is the ROFIMS ``EmployeeInfo.EmployeeID``. FaceDB does not
    validate that the employee exists — the caller must pass a valid id.

    Each photo is processed independently: good photos are enrolled and weak
    ones are reported with a reason (partial success). The FAISS index is
    updated incrementally.

    Raises:
        HTTPException 409: employee already at the photo limit.
        HTTPException 413: a file is empty or too large.
        HTTPException 422: a file is not a valid/allowed image.
        HTTPException 500: storage or index error.
    """
    if source not in _ALLOWED_SOURCES:
        raise HTTPException(
            status_code=status.HTTP_422_UNPROCESSABLE_ENTITY,
            detail=f"source must be one of {sorted(_ALLOWED_SOURCES)}.",
        )
    if not files:
        raise HTTPException(
            status_code=status.HTTP_422_UNPROCESSABLE_ENTITY,
            detail="At least one image file is required.",
        )

    # Read + validate + decode every upload before touching the DB/index.
    inputs: list[PhotoInput] = []
    for upload in files:
        raw = await upload.read()
        validate_upload(
            filename=upload.filename or "upload",
            content=raw,
            allowed_types=settings.ALLOWED_IMAGE_TYPES,
            max_bytes=settings.max_image_size_bytes,
        )
        image_bgr = decode_image(raw)
        inputs.append(
            PhotoInput(
                filename=upload.filename or "upload",
                raw_bytes=raw,
                image_bgr=image_bgr,
                source=source,
            )
        )

    # Delegate to the service; translate domain errors → HTTP.
    try:
        outcome = service.enroll(db=db, employee_id=employee_id, photos=inputs)
    except MaxPhotosError as exc:
        raise HTTPException(
            status_code=status.HTTP_409_CONFLICT, detail=str(exc)
        ) from exc
    except EnrollmentError as exc:
        logger.exception("Enrollment failed")
        raise HTTPException(
            status_code=status.HTTP_500_INTERNAL_SERVER_ERROR,
            detail="Enrollment failed due to an internal error.",
        ) from exc

    return EnrollResponse(
        employee_id=outcome.employee_id,
        photos_enrolled=outcome.photos_enrolled,
        photos_rejected=outcome.photos_rejected,
        quality_scores=[round(q, 4) for q in outcome.quality_scores],
        results=[
            PhotoEnrollResult(
                photo_id=o.photo_id,
                filename=o.filename,
                quality_score=o.quality_score,
                enrolled=o.enrolled,
                reason=o.reason,
            )
            for o in outcome.outcomes
        ],
    )
