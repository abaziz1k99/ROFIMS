"""Image validation and decoding helpers.

Two responsibilities:
  * :func:`validate_upload` — reject bad uploads early (size, real format via
    magic bytes, not just the client-supplied extension/Content-Type).
  * :func:`decode_image`    — turn validated bytes into a BGR ndarray for
    OpenCV / InsightFace, with an optional max-dimension downscale.

Validation failures raise ``fastapi.HTTPException`` with the status codes the
API contract specifies (413 too large, 422 bad format).
"""

from __future__ import annotations

import logging
from pathlib import Path
from typing import Sequence

import cv2
import numpy as np
from fastapi import HTTPException, status

logger = logging.getLogger(__name__)

# Magic-byte signatures keyed to a normalized format name.
# WEBP is RIFF....WEBP, so we check bytes 0-3 and 8-11 separately.
_MAGIC_PREFIXES: dict[str, bytes] = {
    "jpg": b"\xff\xd8\xff",            # JPEG (also covers jpeg)
    "png": b"\x89PNG\r\n\x1a\n",       # PNG
}

# Map common extensions to the canonical type used in ALLOWED_IMAGE_TYPES.
_EXT_ALIASES: dict[str, str] = {"jpeg": "jpg"}

# Largest dimension we feed downstream; oversized frames are downscaled to
# keep detection fast and memory bounded.
_MAX_DIMENSION = 1920


def _sniff_format(content: bytes) -> str | None:
    """Return the detected image type ('jpg' | 'png' | 'webp') or None.

    Uses leading magic bytes, which clients cannot trivially spoof the way
    they can spoof a file extension or Content-Type header.
    """
    if content.startswith(_MAGIC_PREFIXES["jpg"]):
        return "jpg"
    if content.startswith(_MAGIC_PREFIXES["png"]):
        return "png"
    if (
        len(content) >= 12
        and content[0:4] == b"RIFF"
        and content[8:12] == b"WEBP"
    ):
        return "webp"
    return None


def validate_upload(
    filename: str,
    content: bytes,
    allowed_types: Sequence[str],
    max_bytes: int,
) -> str:
    """Validate an uploaded image's size and true format.

    Args:
        filename: Original client filename (used only for a friendlier error).
        content: Raw file bytes.
        allowed_types: Permitted canonical types, e.g. ``["jpg","png","webp"]``.
        max_bytes: Maximum allowed size in bytes.

    Returns:
        The detected canonical format string.

    Raises:
        HTTPException 413: file is empty or exceeds ``max_bytes``.
        HTTPException 422: bytes are not a supported/real image format, or the
            real format is not in ``allowed_types``.
    """
    size = len(content)
    if size == 0:
        raise HTTPException(
            status_code=status.HTTP_413_REQUEST_ENTITY_TOO_LARGE,
            detail="Uploaded file is empty.",
        )
    if size > max_bytes:
        raise HTTPException(
            status_code=status.HTTP_413_REQUEST_ENTITY_TOO_LARGE,
            detail=(
                f"Image exceeds the maximum size of "
                f"{max_bytes // (1024 * 1024)} MB."
            ),
        )

    detected = _sniff_format(content)
    if detected is None:
        raise HTTPException(
            status_code=status.HTTP_422_UNPROCESSABLE_ENTITY,
            detail="File is not a valid JPEG, PNG, or WEBP image.",
        )

    # Normalize the allowed list (treat 'jpeg' as 'jpg') and enforce it.
    normalized_allowed = {
        _EXT_ALIASES.get(t.lower(), t.lower()) for t in allowed_types
    }
    if detected not in normalized_allowed:
        ext = Path(filename).suffix.lstrip(".") or "unknown"
        raise HTTPException(
            status_code=status.HTTP_422_UNPROCESSABLE_ENTITY,
            detail=(
                f"Image format '{detected}' (file '.{ext}') is not allowed. "
                f"Allowed: {sorted(normalized_allowed)}."
            ),
        )
    return detected


def decode_image(content: bytes, max_dimension: int = _MAX_DIMENSION) -> np.ndarray:
    """Decode raw bytes into a BGR uint8 ndarray, downscaling if oversized.

    Args:
        content: Validated image bytes.
        max_dimension: If the longest side exceeds this, scale down preserving
            aspect ratio (keeps detection fast and memory bounded).

    Returns:
        An ``HxWx3`` uint8 BGR image (OpenCV convention).

    Raises:
        HTTPException 422: bytes cannot be decoded as an image.
    """
    buffer = np.frombuffer(content, dtype=np.uint8)
    image = cv2.imdecode(buffer, cv2.IMREAD_COLOR)  # always 3-channel BGR
    if image is None:
        raise HTTPException(
            status_code=status.HTTP_422_UNPROCESSABLE_ENTITY,
            detail="Image could not be decoded; the file may be corrupt.",
        )

    h, w = image.shape[:2]
    longest = max(h, w)
    if longest > max_dimension:
        scale = max_dimension / float(longest)
        new_size = (int(round(w * scale)), int(round(h * scale)))
        image = cv2.resize(image, new_size, interpolation=cv2.INTER_AREA)
        logger.debug("Downscaled image %dx%d → %dx%d", w, h, new_size[0], new_size[1])

    return image
