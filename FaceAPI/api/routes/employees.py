"""Employee-face management + photo deletion + admin token issuance.

Identity is the ROFIMS ``EmployeeInfo.EmployeeID`` (an ``int``). FaceDB owns no
employee master data, so there are no create/update endpoints — an employee's
faces simply come into existence on first enrollment.

Routes:
    POST   /token                                           → obtain a JWT
    GET    /employees/{employee_id}                         → enrolled photo count
    GET    /employees/{employee_id}/photos                  → list enrolled photos
    GET    /employees/{employee_id}/photos/{photo_id}/image → stream a photo's bytes
    DELETE /employees/{employee_id}                         → purge all faces + vectors
    DELETE /employees/{employee_id}/photos/{photo_id}       → delete a photo + FAISS purge
"""

from __future__ import annotations

import logging
import mimetypes
import uuid
from pathlib import Path

from fastapi import APIRouter, Depends, HTTPException, Request, status
from fastapi.responses import FileResponse
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from api.auth import authenticate_admin, create_access_token, require_auth
from api.schemas import (
    DeletePhotoResponse,
    EmployeeFacesOut,
    LoginRequest,
    PhotoOut,
    Token,
)
from core.faiss_index import FaissIndex
from database.connection import get_db
from database.models import EmployeePhoto

logger = logging.getLogger(__name__)

router = APIRouter(tags=["employees"])


def get_faiss_index(request: Request) -> FaissIndex:
    """Return the process-wide FAISS index built at app startup."""
    index = getattr(request.app.state, "faiss_index", None)
    if index is None:  # pragma: no cover - startup guarantees this
        raise HTTPException(
            status_code=status.HTTP_503_SERVICE_UNAVAILABLE,
            detail="Index not initialized.",
        )
    return index


def _parse_uuid(value: str, what: str) -> uuid.UUID:
    """Parse a UUID string or raise 404 with a friendly message."""
    try:
        return uuid.UUID(value)
    except (ValueError, AttributeError) as exc:
        raise HTTPException(
            status_code=status.HTTP_404_NOT_FOUND,
            detail=f"{what} not found (invalid id).",
        ) from exc


def _photo_count(db: Session, employee_id: int) -> int:
    """Count an employee's active photos."""
    return int(
        db.execute(
            select(func.count())
            .select_from(EmployeePhoto)
            .where(
                EmployeePhoto.employee_id == employee_id,
                EmployeePhoto.is_active == True,  # noqa: E712
            )
        ).scalar_one()
    )


# --------------------------------------------------------------------- auth
@router.post("/token", response_model=Token, tags=["auth"], summary="Obtain a JWT")
async def login(payload: LoginRequest) -> Token:
    """Exchange admin credentials for a signed JWT bearer token.

    Raises:
        HTTPException 401: invalid credentials.
    """
    if not authenticate_admin(payload.username, payload.password):
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="Invalid username or password.",
            headers={"WWW-Authenticate": "Bearer"},
        )
    token, expires_in = create_access_token(subject=payload.username)
    return Token(access_token=token, expires_in=expires_in)


# --------------------------------------------------------------------- read
@router.get(
    "/employees/{employee_id}",
    response_model=EmployeeFacesOut,
    summary="Get an employee's enrolled photo count",
)
async def get_employee(
    employee_id: int,
    db: Session = Depends(get_db),
    _: dict = Depends(require_auth),
) -> EmployeeFacesOut:
    """Return the number of active enrolled photos for an employee.

    Always 200, even with zero photos — FaceDB does not know whether an
    EmployeeID exists in ROFIMS, only how many faces it has enrolled here.
    """
    return EmployeeFacesOut(
        employee_id=employee_id,
        photo_count=_photo_count(db, employee_id),
    )


@router.get(
    "/employees/{employee_id}/photos",
    response_model=list[PhotoOut],
    summary="List an employee's enrolled photos",
)
async def list_employee_photos(
    employee_id: int,
    db: Session = Depends(get_db),
    _: dict = Depends(require_auth),
) -> list[PhotoOut]:
    """List an employee's active enrolled photos (without embedding bytes)."""
    photos = (
        db.execute(
            select(EmployeePhoto)
            .where(
                EmployeePhoto.employee_id == employee_id,
                EmployeePhoto.is_active == True,  # noqa: E712
            )
            .order_by(EmployeePhoto.created_at.desc())
        )
        .scalars()
        .all()
    )
    return [PhotoOut.model_validate(p) for p in photos]


@router.get(
    "/employees/{employee_id}/photos/{photo_id}/image",
    summary="Stream an enrolled photo's image bytes",
)
async def get_employee_photo_image(
    employee_id: int,
    photo_id: str,
    db: Session = Depends(get_db),
    _: dict = Depends(require_auth),
) -> FileResponse:
    """Return the stored image file for one enrolled photo.

    Validates that the photo exists, is active, and belongs to the given
    employee before serving the file from local disk.

    Raises:
        HTTPException 404: photo not found / not owned / file missing on disk.
    """
    pid = _parse_uuid(photo_id, "Photo")
    photo = db.get(EmployeePhoto, pid)
    if photo is None or photo.employee_id != employee_id or not photo.is_active:
        raise HTTPException(
            status_code=status.HTTP_404_NOT_FOUND,
            detail="Photo not found for this employee.",
        )

    path = Path(photo.photo_path)
    if not path.is_file():
        raise HTTPException(
            status_code=status.HTTP_404_NOT_FOUND,
            detail="Image file is missing on the server.",
        )

    media_type = mimetypes.guess_type(str(path))[0] or "application/octet-stream"
    return FileResponse(path, media_type=media_type)


# ------------------------------------------------------------------- delete
@router.delete(
    "/employees/{employee_id}",
    status_code=status.HTTP_200_OK,
    summary="Delete all of an employee's faces (and purge their vectors)",
)
async def delete_employee(
    employee_id: int,
    db: Session = Depends(get_db),
    index: FaissIndex = Depends(get_faiss_index),
    _: dict = Depends(require_auth),
) -> dict:
    """Soft-delete all of an employee's photos and purge their FAISS vectors.

    The photo rows are kept (``is_active = 0``) so historical RecognitionLog
    references remain meaningful; only the searchable vectors are removed.

    Raises:
        HTTPException 404: employee has no enrolled photos.
    """
    photos = (
        db.execute(
            select(EmployeePhoto).where(
                EmployeePhoto.employee_id == employee_id,
                EmployeePhoto.is_active == True,  # noqa: E712
            )
        )
        .scalars()
        .all()
    )
    if not photos:
        raise HTTPException(
            status_code=status.HTTP_404_NOT_FOUND,
            detail="No enrolled faces found for this employee.",
        )

    for photo in photos:
        photo.is_active = False
    db.commit()

    removed = index.remove_employee(str(employee_id))
    index.save()
    logger.info("Deleted employee %s; purged %d vectors", employee_id, removed)
    return {
        "employee_id": employee_id,
        "deleted": True,
        "faiss_vectors_removed": removed,
    }


@router.delete(
    "/employees/{employee_id}/photos/{photo_id}",
    response_model=DeletePhotoResponse,
    summary="Delete a single enrolled photo",
)
async def delete_photo(
    employee_id: int,
    photo_id: str,
    db: Session = Depends(get_db),
    index: FaissIndex = Depends(get_faiss_index),
    _: dict = Depends(require_auth),
) -> DeletePhotoResponse:
    """Delete one enrolled photo and remove its vector(s) from FAISS.

    Uses incremental ``remove_ids`` (no full index rebuild).

    Raises:
        HTTPException 404: photo not found / not owned by this employee.
    """
    pid = _parse_uuid(photo_id, "Photo")

    photo = db.get(EmployeePhoto, pid)
    if photo is None or photo.employee_id != employee_id:
        raise HTTPException(
            status_code=status.HTTP_404_NOT_FOUND,
            detail="Photo not found for this employee.",
        )

    db.delete(photo)
    db.commit()

    removed = index.remove_photo(photo_id)
    index.save()

    remaining = _photo_count(db, employee_id)
    logger.info(
        "Deleted photo %s (employee %s); purged %d vectors; %d remain",
        photo_id, employee_id, removed, remaining,
    )
    return DeletePhotoResponse(
        photo_id=photo_id,
        deleted=True,
        faiss_vectors_removed=removed,
        remaining_photos=remaining,
    )
