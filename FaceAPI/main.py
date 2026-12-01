"""FastAPI application entry point.

Wires together configuration, logging, the ML singletons (embedder + FAISS
index), the database, and the HTTP routers. The expensive objects are created
exactly once during the lifespan startup and shared via ``app.state``.

Run (dev):
    uvicorn main:app --host 0.0.0.0 --port 8000 --reload
Run (prod):
    uvicorn main:app --host 0.0.0.0 --port 8000 --workers 1

NOTE on workers: the FAISS index lives in-process. Run a single Uvicorn
worker (scale with threads), or externalize the index, before going
multi-worker — otherwise each worker holds an independent, divergent index.
"""

from __future__ import annotations

import logging
from contextlib import asynccontextmanager
from typing import AsyncIterator

import numpy as np
from fastapi import FastAPI, Request, status
from fastapi.responses import JSONResponse
from sqlalchemy import select

from config import settings
from core.embedder import FaceEmbedder
from core.face_detector import FaceDetector
from core.faiss_index import FaissIndex
from database.connection import check_connection, session_scope
from database.models import EmployeePhoto
from services.enrollment_service import EnrollmentService
from services.recognition_service import RecognitionService
from utils.logger import setup_logging

logger = logging.getLogger(__name__)


# --------------------------------------------------------------------- startup
def _load_embeddings_from_db() -> tuple[np.ndarray, list[tuple[str, str]]]:
    """Read every active embedding from SQL Server for an index rebuild.

    Returns:
        ``(matrix, ids)`` where ``matrix`` is an ``(N, dim)`` float32 array and
        ``ids`` is the aligned list of ``(employee_id, photo_id)`` strings.
    """
    vectors: list[np.ndarray] = []
    ids: list[tuple[str, str]] = []
    with session_scope() as db:
        rows = db.execute(
            select(EmployeePhoto).where(EmployeePhoto.is_active == True)  # noqa: E712
        ).scalars()
        for photo in rows:
            vec = FaceEmbedder.from_bytes(photo.embedding, dim=settings.EMBEDDING_DIM)
            vectors.append(vec)
            ids.append((str(photo.employee_id), str(photo.photo_id)))

    if vectors:
        matrix = np.vstack(vectors).astype(np.float32)
    else:
        matrix = np.empty((0, settings.EMBEDDING_DIM), dtype=np.float32)
    return matrix, ids


def _bootstrap_index() -> FaissIndex:
    """Load the FAISS index from disk, or rebuild it from the database.

    Preference order:
        1. Load ``faiss_index.bin`` + id-map if both exist and are valid.
        2. Otherwise rebuild from the durable embeddings in SQL Server and
           persist the freshly built index to disk.
    """
    index = FaissIndex(
        dim=settings.EMBEDDING_DIM,
        nlist=settings.FAISS_NLIST,
        nprobe=settings.FAISS_NPROBE,
        train_threshold=settings.FAISS_TRAIN_THRESHOLD,
        index_path=settings.FAISS_INDEX_PATH,
        id_map_path=settings.FAISS_ID_MAP_PATH,
    )

    if index.load():
        logger.info("FAISS index loaded from disk (%d vectors)", index.size)
        return index

    logger.info("No persisted FAISS index; rebuilding from database...")
    matrix, ids = _load_embeddings_from_db()
    index.build(matrix, ids)
    index.save()
    logger.info("FAISS index rebuilt from DB (%d vectors)", index.size)
    return index


@asynccontextmanager
async def lifespan(app: FastAPI) -> AsyncIterator[None]:
    """Application lifespan: build singletons on startup, persist on shutdown."""
    setup_logging(log_dir=settings.LOG_DIR, debug=settings.DEBUG)
    settings.ensure_directories()
    logger.info("Starting %s v%s", settings.APP_NAME, settings.APP_VERSION)

    # Load ML models once (slow) and the FAISS index.
    embedder = FaceEmbedder(
        model_name=settings.INSIGHTFACE_MODEL,
        det_size=settings.DET_SIZE,
        use_gpu=settings.USE_GPU,
        embedding_dim=settings.EMBEDDING_DIM,
    )
    detector = FaceDetector(
        det_size=settings.DET_SIZE,
        use_gpu=settings.USE_GPU,
        enable_mtcnn_fallback=False,  # mtcnn/TensorFlow not installed
    )
    index = _bootstrap_index()

    # Publish shared singletons for the request handlers.
    app.state.embedder = embedder
    app.state.detector = detector
    app.state.faiss_index = index
    app.state.recognition_service = RecognitionService(embedder, index)
    app.state.enrollment_service = EnrollmentService(detector, embedder, index)
    logger.info("Startup complete; ready to serve.")

    try:
        yield
    finally:
        # Persist the latest index so the next boot is fast.
        try:
            index.save()
            logger.info("FAISS index persisted on shutdown.")
        except Exception:  # noqa: BLE001
            logger.exception("Failed to persist FAISS index on shutdown")
        logger.info("Shutdown complete.")


# --------------------------------------------------------------------- app
app = FastAPI(
    title=settings.APP_NAME,
    version=settings.APP_VERSION,
    debug=settings.DEBUG,
    lifespan=lifespan,
)


# ------------------------------------------------------------------- routers
# Imported here (after app creation) to keep import-time side effects minimal.
from api.routes import employees, enroll, recognize  # noqa: E402

app.include_router(recognize.router)
app.include_router(enroll.router)
app.include_router(employees.router)


# ---------------------------------------------------------------- exception
@app.exception_handler(Exception)
async def unhandled_exception_handler(
    request: Request, exc: Exception
) -> JSONResponse:
    """Catch-all → 500 with a safe message (never leak internals)."""
    logger.exception("Unhandled error on %s %s", request.method, request.url.path)
    return JSONResponse(
        status_code=status.HTTP_500_INTERNAL_SERVER_ERROR,
        content={"detail": "An internal server error occurred."},
    )


# -------------------------------------------------------------------- health
@app.get("/health", tags=["system"], summary="Liveness & readiness probe")
async def health(request: Request) -> dict:
    """Report API status, FAISS index size, and DB connectivity.

    Returns HTTP 200 always; the ``status`` field is ``ok`` only when the
    database is reachable, so orchestrators can gate readiness on it.
    """
    db_ok = check_connection()
    index: FaissIndex = request.app.state.faiss_index
    return {
        "status": "ok" if db_ok else "degraded",
        "app": settings.APP_NAME,
        "version": settings.APP_VERSION,
        "database_connected": db_ok,
        "faiss_index_size": index.size,
        "faiss_trained": index.is_trained,
        "model": settings.INSIGHTFACE_MODEL,
    }


@app.get("/", include_in_schema=False)
async def root() -> dict:
    """Minimal landing payload pointing to the interactive docs."""
    return {"service": settings.APP_NAME, "docs": "/docs", "health": "/health"}
