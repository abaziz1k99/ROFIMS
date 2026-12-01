"""Database connectivity layer (SQLAlchemy + pyodbc → SQL Server).

Exposes:
    * ``engine``            — process-wide SQLAlchemy Engine (connection pool)
    * ``SessionLocal``      — session factory
    * ``Base``              — declarative base for ORM models
    * ``get_db``            — FastAPI dependency yielding a scoped Session
    * ``session_scope``     — context manager for non-request DB work
    * ``check_connection``  — lightweight health probe

The connection URL is never hardcoded; it comes from
``config.Settings.DB_CONNECTION_STRING``.
"""

from __future__ import annotations

import logging
from contextlib import contextmanager
from typing import Generator

from sqlalchemy import create_engine, text
from sqlalchemy.engine import Engine
from sqlalchemy.orm import DeclarativeBase, Session, sessionmaker

from config import settings

logger = logging.getLogger(__name__)


class Base(DeclarativeBase):
    """Declarative base shared by all ORM models in ``database.models``."""


def _build_engine() -> Engine:
    """Create the SQLAlchemy Engine with a sane connection pool.

    ``pool_pre_ping`` issues a cheap liveness check before handing out a
    pooled connection, which transparently recovers from SQL Server idle
    timeouts / dropped TCP connections — important for a long-running API.
    """
    return create_engine(
        settings.DB_CONNECTION_STRING,
        echo=settings.DB_ECHO,
        pool_size=settings.DB_POOL_SIZE,
        max_overflow=settings.DB_MAX_OVERFLOW,
        pool_pre_ping=True,
        pool_recycle=1800,          # recycle connections every 30 min
        fast_executemany=True,      # bulk INSERT speedup for pyodbc
        future=True,
    )


# Engine and session factory are module-level singletons: one pool per process.
engine: Engine = _build_engine()

SessionLocal: sessionmaker[Session] = sessionmaker(
    bind=engine,
    autocommit=False,
    autoflush=False,
    expire_on_commit=False,         # keep attributes usable after commit
    future=True,
)


def get_db() -> Generator[Session, None, None]:
    """FastAPI dependency that yields a request-scoped Session.

    Usage::

        @router.get("/x")
        async def handler(db: Session = Depends(get_db)):
            ...

    The session is always closed when the request finishes, and rolled back
    if the handler raised before committing.
    """
    db = SessionLocal()
    try:
        yield db
    except Exception:
        db.rollback()
        raise
    finally:
        db.close()


@contextmanager
def session_scope() -> Generator[Session, None, None]:
    """Transactional scope for background / startup work (non-request code).

    Commits on success, rolls back on any exception, and always closes::

        with session_scope() as db:
            db.add(obj)
    """
    db = SessionLocal()
    try:
        yield db
        db.commit()
    except Exception:
        db.rollback()
        logger.exception("session_scope rolled back due to an error")
        raise
    finally:
        db.close()


def check_connection() -> bool:
    """Return ``True`` if a trivial ``SELECT 1`` succeeds against SQL Server.

    Used by the ``/health`` endpoint. Never raises — failures are logged and
    reported as ``False`` so the health check can degrade gracefully.
    """
    try:
        with engine.connect() as conn:
            conn.execute(text("SELECT 1"))
        return True
    except Exception:  # noqa: BLE001 — health probe must swallow everything
        logger.exception("Database health check failed")
        return False


def init_db() -> None:
    """Create ORM-mapped tables that do not yet exist.

    This is a convenience for development. In production the authoritative
    schema (indexes, constraints, triggers) is ``database/schema.sql`` — run
    that in SSMS first. Importing models here ensures they are registered on
    ``Base.metadata`` before ``create_all``.
    """
    from database import models  # noqa: F401  (register mappers)

    Base.metadata.create_all(bind=engine)
    logger.info("init_db: ORM metadata create_all completed")
