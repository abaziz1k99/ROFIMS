"""Application configuration.

All tunable settings live here and are loaded from environment variables
(or a local ``.env`` file) via ``pydantic-settings``. Nothing sensitive is
hardcoded — secrets such as the DB connection string and JWT key must be
provided through the environment.
"""

from __future__ import annotations

from functools import lru_cache
from pathlib import Path
from typing import List

from pydantic import Field, field_validator
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    """Strongly-typed application settings.

    Values are read (in priority order) from: explicit env vars, a ``.env``
    file in the project root, then the defaults declared below.
    """

    model_config = SettingsConfigDict(
        env_file=".env",
        env_file_encoding="utf-8",
        case_sensitive=False,
        extra="ignore",
    )

    # ----------------------------------------------------------------- App
    APP_NAME: str = "Face Recognition API"
    APP_VERSION: str = "1.0.0"
    DEBUG: bool = False

    # ------------------------------------------------------------- Database
    # Example (SQL Server Express, trusted/Windows auth):
    #   DB_CONNECTION_STRING="mssql+pyodbc://@localhost\\SQLEXPRESS/FaceDB"
    #       "?driver=ODBC+Driver+18+for+SQL+Server&trusted_connection=yes"
    #       "&Encrypt=no"
    # Example (SQL auth):
    #   DB_CONNECTION_STRING="mssql+pyodbc://sa:Your_Pass@localhost,1433/FaceDB"
    #       "?driver=ODBC+Driver+18+for+SQL+Server&Encrypt=no"
    DB_CONNECTION_STRING: str = Field(
        default=(
            "mssql+pyodbc://@localhost\\SQLEXPRESS/FaceDB"
            "?driver=ODBC+Driver+18+for+SQL+Server"
            "&trusted_connection=yes&Encrypt=no"
        ),
        description="SQLAlchemy connection URL for SQL Server.",
    )
    DB_POOL_SIZE: int = 10
    DB_MAX_OVERFLOW: int = 20
    DB_ECHO: bool = False  # set True to log all SQL (debugging only)

    # -------------------------------------------------------- Storage paths
    STORAGE_ROOT: Path = Path("./storage")
    PHOTO_STORAGE_PATH: Path = Path("./storage/photos")
    FAISS_INDEX_PATH: Path = Path("./storage/faiss_index.bin")
    FAISS_ID_MAP_PATH: Path = Path("./storage/faiss_id_map.pkl")
    LOG_DIR: Path = Path("./storage/logs")

    # ------------------------------------------------------- Face / vectors
    INSIGHTFACE_MODEL: str = "buffalo_l"   # ArcFace 512-d
    EMBEDDING_DIM: int = 512
    DET_SIZE: int = 640                    # InsightFace detector input size
    USE_GPU: bool = False                  # CPU-only by default (faiss-cpu)

    # ----------------------------------------------------------- Thresholds
    RECOGNITION_THRESHOLD: float = 0.50    # cosine similarity to accept match
    QUALITY_THRESHOLD: float = 0.40        # reject enrollment below this
    TOP_K: int = 3                         # candidates returned from FAISS

    # --------------------------------------------------------------- FAISS
    FAISS_NLIST: int = 100                 # IVF cells (good up to ~250k vecs)
    FAISS_NPROBE: int = 16                 # cells probed at search time
    FAISS_TRAIN_THRESHOLD: int = 100       # min vectors before IVF training

    # ------------------------------------------------------- Image limits
    MAX_IMAGE_SIZE_MB: int = 10
    ALLOWED_IMAGE_TYPES: List[str] = ["jpg", "jpeg", "png", "webp"]
    MAX_PHOTOS_PER_MEMBER: int = 10

    # ------------------------------------------------------------- Security
    JWT_SECRET_KEY: str = Field(
        default="CHANGE_ME_IN_PRODUCTION_use_a_long_random_string",
        description="HMAC secret for signing JWTs. MUST be overridden in prod.",
    )
    JWT_ALGORITHM: str = "HS256"
    JWT_EXPIRE_MINUTES: int = 60
    REQUIRE_AUTH: bool = True               # toggle JWT enforcement globally

    # Admin login (for issuing tokens). Store ONLY a bcrypt hash, never the
    # plaintext. Generate one with:
    #   python -c "from passlib.hash import bcrypt; print(bcrypt.hash('pass'))"
    ADMIN_USERNAME: str = "admin"
    ADMIN_PASSWORD_HASH: str = Field(
        default="",
        description="bcrypt hash of the admin password; empty disables login.",
    )

    # --------------------------------------------------------- Validators
    @field_validator(
        "RECOGNITION_THRESHOLD", "QUALITY_THRESHOLD", mode="after"
    )
    @classmethod
    def _check_unit_interval(cls, v: float) -> float:
        """Thresholds must be a valid cosine-similarity range [0, 1]."""
        if not 0.0 <= v <= 1.0:
            raise ValueError("threshold must be between 0.0 and 1.0")
        return v

    @property
    def max_image_size_bytes(self) -> int:
        """Maximum accepted upload size, in bytes."""
        return self.MAX_IMAGE_SIZE_MB * 1024 * 1024

    def ensure_directories(self) -> None:
        """Create all storage directories if they do not already exist.

        Called once on application startup so the rest of the code can assume
        the paths are present.
        """
        for path in (
            self.STORAGE_ROOT,
            self.PHOTO_STORAGE_PATH,
            self.FAISS_INDEX_PATH.parent,
            self.LOG_DIR,
        ):
            path.mkdir(parents=True, exist_ok=True)


@lru_cache(maxsize=1)
def get_settings() -> Settings:
    """Return a cached singleton ``Settings`` instance.

    Using an LRU cache guarantees the ``.env`` file is parsed only once and
    that every module shares the same configuration object.
    """
    return Settings()


# Convenience module-level singleton for simple imports:
#   from config import settings
settings: Settings = get_settings()
