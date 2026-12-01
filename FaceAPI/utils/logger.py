"""Structured logging setup.

Provides :func:`setup_logging`, called once at application startup. Emits:
  * human-readable lines to the console (stderr), and
  * a rotating file handler under the configured log directory.

Idempotent: calling it more than once will not duplicate handlers.
"""

from __future__ import annotations

import logging
import sys
from logging.handlers import RotatingFileHandler
from pathlib import Path
from typing import Optional

_CONFIGURED = False

_LOG_FORMAT = "%(asctime)s | %(levelname)-8s | %(name)s | %(message)s"
_DATE_FORMAT = "%Y-%m-%d %H:%M:%S"


def setup_logging(
    log_dir: Optional[Path] = None,
    level: Optional[int] = None,
    debug: bool = False,
    max_bytes: int = 10 * 1024 * 1024,
    backup_count: int = 5,
) -> None:
    """Configure root logging for the application.

    Args:
        log_dir: Directory for the rotating log file. If None, only console
            logging is enabled.
        level: Explicit log level. Overrides ``debug`` when provided.
        debug: When True (and ``level`` is None), use DEBUG; else INFO.
        max_bytes: Rotate the log file once it exceeds this size.
        backup_count: Number of rotated files to retain.

    Safe to call multiple times; handlers are installed only once.
    """
    global _CONFIGURED
    if _CONFIGURED:
        return

    resolved_level = level if level is not None else (
        logging.DEBUG if debug else logging.INFO
    )

    root = logging.getLogger()
    root.setLevel(resolved_level)

    formatter = logging.Formatter(fmt=_LOG_FORMAT, datefmt=_DATE_FORMAT)

    # Console handler (stderr).
    console = logging.StreamHandler(stream=sys.stderr)
    console.setLevel(resolved_level)
    console.setFormatter(formatter)
    root.addHandler(console)

    # Rotating file handler (optional).
    if log_dir is not None:
        log_dir = Path(log_dir)
        log_dir.mkdir(parents=True, exist_ok=True)
        file_handler = RotatingFileHandler(
            filename=log_dir / "app.log",
            maxBytes=max_bytes,
            backupCount=backup_count,
            encoding="utf-8",
        )
        file_handler.setLevel(resolved_level)
        file_handler.setFormatter(formatter)
        root.addHandler(file_handler)

    # Tame noisy third-party loggers.
    logging.getLogger("uvicorn.access").setLevel(logging.WARNING)
    logging.getLogger("sqlalchemy.engine").setLevel(logging.WARNING)

    _CONFIGURED = True
    logging.getLogger(__name__).info(
        "Logging configured (level=%s, file=%s)",
        logging.getLevelName(resolved_level),
        bool(log_dir),
    )


def get_logger(name: str) -> logging.Logger:
    """Return a named logger (thin convenience wrapper around stdlib)."""
    return logging.getLogger(name)
