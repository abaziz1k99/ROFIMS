"""ArcFace embedding extraction via InsightFace (buffalo_l).

Produces **512-dimensional, L2-normalized float32** embeddings. Because the
vectors are unit-length, cosine similarity reduces to a plain inner product —
which is exactly what the FAISS ``IndexIVFFlat`` (METRIC_INNER_PRODUCT) layer
relies on.

Two extraction paths:
  * :meth:`embed_image`     — give it the full frame; InsightFace performs its
                              own canonical 5-point alignment internally
                              (the most accurate path).
  * :meth:`embed_aligned`   — give it a pre-aligned 112×112 crop (e.g. from the
                              MTCNN fallback) when full-frame detection already
                              happened upstream.
"""

from __future__ import annotations

import logging
from typing import List, Optional

import numpy as np

from core.face_detector import DetectedFace

logger = logging.getLogger(__name__)


class FaceEmbedder:
    """Extracts ArcFace embeddings from face images.

    The recognition model is loaded once and reused. Inference is read-only,
    so a single instance may be shared across threads.
    """

    def __init__(
        self,
        model_name: str = "buffalo_l",
        det_size: int = 640,
        use_gpu: bool = False,
        embedding_dim: int = 512,
    ) -> None:
        """Load the InsightFace recognition pipeline.

        Args:
            model_name: InsightFace model pack (``buffalo_l`` → ArcFace r100).
            det_size: Detector input size for the full-frame path.
            use_gpu: Request the CUDA provider when True.
            embedding_dim: Expected embedding dimensionality (512 for ArcFace).
        """
        self._embedding_dim = embedding_dim

        from insightface.app import FaceAnalysis

        providers = (
            ["CUDAExecutionProvider", "CPUExecutionProvider"]
            if use_gpu
            else ["CPUExecutionProvider"]
        )
        # Full pack: detection + recognition. This lets embed_image() do
        # InsightFace's own landmark-based alignment, the most accurate path.
        self._app = FaceAnalysis(name=model_name, providers=providers)
        self._app.prepare(ctx_id=0 if use_gpu else -1, det_size=(det_size, det_size))

        # Direct handle to the recognition model for the pre-aligned path.
        self._rec_model = self._app.models.get("recognition")
        if self._rec_model is None:  # pragma: no cover - misconfiguration guard
            raise RuntimeError(
                "InsightFace recognition model not loaded; check model pack "
                f"'{model_name}' is installed."
            )
        logger.info("FaceEmbedder initialized (model=%s, dim=%d)",
                    model_name, embedding_dim)

    # ----------------------------------------------------------------- public
    def embed_image(self, image_bgr: np.ndarray) -> Optional[np.ndarray]:
        """Detect the most prominent face in a full frame and embed it.

        InsightFace handles detection + canonical alignment internally, so this
        is the highest-accuracy entry point for enrollment and recognition.

        Args:
            image_bgr: HxWx3 uint8 BGR image.

        Returns:
            A 512-d L2-normalized float32 vector, or None if no face is found.
        """
        faces = self._app.get(image_bgr)
        if not faces:
            return None
        # Largest face wins (consistent with FaceDetector.detect_best).
        best = max(
            faces,
            key=lambda f: (f.bbox[2] - f.bbox[0]) * (f.bbox[3] - f.bbox[1]),
        )
        return self._normalize(best.embedding.astype(np.float32))

    def embed_aligned(self, aligned_face_bgr: np.ndarray) -> Optional[np.ndarray]:
        """Embed a pre-aligned 112×112 BGR crop directly.

        Use this when detection/alignment already happened upstream (e.g. the
        MTCNN fallback produced the crop). Skips re-detection.

        Args:
            aligned_face_bgr: 112×112×3 uint8 BGR aligned face.

        Returns:
            A 512-d L2-normalized float32 vector, or None on failure.
        """
        if aligned_face_bgr is None or aligned_face_bgr.size == 0:
            return None
        try:
            # get_feat accepts a single image or a batch; returns (N, 512).
            feat = self._rec_model.get_feat(aligned_face_bgr)
            vec = np.asarray(feat, dtype=np.float32).reshape(-1)
            return self._normalize(vec)
        except Exception:  # noqa: BLE001
            logger.exception("embed_aligned failed")
            return None

    def embed_detected(
        self, image_bgr: np.ndarray, face: DetectedFace
    ) -> Optional[np.ndarray]:
        """Embed using an already-detected face's aligned crop.

        Bridges :class:`FaceDetector` output to an embedding without a second
        full-frame detection pass.
        """
        return self.embed_aligned(face.aligned_face)

    def embed_batch(self, images_bgr: List[np.ndarray]) -> List[Optional[np.ndarray]]:
        """Embed several full frames; element is None where no face was found.

        Convenience for multi-photo enrollment requests.
        """
        return [self.embed_image(img) for img in images_bgr]

    # ----------------------------------------------------------------- helpers
    def _normalize(self, vec: np.ndarray) -> np.ndarray:
        """L2-normalize a vector so cosine similarity == inner product.

        Returns a contiguous float32 array of length ``embedding_dim``. A
        zero-norm vector (degenerate) is returned unchanged to avoid div-by-0.
        """
        vec = np.ascontiguousarray(vec, dtype=np.float32).reshape(-1)
        if vec.shape[0] != self._embedding_dim:
            raise ValueError(
                f"Expected {self._embedding_dim}-d embedding, "
                f"got {vec.shape[0]}-d"
            )
        norm = float(np.linalg.norm(vec))
        if norm > 0.0:
            vec = vec / norm
        return np.ascontiguousarray(vec, dtype=np.float32)

    @property
    def dim(self) -> int:
        """Embedding dimensionality (512 for ArcFace)."""
        return self._embedding_dim

    # --------------------------------------------------------- (de)serialize
    @staticmethod
    def to_bytes(vec: np.ndarray) -> bytes:
        """Serialize a float32 embedding to raw bytes for VARBINARY storage."""
        return np.ascontiguousarray(vec, dtype=np.float32).tobytes()

    @staticmethod
    def from_bytes(blob: bytes, dim: int = 512) -> np.ndarray:
        """Deserialize VARBINARY bytes back into a float32 embedding."""
        return np.frombuffer(blob, dtype=np.float32).reshape(dim).copy()
