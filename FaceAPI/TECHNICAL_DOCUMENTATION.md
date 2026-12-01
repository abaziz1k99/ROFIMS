# Face Recognition API — Technical Documentation

**Component:** ROFIMS Face Recognition (biometric engine)
**Version:** 1.0.0
**Stack:** Python 3.10–3.12 · FastAPI (ASGI) · InsightFace (ArcFace `buffalo_l`) · FAISS · SQL Server
**Audience:** Developers and integrators maintaining or extending the service.

> For installation / server provisioning, see [`DEPLOYMENT.md`](DEPLOYMENT.md). This
> document describes **how the system is built and why** — architecture, data
> model, request pipelines, algorithms, and the public API contract.

---

## 1. Overview

The Face Recognition API is a self-contained **biometric engine** that:

1. **Enrolls** face photos for an employee → extracts a 512-dimensional ArcFace
   embedding → stores it durably and indexes it for search.
2. **Recognizes** a face from a query image → embeds it → finds the nearest
   enrolled vector via FAISS → returns the matched employee (above a threshold).
3. **Audits** every recognition attempt and exposes face-management endpoints.

It is a **backend-only service**. In the ROFIMS deployment the browser never
calls it directly — the ROFIMS .NET API proxies all traffic server-to-server.

### Key design decisions

| Decision | Rationale |
|----------|-----------|
| **Identity = ROFIMS `EmployeeInfo.EmployeeID` (int)** | FaceDB owns *no* employee master data. It stores only `employee_id` references; names/ranks are resolved by ROFIMS. No cross-DB foreign keys. |
| **Separate database (`FaceDB`)** | Isolates biometric data with its own connection string and lifecycle. |
| **FAISS index is in-process / in-memory** | Sub-millisecond vector search. The cost is a **single-worker** constraint (each worker would hold a divergent index). |
| **SQL Server is the source of truth; FAISS is a rebuildable cache** | The `embedding` column lets the index be rebuilt from scratch at any time. |
| **L2-normalized embeddings + inner-product metric** | Cosine similarity reduces to a dot product, which FAISS optimizes heavily. |
| **Framework-agnostic services** | The service layer raises domain errors; only the API layer knows about HTTP. Keeps business logic testable. |

---

## 2. Architecture

### 2.1 Layered structure

```
┌─────────────────────────────────────────────────────────────┐
│ API layer (FastAPI)          api/routes/*.py, api/auth.py     │  HTTP, validation,
│   recognize · enroll · employees · /token · /health          │  error→status mapping
├─────────────────────────────────────────────────────────────┤
│ Service layer                services/*.py                    │  business logic,
│   RecognitionService · EnrollmentService                      │  domain errors
├─────────────────────────────────────────────────────────────┤
│ Core ML / search             core/*.py                        │  models + index
│   FaceDetector · FaceEmbedder · FaissIndex                    │
├─────────────────────────────────────────────────────────────┤
│ Persistence                  database/*.py                    │  SQLAlchemy ORM,
│   connection · models · schema.sql                            │  pyodbc → SQL Server
└─────────────────────────────────────────────────────────────┘
   Cross-cutting: config.py (settings) · utils/ (image, logging)
```

### 2.2 Process model & singletons

Expensive objects are created **once** during FastAPI's `lifespan` startup and
shared via `app.state` ([`main.py`](main.py)):

- `FaceEmbedder` — InsightFace full pack (detection + ArcFace recognition).
- `FaceDetector` — SCRFD detector (used for quality gating during enrollment).
- `FaissIndex` — loaded from disk, or **rebuilt from `EmployeePhotos`** if the
  persisted files are missing.
- `RecognitionService` / `EnrollmentService` — wire the above together.

On shutdown, the FAISS index is persisted so the next boot is fast.

### 2.3 Why a single uvicorn worker

The FAISS index lives in the worker's memory. Multiple workers would each hold
an **independent** index that diverges as enrollments happen on different
workers. Scale with **threads** (the models are read-only and thread-safe; the
index serializes access with an `RLock`), or externalize the index before going
multi-worker. Run with `--workers 1`.

---

## 3. Technology stack

| Concern | Library | Notes |
|---------|---------|-------|
| Web framework | `fastapi==0.115.6` | ASGI; auto OpenAPI at `/docs`. |
| ASGI server | `uvicorn[standard]==0.34.0` | Single worker. |
| Face detect + embed | `insightface==0.7.3` (`buffalo_l`) | SCRFD detector + ArcFace r100 (512-d). |
| Inference backend | `onnxruntime==1.20.1` | CPU by default; CUDA optional. |
| Image ops | `opencv-python-headless==4.10.0.84` | Decode, resize, alignment. |
| Vector search | `faiss-cpu==1.9.0.post1` | IVF-Flat + Flat fallback. |
| Numerics | `numpy==1.26.4` | Pinned `<2.0` for InsightFace/ONNX compat. |
| Config | `pydantic` / `pydantic-settings` | Typed `.env`-backed settings. |
| ORM / driver | `SQLAlchemy==2.0.36` / `pyodbc==5.2.0` | SQL Server via ODBC Driver 18. |
| Auth | `python-jose` / `passlib[bcrypt]` | JWT + bcrypt admin login. |
| Optional fallback | `mtcnn` (disabled) | TensorFlow-based detector; off by default. |

---

## 4. Data model

Two tables in **FaceDB**, defined authoritatively in
[`database/schema.sql`](database/schema.sql) and mirrored by SQLAlchemy ORM
classes in [`database/models.py`](database/models.py).

### 4.1 `EmployeePhotos` — enrolled faces

| Column | Type | Notes |
|--------|------|-------|
| `photo_id` | `UNIQUEIDENTIFIER` PK | Defaults to `NEWID()`. |
| `employee_id` | `INT` | ROFIMS `EmployeeInfo.EmployeeID`. **No FK** (cross-DB). Indexed. |
| `photo_path` | `NVARCHAR(500)` | Path to the original image on local disk. |
| `embedding` | `VARBINARY(MAX)` | Raw numpy float32 bytes (512 × 4 = 2048 B). **Durable source of truth for FAISS rebuilds.** |
| `quality_score` | `FLOAT` | `[0,1]`, from the detector heuristic. CHECK-constrained. |
| `source` | `NVARCHAR(30)` | `enrollment` \| `id_card` \| `manual`. |
| `is_active` | `BIT` | Soft-delete flag; inactive rows are excluded from rebuilds. |
| `created_at` | `DATETIME2(3)` | `SYSUTCDATETIME()`. |

Indexes: `IX_EmployeePhotos_employee_id` (list/load per employee),
`IX_EmployeePhotos_is_active` (startup rebuild scans active rows).

### 4.2 `RecognitionLog` — audit trail

| Column | Type | Notes |
|--------|------|-------|
| `log_id` | `UNIQUEIDENTIFIER` PK | `NEWID()`. |
| `query_image_path` | `NVARCHAR(500)` NULL | Saved query frame. |
| `matched_employee_id` | `INT` NULL | NULL on no-match. No FK. |
| `confidence_score` | `FLOAT` | Best cosine score. |
| `is_matched` | `BIT` | Whether the best score cleared the threshold. |
| `source_type` | `NVARCHAR(20)` | `cctv` \| `manual` \| `portal`. |
| `recognized_at` | `DATETIME2(3)` | `SYSUTCDATETIME()`. |

> This is the **Python-side** engine log. The ROFIMS-facing search-history audit
> (with searcher identity and query thumbnail) is a separate
> `dbo.FaceSearchHistory` table in the **ROFIMS** database, written by the .NET API.

### 4.3 Embedding serialization

Embeddings round-trip through raw bytes ([`core/embedder.py`](core/embedder.py)):

```python
FaceEmbedder.to_bytes(vec)        # np.float32 → bytes  (for VARBINARY)
FaceEmbedder.from_bytes(blob, 512)# bytes → np.float32  (on rebuild)
```

---

## 5. The recognition pipeline (`POST /recognize`)

Thin route ([`api/routes/recognize.py`](api/routes/recognize.py)) →
`RecognitionService.recognize` ([`services/recognition_service.py`](services/recognition_service.py)).

```
upload bytes
   │ 1. validate_upload()   ── size + true format via magic bytes (413 / 422)
   │ 2. decode_image()      ── bytes → BGR ndarray, downscale to ≤1920px (422 if corrupt)
   │ 3. save query frame    ── storage/photos/queries/<uuid> (audit, best-effort)
   ▼
RecognitionService.recognize()
   │ 4. embedder.embed_image()      ── detect best face + ArcFace 512-d, L2-normalized
   │                                   → NoFaceError (400) if none, still logged
   │ 5. faiss_index.search(vec, k)  ── top-k nearest by cosine (k = TOP_K = 3)
   │ 6. _resolve_candidates()       ── drop inactive photos; best score per employee
   │ 7. match = best.confidence ≥ RECOGNITION_THRESHOLD
   │ 8. _log()                      ── insert RecognitionLog (matched or not)
   ▼
RecognitionResponse { matched, employee_id, confidence, threshold, candidates, … }
```

**Notable behaviors**
- A score below threshold returns **HTTP 200 with `matched=false`** — a normal,
  audited outcome, not an error.
- Candidates are **deduplicated per employee**, keeping that person's highest
  score, then sorted descending.
- The FAISS index can briefly lead the DB; resolution **skips inactive/deleted
  photos** so a stale vector never produces a phantom match.
- Audit logging is **best-effort**: a logging failure is swallowed (rolled back
  + logged) and never fails the recognition response.

---

## 6. The enrollment pipeline (`POST /enroll/{employee_id}`)

Route ([`api/routes/enroll.py`](api/routes/enroll.py)) →
`EnrollmentService.enroll` ([`services/enrollment_service.py`](services/enrollment_service.py)).

```
for each uploaded photo (validated + decoded up front):
   │ 1. detector.detect_best()      ── SCRFD; None → reject ("No face detected")
   │ 2. quality gate                ── reject if quality_score < QUALITY_THRESHOLD
   │ 3. embedder.embed_image()      ── SAME full-frame path recognition uses
   │ 4. save original to disk       ── storage/photos/<employee_id>/<uuid>
   │ 5. stage EmployeePhoto row     ── added to session (not yet committed)
   ▼
commit all rows (durable) ── then add vectors to FAISS ── then index.save() once
```

**Notable behaviors**
- **Partial success:** good photos enroll; weak ones are reported with a reason.
  One bad image never fails the batch.
- **Per-employee cap:** `MAX_PHOTOS_PER_MEMBER` (10). Over-cap → `409 Conflict`.
- **DB-before-index ordering:** rows are committed first (source of truth), then
  the in-memory index is updated and persisted **once per request** to bound I/O.
- **Embedding consistency:** enrollment and recognition both call
  `embed_image()` (InsightFace's own landmark alignment), so enrolled and query
  vectors are directly comparable. The `FaceDetector` is used here only for the
  quality score / face presence check.

---

## 7. Core ML & vector search

### 7.1 `FaceDetector` ([`core/face_detector.py`](core/face_detector.py))

- **SCRFD** (bundled with `buffalo_l`) is the primary detector; optional MTCNN
  fallback is **disabled** (it would pull in TensorFlow).
- `detect_best()` returns the most prominent face = largest box area weighted by
  detector confidence.
- **Alignment:** crops with a 15% margin and roll-corrects using eye landmarks,
  resized to 112×112 (ArcFace input).
- **Quality score `[0,1]`** is a weighted blend: detector confidence (0.35),
  sharpness via variance-of-Laplacian (0.30), face-size ratio (0.20), brightness
  sanity (0.15). It is a *gate*, not ground truth.

### 7.2 `FaceEmbedder` ([`core/embedder.py`](core/embedder.py))

- InsightFace `buffalo_l` → **ArcFace r100, 512-d** embeddings.
- `embed_image(frame)` — highest-accuracy path; InsightFace does its own
  detection + canonical 5-point alignment, picks the largest face, L2-normalizes.
- `embed_aligned(112×112)` — embed a pre-aligned crop directly (fallback path).
- L2-normalization makes **cosine similarity == inner product**.

### 7.3 `FaissIndex` ([`core/faiss_index.py`](core/faiss_index.py))

A thread-safe, persistent ANN index mapping vectors → `(employee_id, photo_id)`.

| Aspect | Detail |
|--------|--------|
| Metric | `METRIC_INNER_PRODUCT` on unit vectors → true cosine in `[-1, 1]`. |
| Cold start (< `FAISS_TRAIN_THRESHOLD` = 100 vecs) | `IndexFlatIP` — exact brute force, no training. |
| Warm (≥ 100 vecs) | `IndexIVFFlat` (`nlist=100`, `nprobe=16`), auto-trained and migrated in place. Transparent to callers. |
| Stable ids | Wrapped in `IndexIDMap2` → supports `remove_ids` (per-photo / per-employee deletion without a full rebuild). |
| Concurrency | One `threading.RLock` serializes all add/search/remove (FAISS is not thread-safe). |
| Persistence | `storage/faiss_index.bin` (index) + `storage/faiss_id_map.pkl` (`id_map`, `next_id`, `is_ivf`). |
| Rebuild | On boot, if files are missing/invalid, rebuilt from active `EmployeePhotos`. |

**Search cost:** with IVF only `nprobe` of `nlist` cells are scanned. At 50k
vectors that is ~8k dot products → low single-digit **milliseconds**. Real
request latency is dominated by detection + embedding (model inference), not the
vector search. Tuning guidance for >250k vectors: raise `nlist` toward `√N` and
trade `nprobe` for recall vs speed.

---

## 8. Configuration ([`config.py`](config.py))

All settings are typed and read from environment / `.env` via
`pydantic-settings`. Selected keys (see [`DEPLOYMENT.md`](DEPLOYMENT.md) §3.4 and
`.env.example` for the full list):

| Key | Default | Purpose |
|-----|---------|---------|
| `DB_CONNECTION_STRING` | localhost FaceDB | SQLAlchemy URL (`mssql+pyodbc://…`). |
| `INSIGHTFACE_MODEL` | `buffalo_l` | Model pack (ArcFace 512-d). |
| `EMBEDDING_DIM` | `512` | Vector dimensionality. |
| `DET_SIZE` | `640` | Detector input resolution. |
| `USE_GPU` | `false` | CUDA provider when true (needs `faiss-gpu` / GPU ORT). |
| `RECOGNITION_THRESHOLD` | `0.50` | Cosine score to accept a match. |
| `QUALITY_THRESHOLD` | `0.40` | Reject enrollment below this quality. |
| `TOP_K` | `3` | Candidates returned from FAISS. |
| `FAISS_NLIST` / `FAISS_NPROBE` | `100` / `16` | IVF cells / cells probed. |
| `FAISS_TRAIN_THRESHOLD` | `100` | Min vectors before Flat→IVF promotion. |
| `MAX_IMAGE_SIZE_MB` | `10` | Upload size cap. |
| `MAX_PHOTOS_PER_MEMBER` | `10` | Per-employee enrollment cap. |
| `REQUIRE_AUTH` | `true` | Global JWT enforcement toggle. |
| `JWT_SECRET_KEY` / `JWT_EXPIRE_MINUTES` | — / `60` | Token signing / lifetime. |
| `ADMIN_USERNAME` / `ADMIN_PASSWORD_HASH` | `admin` / — | bcrypt-hashed admin login. |

Thresholds are validated to `[0,1]`. Storage directories are created on startup.

---

## 9. Security

- **JWT bearer auth** ([`api/auth.py`](api/auth.py)). Every functional endpoint
  depends on `require_auth`.
  - When `REQUIRE_AUTH=false`, the guard returns a synthetic anonymous principal
    (no check) — intended for a firewalled/localhost deployment.
  - When `true`, a valid `Bearer` JWT (HS256, signed with `JWT_SECRET_KEY`) is
    required; tokens are obtained from `POST /token`.
- **Admin login:** username + **bcrypt hash** from settings (never plaintext in
  code). Missing hash ⇒ login fails closed.
- **Auth must match the .NET side:** Python `REQUIRE_AUTH` ⇔ .NET
  `FaceApi:RequireAuth`; Python admin password ⇔ .NET `FaceApi:Password`.
- **Upload hardening** ([`utils/image_utils.py`](utils/image_utils.py)): true
  format checked via **magic bytes** (not the client extension/Content-Type);
  size capped; oversized frames downscaled to ≤1920px.
- **Path-traversal safe:** stored files always use server-generated UUID names,
  never the client filename.
- **No data leakage:** a catch-all exception handler returns a generic 500;
  internals are logged, never returned.
- **Network posture:** intended to bind to localhost or be firewalled to the app
  server. No CORS (no browser ever calls it directly).

---

## 10. API reference

Base URL (default): `http://localhost:8000`. Interactive docs at `/docs`.
All functional endpoints require auth when `REQUIRE_AUTH=true`.

### System
| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/health` | Status, DB connectivity, FAISS size/trained, model. Always 200; `status` is `ok` only when the DB is reachable. |
| `GET` | `/` | Landing payload pointing to `/docs`. |

### Auth
| Method | Path | Description |
|--------|------|-------------|
| `POST` | `/token` | Exchange `{username,password}` for a JWT. 401 on bad creds. |

### Recognition
| Method | Path | Body | Description |
|--------|------|------|-------------|
| `POST` | `/recognize` | `file` (image), `source_type` = `cctv`\|`manual`\|`portal` | Identify the most prominent face. Returns `RecognitionResponse`. |

Errors: `400` no face · `422` bad/invalid image or `source_type` · `413` too
large · `500` search/DB failure.

### Enrollment
| Method | Path | Body | Description |
|--------|------|------|-------------|
| `POST` | `/enroll/{employee_id}` | `files` (1..N images), `source` = `enrollment`\|`id_card`\|`manual` | Detect + quality-gate + embed + store. Partial success. Returns `EnrollResponse`. |

Errors: `409` at photo cap · `413` empty/too large · `422` invalid image/source
· `500` storage/index error.

### Employee / photo management
| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/employees/{employee_id}` | Active enrolled photo count. |
| `GET` | `/employees/{employee_id}/photos` | List active photos (no embedding bytes). |
| `GET` | `/employees/{employee_id}/photos/{photo_id}/image` | Stream a photo's bytes (ownership-checked). |
| `DELETE` | `/employees/{employee_id}` | Soft-delete all photos (`is_active=0`) + purge their FAISS vectors. Rows kept so log references stay meaningful. |
| `DELETE` | `/employees/{employee_id}/photos/{photo_id}` | Hard-delete one photo + `remove_ids` from FAISS (no rebuild). |

### Response shapes ([`api/schemas.py`](api/schemas.py))

```jsonc
// RecognitionResponse
{
  "matched": true,
  "employee_id": 12345,
  "confidence": 0.83,
  "matched_photo_path": "storage/photos/12345/ab….jpg",
  "processing_ms": 142.5,
  "threshold": 0.50,
  "log_id": "f1e2…",
  "candidates": [ { "employee_id": 12345, "confidence": 0.83 } ]
}

// EnrollResponse
{
  "employee_id": 12345,
  "photos_enrolled": 2,
  "photos_rejected": 1,
  "quality_scores": [0.71, 0.66],
  "results": [
    { "photo_id": "…", "filename": "a.jpg", "quality_score": 0.71, "enrolled": true,  "reason": null },
    { "photo_id": null, "filename": "b.jpg", "quality_score": 0.22, "enrolled": false, "reason": "Quality 0.22 below threshold 0.40." }
  ]
}
```

---

## 11. Persistence & storage layout

```
storage/
├── faiss_index.bin          # FAISS index binary
├── faiss_id_map.pkl         # {id_map, next_id, is_ivf}
├── photos/
│   ├── <employee_id>/<uuid>.jpg    # enrolled originals
│   └── queries/<uuid>.jpg          # recognition query frames (audit)
└── logs/                    # application + service logs
```

**Source-of-truth vs cache:** SQL Server (`EmployeePhotos.embedding`) is durable;
the two FAISS files are a rebuildable cache. After a FaceDB schema change or data
wipe, **delete both FAISS files** so the index rebuilds cleanly on next boot.

### Database connectivity ([`database/connection.py`](database/connection.py))
- One SQLAlchemy `Engine` (connection pool) per process; `pool_pre_ping=True`
  recovers from idle/dropped connections; `pool_recycle=1800`;
  `fast_executemany=True` for bulk inserts.
- `get_db` — request-scoped session (FastAPI dependency).
- `session_scope` — transactional context for startup/background work.
- `check_connection` — `SELECT 1` health probe (never raises).

---

## 12. Operational characteristics

| Topic | Detail |
|-------|--------|
| **Startup** | Loads InsightFace models (first run downloads `buffalo_l` ~300 MB to `%USERPROFILE%\.insightface`), then loads or rebuilds the FAISS index. |
| **Latency** | ~0.1–0.5 s/recognition on CPU, dominated by detect+embed. FAISS adds a few ms even at 50k+ vectors. GPU (`USE_GPU=true`) cuts the model stage 3–10×. |
| **Throughput** | Single worker; concurrent requests serialize at the model. Scale via threads or GPU, not extra uvicorn workers. |
| **Scaling FAISS** | Defaults fine to ~250k vectors. Beyond that raise `nlist` (~√N) and tune `nprobe`. |
| **Resilience** | Best-effort audit logging; graceful DB-health degradation; catch-all 500 handler; FAISS rebuild-from-DB on missing/corrupt files. |
| **Failure to avoid** | Running multiple workers (divergent indexes) — keep `--workers 1`. |

---

## 13. Local development

```powershell
# 1) venv on Python 3.10–3.12 (NOT 3.13/3.14 — no InsightFace wheel)
py -3.12 -m venv venv ; .\venv\Scripts\Activate.ps1
python -m pip install --upgrade pip
pip install cython numpy==1.26.4
pip install https://github.com/Gourieff/Assets/raw/main/Insightface/insightface-0.7.3-cp312-cp312-win_amd64.whl
pip install -r requirements.txt

# 2) FaceDB schema
#    run database/schema.sql in SSMS

# 3) configure .env  (copy from .env.example)

# 4) run (reload for dev)
uvicorn main:app --host 0.0.0.0 --port 8000 --reload   # dev
uvicorn main:app --host 0.0.0.0 --port 8000 --workers 1 # prod-like
```

Then open `http://localhost:8000/docs` (Swagger UI) and `GET /health`.

---

## 14. File map

| Path | Responsibility |
|------|----------------|
| [`main.py`](main.py) | App wiring, lifespan, singletons, `/health`, exception handler. |
| [`config.py`](config.py) | Typed settings (`.env`-backed). |
| [`api/routes/recognize.py`](api/routes/recognize.py) | `POST /recognize`. |
| [`api/routes/enroll.py`](api/routes/enroll.py) | `POST /enroll/{employee_id}`. |
| [`api/routes/employees.py`](api/routes/employees.py) | Employee/photo management, `/token`. |
| [`api/auth.py`](api/auth.py) | JWT issuance/verification, admin login, `require_auth`. |
| [`api/schemas.py`](api/schemas.py) | Pydantic request/response DTOs. |
| [`services/recognition_service.py`](services/recognition_service.py) | Recognition business logic. |
| [`services/enrollment_service.py`](services/enrollment_service.py) | Enrollment business logic. |
| [`core/face_detector.py`](core/face_detector.py) | SCRFD detection, alignment, quality score. |
| [`core/embedder.py`](core/embedder.py) | ArcFace embeddings + (de)serialization. |
| [`core/faiss_index.py`](core/faiss_index.py) | Thread-safe persistent FAISS ANN index. |
| [`database/connection.py`](database/connection.py) | Engine, sessions, health probe. |
| [`database/models.py`](database/models.py) | ORM models. |
| [`database/schema.sql`](database/schema.sql) | Authoritative DDL. |
| [`utils/image_utils.py`](utils/image_utils.py) | Upload validation + decode. |
| [`utils/logger.py`](utils/logger.py) | Logging setup. |

---

## 15. Glossary

- **ArcFace** — face-recognition model producing a 512-d embedding where angular
  distance encodes identity.
- **Embedding** — the numeric vector representing a face; similar faces → nearby
  vectors.
- **Cosine similarity** — angle-based closeness in `[-1,1]`; here equals the dot
  product because vectors are unit-length. The "confidence" in responses.
- **FAISS** — Facebook AI Similarity Search; the in-process vector index.
- **IVF (Inverted File)** — ANN structure partitioning vectors into cells so a
  query scans only a subset.
- **SCRFD** — the InsightFace face detector bundled with `buffalo_l`.
- **Threshold** — minimum cosine score to call a result a match
  (`RECOGNITION_THRESHOLD`).
