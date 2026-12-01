"""JWT authentication: token issuance, verification, and the FastAPI guard.

Endpoints depend on :func:`require_auth`, which:
  * is a no-op when ``settings.REQUIRE_AUTH`` is False (handy in dev/CI), and
  * otherwise validates a ``Bearer`` JWT signed with ``settings.JWT_SECRET_KEY``.

A minimal admin login is provided so the system is usable out of the box. The
admin username and *bcrypt hash* are read from settings/env — never a plaintext
password in code. Generate a hash with::

    python -c "from passlib.hash import bcrypt; print(bcrypt.hash('your-pass'))"
"""

from __future__ import annotations

import logging
from datetime import datetime, timedelta, timezone
from typing import Any, Optional

from fastapi import Depends, HTTPException, status
from fastapi.security import HTTPAuthorizationCredentials, HTTPBearer
from jose import JWTError, jwt
from passlib.context import CryptContext

from config import settings

logger = logging.getLogger(__name__)

# Bearer scheme; auto_error=False so we can honor the REQUIRE_AUTH toggle and
# emit our own 401 rather than failing before the dependency body runs.
_bearer = HTTPBearer(auto_error=False)

_pwd_context = CryptContext(schemes=["bcrypt"], deprecated="auto")


# ------------------------------------------------------------------- tokens
def create_access_token(
    subject: str,
    extra_claims: Optional[dict[str, Any]] = None,
    expires_minutes: Optional[int] = None,
) -> tuple[str, int]:
    """Create a signed JWT.

    Args:
        subject: Value for the ``sub`` claim (e.g. username).
        extra_claims: Optional additional claims to embed.
        expires_minutes: Override token lifetime (defaults to config).

    Returns:
        ``(token, expires_in_seconds)``.
    """
    minutes = expires_minutes or settings.JWT_EXPIRE_MINUTES
    expire = datetime.now(timezone.utc) + timedelta(minutes=minutes)
    payload: dict[str, Any] = {"sub": subject, "exp": expire}
    if extra_claims:
        payload.update(extra_claims)
    token = jwt.encode(
        payload, settings.JWT_SECRET_KEY, algorithm=settings.JWT_ALGORITHM
    )
    return token, minutes * 60


def decode_token(token: str) -> dict[str, Any]:
    """Decode and verify a JWT, returning its claims.

    Raises:
        HTTPException 401: signature invalid or token expired.
    """
    try:
        return jwt.decode(
            token, settings.JWT_SECRET_KEY, algorithms=[settings.JWT_ALGORITHM]
        )
    except JWTError as exc:
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="Invalid or expired authentication token.",
            headers={"WWW-Authenticate": "Bearer"},
        ) from exc


# ------------------------------------------------------------------ login
def authenticate_admin(username: str, password: str) -> bool:
    """Verify admin credentials against the configured bcrypt hash.

    The expected username/hash come from ``settings`` (env-backed). If no hash
    is configured, authentication fails closed.
    """
    expected_user = getattr(settings, "ADMIN_USERNAME", "admin")
    expected_hash = getattr(settings, "ADMIN_PASSWORD_HASH", "")
    if not expected_hash:
        logger.warning("ADMIN_PASSWORD_HASH is not configured; login disabled.")
        return False
    if username != expected_user:
        return False
    try:
        return _pwd_context.verify(password, expected_hash)
    except Exception:  # noqa: BLE001 - malformed hash, etc.
        logger.exception("Password verification error")
        return False


# ------------------------------------------------------------------ guard
async def require_auth(
    credentials: Optional[HTTPAuthorizationCredentials] = Depends(_bearer),
) -> dict[str, Any]:
    """FastAPI dependency enforcing a valid Bearer JWT.

    Returns the decoded claims (the "principal") for downstream use. When
    ``settings.REQUIRE_AUTH`` is False, returns a synthetic anonymous principal
    without checking anything — convenient for local development.

    Raises:
        HTTPException 401: missing or invalid credentials (when auth is on).
    """
    if not settings.REQUIRE_AUTH:
        return {"sub": "anonymous", "auth": "disabled"}

    if credentials is None or not credentials.credentials:
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="Missing authentication token.",
            headers={"WWW-Authenticate": "Bearer"},
        )
    return decode_token(credentials.credentials)
