"""Business logic for the /enroll flow.

For each uploaded photo of an employee:
    detect+quality-gate → embed (ArcFace) → save file → persist EmployeePhoto →
    add vector to FAISS.

Design notes
------------
* **No employee master table.** FaceDB does not own employees, so enrollment
  does not pre-check that an EmployeeID exists — the ROFIMS caller is
  responsible for passing a valid ``EmployeeInfo.EmployeeID``. Photos are simply
  keyed to that integer id.
* **Embedding consistency.** Enrollment embeds via ``embedder.embed_image``
  (full-frame, InsightFace canonical alignment) — the *same* path recognition
  uses — so enrolled and query vectors are directly comparable. The detector is
  used only to compute the quality score / confirm a usable face.
* **Partial success.** A multi-photo request enrolls the good photos and
  reports the rejected ones; it does not fail the whole batch for one bad image.
* **FAISS persistence.** The index is updated incrementally and persisted once
  per request (not once per photo) to bound disk I/O.
"""

from __future__ import annotations

import logging
import uuid
from dataclasses import dataclass
from pathlib import Path
from typing import List, Optional

import numpy as np
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from config import settings
from core.embedder import FaceEmbedder
from core.face_detector import FaceDetector
from core.faiss_index import FaissIndex
from database.models import EmployeePhoto

logger = logging.getLogger(__name__)


# --------------------------------------------------------------------- errors
class EnrollmentError(Exception):
    """Generic enrollment failure (maps to HTTP 500)."""


class InvalidEmployeeError(EnrollmentError):
    """The supplied employee id is malformed (maps to HTTP 422)."""


class MaxPhotosError(EnrollmentError):
    """Employee already has the maximum number of photos (maps to HTTP 409)."""


# --------------------------------------------------------------------- DTOs
@dataclass
class PhotoInput:
    """A single decoded photo to enroll."""

    filename: str
    raw_bytes: bytes
    image_bgr: np.ndarray
    source: str = "enrollment"


@dataclass
class PhotoOutcome:
    """Per-photo enrollment outcome."""

    filename: str
    quality_score: float
    enrolled: bool
    photo_id: Optional[str] = None
    reason: Optional[str] = None


@dataclass
class EnrollOutcome:
    """Aggregate result of an enrollment request."""

    employee_id: int
    photos_enrolled: int
    photos_rejected: int
    outcomes: List[PhotoOutcome]

    @property
    def quality_scores(self) -> List[float]:
        """Quality scores of successfully enrolled photos."""
        return [o.quality_score for o in self.outcomes if o.enrolled]


class EnrollmentService:
    """Coordinates face validation, embedding, storage, and FAISS updates."""

    def __init__(
        self,
        detector: FaceDetector,
        embedder: FaceEmbedder,
        index: FaissIndex,
    ) -> None:
        """Store collaborators (all shared startup singletons)."""
        self._detector = detector
        self._embedder = embedder
        self._index = index

    # ----------------------------------------------------------------- public
    def enroll(
        self,
        db: Session,
        employee_id: int,
        photos: List[PhotoInput],
    ) -> EnrollOutcome:
        """Enroll one or more photos for an employee.

        Args:
            db: Active SQLAlchemy session.
            employee_id: ROFIMS EmployeeInfo.EmployeeID to enroll into.
            photos: Decoded photos to process.

        Returns:
            An :class:`EnrollOutcome` summarizing per-photo results.

        Raises:
            MaxPhotosError: enrolling would exceed MAX_PHOTOS_PER_MEMBER.
            EnrollmentError: unexpected storage/index failure.
        """
        current_count = self._active_photo_count(db, employee_id)
        capacity = settings.MAX_PHOTOS_PER_MEMBER - current_count
        if capacity <= 0:
            raise MaxPhotosError(
                f"Employee already has the maximum of "
                f"{settings.MAX_PHOTOS_PER_MEMBER} photos."
            )

        outcomes: List[PhotoOutcome] = []
        added_to_index: List[tuple[np.ndarray, str, str]] = []

        for photo in photos:
            if len([o for o in outcomes if o.enrolled]) >= capacity:
                outcomes.append(
                    PhotoOutcome(
                        filename=photo.filename, quality_score=0.0,
                        enrolled=False, reason="Per-employee photo limit reached.",
                    )
                )
                continue
            outcome, vec, ids = self._enroll_one(db, employee_id, photo)
            outcomes.append(outcome)
            if vec is not None and ids is not None:
                added_to_index.append((vec, ids[0], ids[1]))

        # Persist DB rows first (durable source of truth), then update FAISS.
        try:
            db.commit()
        except Exception as exc:  # noqa: BLE001
            db.rollback()
            logger.exception("Enrollment DB commit failed")
            raise EnrollmentError("Failed to persist enrollment.") from exc

        # Update the in-memory index only after the DB commit succeeded.
        for vec, eid, pid in added_to_index:
            self._index.add(vec, eid, pid)
        if added_to_index:
            self._index.save()

        enrolled = sum(1 for o in outcomes if o.enrolled)
        logger.info(
            "enroll: employee=%s enrolled=%d rejected=%d",
            employee_id, enrolled, len(outcomes) - enrolled,
        )
        return EnrollOutcome(
            employee_id=employee_id,
            photos_enrolled=enrolled,
            photos_rejected=len(outcomes) - enrolled,
            outcomes=outcomes,
        )

    # ------------------------------------------------------------- internals
    def _enroll_one(
        self, db: Session, employee_id: int, photo: PhotoInput
    ) -> tuple[PhotoOutcome, Optional[np.ndarray], Optional[tuple[str, str]]]:
        """Validate, embed, store one photo. Returns (outcome, vec, ids).

        The EmployeePhoto row is *added* to the session here but committed by the
        caller, so a single photo's failure never leaves a half-written batch.
        """
        # 1) Detect + quality gate.
        face = self._detector.detect_best(photo.image_bgr)
        if face is None:
            return (
                PhotoOutcome(
                    filename=photo.filename, quality_score=0.0,
                    enrolled=False, reason="No face detected.",
                ),
                None, None,
            )
        if face.quality_score < settings.QUALITY_THRESHOLD:
            return (
                PhotoOutcome(
                    filename=photo.filename,
                    quality_score=round(face.quality_score, 4),
                    enrolled=False,
                    reason=(
                        f"Quality {face.quality_score:.2f} below threshold "
                        f"{settings.QUALITY_THRESHOLD:.2f}."
                    ),
                ),
                None, None,
            )

        # 2) Embed via the full-frame path (consistent with recognition).
        vec = self._embedder.embed_image(photo.image_bgr)
        if vec is None:
            return (
                PhotoOutcome(
                    filename=photo.filename,
                    quality_score=round(face.quality_score, 4),
                    enrolled=False, reason="Embedding extraction failed.",
                ),
                None, None,
            )

        # 3) Save the original image to disk.
        photo_id = uuid.uuid4()
        try:
            photo_path = self._save_photo(employee_id, photo_id, photo)
        except Exception:  # noqa: BLE001
            logger.exception("Failed to save enrollment photo to disk")
            return (
                PhotoOutcome(
                    filename=photo.filename,
                    quality_score=round(face.quality_score, 4),
                    enrolled=False, reason="Could not save image file.",
                ),
                None, None,
            )

        # 4) Stage the EmployeePhoto row (committed by caller).
        row = EmployeePhoto(
            photo_id=photo_id,
            employee_id=employee_id,
            photo_path=str(photo_path),
            embedding=FaceEmbedder.to_bytes(vec),
            quality_score=float(face.quality_score),
            source=photo.source,
            is_active=True,
        )
        db.add(row)

        return (
            PhotoOutcome(
                filename=photo.filename,
                quality_score=round(face.quality_score, 4),
                enrolled=True, photo_id=str(photo_id),
            ),
            vec,
            (str(employee_id), str(photo_id)),
        )

    def _save_photo(
        self, employee_id: int, photo_id: uuid.UUID, photo: PhotoInput
    ) -> Path:
        """Write the original upload bytes under ``photos/<employee_id>/``.

        Uses a UUID filename (never the client filename) to prevent collisions
        and path traversal.
        """
        employee_dir = settings.PHOTO_STORAGE_PATH / str(employee_id)
        employee_dir.mkdir(parents=True, exist_ok=True)
        suffix = Path(photo.filename).suffix.lower() or ".jpg"
        out_path = employee_dir / f"{photo_id.hex}{suffix}"
        with open(out_path, "wb") as fh:
            fh.write(photo.raw_bytes)
        return out_path

    def _active_photo_count(self, db: Session, employee_id: int) -> int:
        """Count an employee's currently active enrolled photos."""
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
