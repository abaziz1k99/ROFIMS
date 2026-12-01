"""Business logic for the /recognize flow.

Pipeline:
    bytes → decode/validate → embed (ArcFace) → FAISS top-k →
    threshold → resolve photo from DB → write RecognitionLog → result.

The service is deliberately framework-agnostic: it raises domain errors
(:class:`NoFaceError`, :class:`RecognitionError`) that the API layer maps to
HTTP status codes. It never imports FastAPI.

FaceDB stores no employee names — a match returns only the ROFIMS
``EmployeeInfo.EmployeeID``; the caller resolves details from ROFIMS.
"""

from __future__ import annotations

import logging
import time
import uuid
from dataclasses import dataclass, field
from typing import List, Optional

import numpy as np
from sqlalchemy.orm import Session

from config import settings
from core.embedder import FaceEmbedder
from core.faiss_index import FaissIndex
from database.models import EmployeePhoto, RecognitionLog

logger = logging.getLogger(__name__)


# --------------------------------------------------------------------- errors
class RecognitionError(Exception):
    """Generic recognition failure (maps to HTTP 500)."""


class NoFaceError(RecognitionError):
    """No usable face detected in the query image (maps to HTTP 400)."""


# --------------------------------------------------------------------- DTOs
@dataclass
class Candidate:
    """One FAISS candidate after DB resolution."""

    employee_id: int
    photo_id: str
    confidence: float
    matched_photo_path: Optional[str] = None


@dataclass
class RecognitionResult:
    """Outcome of a single recognition request."""

    matched: bool
    confidence: float
    processing_ms: float
    employee_id: Optional[int] = None
    matched_photo_path: Optional[str] = None
    candidates: List[Candidate] = field(default_factory=list)
    log_id: Optional[str] = None


class RecognitionService:
    """Coordinates embedding, vector search, and audit logging.

    The embedder and FAISS index are shared singletons (loaded once at
    startup) and are injected so the service stays testable.
    """

    def __init__(self, embedder: FaceEmbedder, index: FaissIndex) -> None:
        """Store collaborators.

        Args:
            embedder: Shared :class:`FaceEmbedder` instance.
            index: Shared, populated :class:`FaissIndex` instance.
        """
        self._embedder = embedder
        self._index = index

    # ----------------------------------------------------------------- public
    def recognize(
        self,
        db: Session,
        image_bgr: np.ndarray,
        query_image_path: Optional[str] = None,
        source_type: str = "manual",
        top_k: Optional[int] = None,
        threshold: Optional[float] = None,
    ) -> RecognitionResult:
        """Recognize the most prominent face in ``image_bgr``.

        Args:
            db: Active SQLAlchemy session.
            image_bgr: Decoded HxWx3 BGR image (validation happens upstream).
            query_image_path: Where the query frame was saved (for audit).
            source_type: One of ``cctv`` | ``manual`` | ``portal``.
            top_k: Override for candidate count (defaults to config TOP_K).
            threshold: Override cosine accept threshold (defaults to config).

        Returns:
            A :class:`RecognitionResult`. ``matched`` is False when no
            candidate clears the threshold — this is a normal outcome, not an
            error, and is still audited.

        Raises:
            NoFaceError: if no face is detected/embeddable.
            RecognitionError: on unexpected search/DB failure.
        """
        start = time.perf_counter()
        k = top_k or settings.TOP_K
        accept = settings.RECOGNITION_THRESHOLD if threshold is None else threshold

        # 1) Embed the query face.
        query_vec = self._embedder.embed_image(image_bgr)
        if query_vec is None:
            self._log(
                db, query_image_path, None, 0.0, False, source_type
            )
            raise NoFaceError("No face detected in the query image.")

        # 2) Vector search.
        try:
            raw_hits = self._index.search(query_vec, top_k=k)
        except Exception as exc:  # noqa: BLE001
            logger.exception("FAISS search failed")
            raise RecognitionError("Vector search failed.") from exc

        # 3) Resolve candidates against the DB (skip inactive photos).
        candidates = self._resolve_candidates(db, raw_hits)

        # 4) Decide match.
        best = candidates[0] if candidates else None
        matched = bool(best and best.confidence >= accept)
        confidence = best.confidence if best else 0.0
        elapsed_ms = (time.perf_counter() - start) * 1000.0

        # 5) Audit.
        matched_employee_id = best.employee_id if matched else None
        log_id = self._log(
            db, query_image_path, matched_employee_id, confidence,
            matched, source_type,
        )

        result = RecognitionResult(
            matched=matched,
            confidence=round(confidence, 4),
            processing_ms=round(elapsed_ms, 2),
            candidates=candidates,
            log_id=log_id,
        )
        if matched and best is not None:
            result.employee_id = best.employee_id
            result.matched_photo_path = best.matched_photo_path

        logger.info(
            "recognize: matched=%s conf=%.4f k=%d in %.1fms",
            matched, confidence, len(candidates), elapsed_ms,
        )
        return result

    # ------------------------------------------------------------- internals
    def _resolve_candidates(
        self, db: Session, raw_hits: List[tuple]
    ) -> List[Candidate]:
        """Turn raw FAISS hits into DB-backed candidates, ordered by score.

        Filters out hits whose photo is inactive/deleted (the FAISS index can
        briefly lag the DB). Deduplicates by employee, keeping that employee's
        highest-scoring photo.
        """
        if not raw_hits:
            return []

        # Preserve best score per employee while keeping the matched photo.
        best_by_employee: dict[int, Candidate] = {}
        for employee_id, photo_id, score in raw_hits:
            photo = db.get(EmployeePhoto, uuid.UUID(photo_id))
            if photo is None or not photo.is_active:
                continue

            eid = int(employee_id)
            existing = best_by_employee.get(eid)
            if existing is not None and existing.confidence >= score:
                continue

            best_by_employee[eid] = Candidate(
                employee_id=eid,
                photo_id=photo_id,
                confidence=float(score),
                matched_photo_path=photo.photo_path,
            )

        return sorted(
            best_by_employee.values(), key=lambda c: c.confidence, reverse=True
        )

    def _log(
        self,
        db: Session,
        query_image_path: Optional[str],
        matched_employee_id: Optional[int],
        confidence: float,
        is_matched: bool,
        source_type: str,
    ) -> str:
        """Insert a RecognitionLog row and return its id (best-effort commit).

        Auditing must not take down a recognition response: a logging failure
        is recorded and swallowed rather than raised.
        """
        log_id = uuid.uuid4()
        try:
            entry = RecognitionLog(
                log_id=log_id,
                query_image_path=query_image_path,
                matched_employee_id=matched_employee_id,
                confidence_score=float(confidence),
                is_matched=bool(is_matched),
                source_type=source_type,
            )
            db.add(entry)
            db.commit()
        except Exception:  # noqa: BLE001
            db.rollback()
            logger.exception("Failed to write RecognitionLog")
        return str(log_id)
