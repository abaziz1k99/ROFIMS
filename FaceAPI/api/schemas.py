"""Pydantic request/response models (the API's public contract).

These are pure DTOs — they carry no business logic. Pydantic v2 syntax
(``model_config = ConfigDict(...)``). ORM objects are converted via
``from_attributes=True`` where relevant.

Identity is the ROFIMS ``EmployeeInfo.EmployeeID`` (an ``int``). FaceDB stores
no employee names — the ROFIMS application resolves name / rank / department
from the returned ``employee_id``.
"""

from __future__ import annotations

import uuid
from datetime import datetime
from typing import List, Optional

from pydantic import BaseModel, ConfigDict, Field


# --------------------------------------------------------------- recognition
class CandidateOut(BaseModel):
    """One ranked candidate returned alongside a recognition result."""

    employee_id: Optional[int] = None
    confidence: float = Field(..., ge=-1.0, le=1.0, description="Cosine score.")


class RecognitionResponse(BaseModel):
    """Result of ``POST /recognize``.

    Carries only the matched ``employee_id`` and the score; the caller resolves
    employee details from ROFIMS.
    """

    matched: bool = Field(..., description="True if best score ≥ threshold.")
    employee_id: Optional[int] = None
    confidence: float = Field(..., description="Best candidate cosine score.")
    matched_photo_path: Optional[str] = None
    processing_ms: float = Field(..., description="Server-side latency (ms).")
    threshold: float = Field(..., description="Acceptance threshold applied.")
    log_id: Optional[str] = Field(None, description="RecognitionLog row id.")
    candidates: List[CandidateOut] = Field(default_factory=list)


# ----------------------------------------------------------------- enrollment
class PhotoEnrollResult(BaseModel):
    """Per-photo outcome within an enrollment request."""

    photo_id: Optional[str] = None
    filename: Optional[str] = None
    quality_score: float
    enrolled: bool
    reason: Optional[str] = Field(
        None, description="Why a photo was rejected, if not enrolled."
    )


class EnrollResponse(BaseModel):
    """Result of ``POST /enroll/{employee_id}``."""

    employee_id: int
    photos_enrolled: int
    photos_rejected: int
    quality_scores: List[float] = Field(default_factory=list)
    results: List[PhotoEnrollResult] = Field(default_factory=list)


# ------------------------------------------------------------------ employees
class EmployeeFacesOut(BaseModel):
    """Summary of an employee's enrolled faces in FaceDB."""

    employee_id: int
    photo_count: int = 0


class PhotoOut(BaseModel):
    """An employee's enrolled photo (without the embedding bytes)."""

    model_config = ConfigDict(from_attributes=True)

    photo_id: uuid.UUID
    photo_path: str
    quality_score: float
    source: str
    is_active: bool
    created_at: datetime


class DeletePhotoResponse(BaseModel):
    """Result of deleting a single enrolled photo."""

    photo_id: str
    deleted: bool
    faiss_vectors_removed: int
    remaining_photos: int


# ----------------------------------------------------------------------- auth
class Token(BaseModel):
    """Issued JWT bearer token."""

    access_token: str
    token_type: str = "bearer"
    expires_in: int = Field(..., description="Lifetime in seconds.")


class LoginRequest(BaseModel):
    """Credentials for obtaining a token (demo/admin auth)."""

    username: str
    password: str


# --------------------------------------------------------------------- system
class HealthResponse(BaseModel):
    """Shape of the ``GET /health`` payload."""

    status: str
    app: str
    version: str
    database_connected: bool
    faiss_index_size: int
    faiss_trained: bool
    model: str


class ErrorResponse(BaseModel):
    """Uniform error body returned by exception handlers."""

    detail: str
