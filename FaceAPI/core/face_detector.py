"""Face detection, quality scoring, and alignment.

Primary detector is InsightFace's bundled SCRFD model (fast, accurate, ships
with ``buffalo_l``). MTCNN is provided as an optional fallback when SCRFD
finds no face — useful for low-resolution CCTV stills.

The public entry point is :class:`FaceDetector`. It returns
:class:`DetectedFace` objects that carry the cropped/aligned face, the
bounding box, landmarks, and a heuristic quality score in ``[0, 1]``.
"""

from __future__ import annotations

import logging
from dataclasses import dataclass
from typing import List, Optional

import cv2
import numpy as np

logger = logging.getLogger(__name__)


@dataclass
class DetectedFace:
    """A single detected face and its associated metadata.

    Attributes:
        bbox: ``[x1, y1, x2, y2]`` bounding box in original-image pixels.
        det_score: Detector confidence in ``[0, 1]``.
        landmarks: 5×2 facial keypoints (eyes, nose, mouth corners) or None.
        quality_score: Combined heuristic quality in ``[0, 1]``.
        aligned_face: BGR uint8 crop (optionally aligned) of the face.
    """

    bbox: np.ndarray
    det_score: float
    landmarks: Optional[np.ndarray]
    quality_score: float
    aligned_face: np.ndarray


class FaceDetector:
    """Detects faces and estimates their usability for recognition.

    The detector is initialized once (models are expensive to load) and reused
    across requests. Instances are read-only at inference time and therefore
    safe to share between threads.
    """

    def __init__(
        self,
        det_size: int = 640,
        use_gpu: bool = False,
        enable_mtcnn_fallback: bool = True,
    ) -> None:
        """Initialize the SCRFD detector and (optionally) the MTCNN fallback.

        Args:
            det_size: Square detector input resolution (e.g. 640).
            use_gpu: If True, request the CUDA execution provider.
            enable_mtcnn_fallback: Lazily load MTCNN for retusing on misses.
        """
        self._det_size = det_size
        self._enable_mtcnn_fallback = enable_mtcnn_fallback
        self._mtcnn = None  # lazily constructed on first fallback use

        from insightface.app import FaceAnalysis

        providers = (
            ["CUDAExecutionProvider", "CPUExecutionProvider"]
            if use_gpu
            else ["CPUExecutionProvider"]
        )
        # We only need the detection module here; the embedder owns recognition.
        self._app = FaceAnalysis(
            name="buffalo_l",
            allowed_modules=["detection"],
            providers=providers,
        )
        self._app.prepare(ctx_id=0 if use_gpu else -1, det_size=(det_size, det_size))
        logger.info("FaceDetector initialized (SCRFD, det_size=%d)", det_size)

    # ----------------------------------------------------------------- public
    def detect(self, image_bgr: np.ndarray) -> List[DetectedFace]:
        """Detect all faces in a BGR image.

        Tries SCRFD first; if it finds nothing and the MTCNN fallback is
        enabled, retries with MTCNN.

        Args:
            image_bgr: HxWx3 uint8 image in BGR channel order (OpenCV format).

        Returns:
            A list of :class:`DetectedFace`, possibly empty.
        """
        if image_bgr is None or image_bgr.size == 0:
            return []

        faces = self._detect_scrfd(image_bgr)
        if not faces and self._enable_mtcnn_fallback:
            logger.debug("SCRFD found no face; trying MTCNN fallback")
            faces = self._detect_mtcnn(image_bgr)
        return faces

    def detect_best(self, image_bgr: np.ndarray) -> Optional[DetectedFace]:
        """Return the single most prominent face, or None.

        "Most prominent" = largest bounding-box area weighted by detector
        confidence. This is the face used for enrollment and recognition.
        """
        faces = self.detect(image_bgr)
        if not faces:
            return None
        return max(faces, key=lambda f: self._face_area(f.bbox) * (0.5 + f.det_score))

    # ------------------------------------------------------------- detectors
    def _detect_scrfd(self, image_bgr: np.ndarray) -> List[DetectedFace]:
        """Run InsightFace SCRFD detection and build DetectedFace results."""
        results: List[DetectedFace] = []
        for f in self._app.get(image_bgr):
            bbox = f.bbox.astype(np.float32)
            kps = getattr(f, "kps", None)
            landmarks = kps.astype(np.float32) if kps is not None else None
            crop = self._crop_and_align(image_bgr, bbox, landmarks)
            quality = self._quality_score(crop, float(f.det_score), bbox, image_bgr.shape)
            results.append(
                DetectedFace(
                    bbox=bbox,
                    det_score=float(f.det_score),
                    landmarks=landmarks,
                    quality_score=quality,
                    aligned_face=crop,
                )
            )
        return results

    def _detect_mtcnn(self, image_bgr: np.ndarray) -> List[DetectedFace]:
        """Fallback detection using MTCNN (TensorFlow). Lazily imported."""
        try:
            if self._mtcnn is None:
                from mtcnn import MTCNN  # heavy import; only when needed

                self._mtcnn = MTCNN()
            rgb = cv2.cvtColor(image_bgr, cv2.COLOR_BGR2RGB)
            detections = self._mtcnn.detect_faces(rgb)
        except Exception:  # noqa: BLE001 — fallback must never crash the request
            logger.exception("MTCNN fallback failed")
            return []

        results: List[DetectedFace] = []
        for det in detections:
            x, y, w, h = det["box"]
            x, y = max(0, x), max(0, y)
            bbox = np.array([x, y, x + w, y + h], dtype=np.float32)
            conf = float(det.get("confidence", 0.0))
            kp = det.get("keypoints", {})
            landmarks = (
                np.array(
                    [
                        kp["left_eye"], kp["right_eye"], kp["nose"],
                        kp["mouth_left"], kp["mouth_right"],
                    ],
                    dtype=np.float32,
                )
                if kp
                else None
            )
            crop = self._crop_and_align(image_bgr, bbox, landmarks)
            quality = self._quality_score(crop, conf, bbox, image_bgr.shape)
            results.append(
                DetectedFace(
                    bbox=bbox, det_score=conf, landmarks=landmarks,
                    quality_score=quality, aligned_face=crop,
                )
            )
        return results

    # ----------------------------------------------------------- alignment
    def _crop_and_align(
        self,
        image_bgr: np.ndarray,
        bbox: np.ndarray,
        landmarks: Optional[np.ndarray],
    ) -> np.ndarray:
        """Crop the face; roll-correct using eye landmarks when available.

        Returns a 112×112 BGR crop (the input size ArcFace expects). When
        landmarks are present we rotate so the eyes are horizontal, which
        materially improves embedding consistency.
        """
        h, w = image_bgr.shape[:2]
        x1, y1, x2, y2 = bbox
        # Margin around the box so alignment rotation doesn't clip the face.
        mx, my = 0.15 * (x2 - x1), 0.15 * (y2 - y1)
        x1, y1 = int(max(0, x1 - mx)), int(max(0, y1 - my))
        x2, y2 = int(min(w, x2 + mx)), int(min(h, y2 + my))
        crop = image_bgr[y1:y2, x1:x2]
        if crop.size == 0:
            return np.zeros((112, 112, 3), dtype=np.uint8)

        if landmarks is not None and len(landmarks) >= 2:
            left_eye, right_eye = landmarks[0], landmarks[1]
            dy = right_eye[1] - left_eye[1]
            dx = right_eye[0] - left_eye[0]
            angle = np.degrees(np.arctan2(dy, dx))
            ch, cw = crop.shape[:2]
            center = (cw / 2.0, ch / 2.0)
            rot = cv2.getRotationMatrix2D(center, angle, 1.0)
            crop = cv2.warpAffine(
                crop, rot, (cw, ch), flags=cv2.INTER_LINEAR,
                borderMode=cv2.BORDER_REPLICATE,
            )

        return cv2.resize(crop, (112, 112), interpolation=cv2.INTER_AREA)

    # ------------------------------------------------------------- quality
    def _quality_score(
        self,
        face_crop: np.ndarray,
        det_score: float,
        bbox: np.ndarray,
        image_shape: tuple,
    ) -> float:
        """Heuristic face-quality score in ``[0, 1]``.

        Combines four cheap, well-correlated signals:
          * detector confidence,
          * sharpness (variance of Laplacian — blur detection),
          * brightness sanity (not too dark / blown out),
          * face size relative to the frame (tiny faces recognize poorly).

        This is intentionally lightweight; it is a gate, not a ground truth.
        """
        if face_crop is None or face_crop.size == 0:
            return 0.0

        gray = cv2.cvtColor(face_crop, cv2.COLOR_BGR2GRAY)

        # 1) Sharpness — normalize the Laplacian variance to a soft [0,1].
        sharpness = cv2.Laplacian(gray, cv2.CV_64F).var()
        sharp_score = float(np.clip(sharpness / 500.0, 0.0, 1.0))

        # 2) Brightness — penalize very dark or washed-out crops.
        mean_lum = float(gray.mean())
        bright_score = float(np.clip(1.0 - abs(mean_lum - 128.0) / 128.0, 0.0, 1.0))

        # 3) Face size relative to frame area.
        img_area = float(image_shape[0] * image_shape[1]) or 1.0
        face_area = self._face_area(bbox)
        size_ratio = face_area / img_area
        size_score = float(np.clip(size_ratio / 0.10, 0.0, 1.0))  # ~10% = full

        # 4) Detector confidence (already [0,1]).
        det = float(np.clip(det_score, 0.0, 1.0))

        # Weighted blend — confidence and sharpness dominate.
        quality = (
            0.35 * det
            + 0.30 * sharp_score
            + 0.20 * size_score
            + 0.15 * bright_score
        )
        return float(np.clip(quality, 0.0, 1.0))

    @staticmethod
    def _face_area(bbox: np.ndarray) -> float:
        """Area of a ``[x1, y1, x2, y2]`` box in pixels (non-negative)."""
        return float(max(0.0, bbox[2] - bbox[0]) * max(0.0, bbox[3] - bbox[1]))
