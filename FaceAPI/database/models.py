"""SQLAlchemy ORM models mirroring ``database/schema.sql``.

These map 1:1 to the SQL Server tables in the **separate** FaceDB. The
authoritative DDL (indexes, CHECK constraints) lives in ``schema.sql`` and
should be applied in SSMS; these classes give the application a typed,
queryable view.

Identity model
--------------
FaceDB does **not** own employee master data. Each face/embedding is keyed to
a ROFIMS ``EmployeeInfo.EmployeeID`` (a plain ``INT``). Because FaceDB lives in
its own database, there is **no foreign key** to ``EmployeeInfo`` — the
``employee_id`` column is just an integer reference. Name / rank / department
are resolved by the ROFIMS application from ``EmployeeID``; they are never
stored here.

The 512-d ArcFace embedding is stored in ``EmployeePhoto.embedding`` as
``VARBINARY(MAX)`` — raw float32 bytes produced by
:meth:`core.embedder.FaceEmbedder.to_bytes`.
"""

from __future__ import annotations

import uuid
from datetime import datetime
from typing import Optional

from sqlalchemy import (
    CheckConstraint,
    DateTime,
    Float,
    Index,
    Integer,
    LargeBinary,
    Unicode,
    func,
)
from sqlalchemy.dialects.mssql import BIT, UNIQUEIDENTIFIER
from sqlalchemy.orm import Mapped, mapped_column

from database.connection import Base


class EmployeePhoto(Base):
    """An enrolled face photo and its serialized 512-d ArcFace embedding.

    Keyed to a ROFIMS ``EmployeeInfo.EmployeeID`` via the integer
    ``employee_id`` column (no cross-database FK).
    """

    __tablename__ = "EmployeePhotos"

    photo_id: Mapped[uuid.UUID] = mapped_column(
        UNIQUEIDENTIFIER, primary_key=True, default=uuid.uuid4
    )
    # ROFIMS EmployeeInfo.EmployeeID. No FK: EmployeeInfo lives in another DB.
    employee_id: Mapped[int] = mapped_column(Integer, nullable=False)
    photo_path: Mapped[str] = mapped_column(Unicode(500), nullable=False)
    # Raw numpy float32 bytes (512 * 4 = 2048 bytes for a 512-d vector).
    embedding: Mapped[bytes] = mapped_column(LargeBinary, nullable=False)
    quality_score: Mapped[float] = mapped_column(Float, nullable=False, default=0.0)
    source: Mapped[str] = mapped_column(
        Unicode(30), nullable=False, default="enrollment"
    )
    is_active: Mapped[bool] = mapped_column(BIT, nullable=False, default=True)
    created_at: Mapped[datetime] = mapped_column(
        DateTime, nullable=False, server_default=func.sysutcdatetime()
    )

    __table_args__ = (
        CheckConstraint(
            "source IN ('enrollment', 'id_card', 'manual')",
            name="CK_EmployeePhotos_source",
        ),
        CheckConstraint(
            "quality_score >= 0 AND quality_score <= 1",
            name="CK_EmployeePhotos_quality_range",
        ),
        Index("IX_EmployeePhotos_employee_id", "employee_id"),
        Index("IX_EmployeePhotos_is_active", "is_active"),
    )

    def __repr__(self) -> str:  # pragma: no cover - debug aid
        return f"<EmployeePhoto {self.photo_id} employee={self.employee_id}>"


class RecognitionLog(Base):
    """Audit record of a single /recognize call (matched or not)."""

    __tablename__ = "RecognitionLog"

    log_id: Mapped[uuid.UUID] = mapped_column(
        UNIQUEIDENTIFIER, primary_key=True, default=uuid.uuid4
    )
    query_image_path: Mapped[Optional[str]] = mapped_column(
        Unicode(500), nullable=True
    )
    # Matched ROFIMS EmployeeInfo.EmployeeID, or NULL on no-match. No FK.
    matched_employee_id: Mapped[Optional[int]] = mapped_column(
        Integer, nullable=True
    )
    confidence_score: Mapped[float] = mapped_column(
        Float, nullable=False, default=0.0
    )
    is_matched: Mapped[bool] = mapped_column(BIT, nullable=False, default=False)
    source_type: Mapped[str] = mapped_column(
        Unicode(20), nullable=False, default="manual"
    )
    recognized_at: Mapped[datetime] = mapped_column(
        DateTime, nullable=False, server_default=func.sysutcdatetime()
    )

    __table_args__ = (
        CheckConstraint(
            "source_type IN ('cctv', 'manual', 'portal')",
            name="CK_RecognitionLog_source",
        ),
        Index("IX_RecognitionLog_recognized_at", "recognized_at"),
        Index("IX_RecognitionLog_matched_employee_id", "matched_employee_id"),
    )

    def __repr__(self) -> str:  # pragma: no cover - debug aid
        return f"<RecognitionLog {self.log_id} matched={self.is_matched}>"
