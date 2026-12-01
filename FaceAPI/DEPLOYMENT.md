# Face Recognition — Deployment Guide

End-to-end guide for deploying the **ROFIMS Face Recognition** feature on
Windows Server. It covers three moving parts:

1. **Python Face Recognition API** (FastAPI + InsightFace + FAISS) — the
   biometric engine. Has its **own database** (`FaceDB`) for face photos,
   embeddings, and a recognition log.
2. **ROFIMS .NET API** — proxies the frontend to the Python service and stores
   the **search history** in the ROFIMS database.
3. **ROFIMS Angular frontend** — the Face Search / Enrollment / History pages.

```
Browser ──HTTPS──► ROFIMS .NET API ──HTTP──► Python Face API ──► FaceDB (SQL Server)
                        │
                        └──► ROFIMS DB (EmployeeInfo, IdentityUserMapping, FaceSearchHistory)
```

> The browser **never** calls the Python API directly. All calls are
> server-to-server through the .NET API, so the Python service needs **no CORS**
> and should **not** be exposed to the public internet.

---

## 1. Architecture & key facts

| Fact | Implication for deployment |
|------|----------------------------|
| FastAPI is **ASGI** | Run with **uvicorn** (not waitress/IIS-WSGI). |
| The **FAISS index is in-process** | Run a **single worker** (`--workers 1`). Scale with threads, not workers. |
| Identity = `EmployeeInfo.EmployeeID` (int) | FaceDB stores only `employee_id`; names/ranks resolved by ROFIMS. |
| FaceDB is a **separate** database | No cross-DB foreign keys; its own connection string. |
| First start downloads `buffalo_l` (~300 MB) | Service account needs internet + a writable `%USERPROFILE%\.insightface` on first run. |
| Only the .NET API calls Python | Bind to localhost or firewall to the app server only. |

---

## 2. Prerequisites (on the server)

- **Python 3.10+** (note the exact version — the InsightFace wheel must match).
- **Microsoft ODBC Driver 18 for SQL Server** (free MSI) — required by `pyodbc`.
- **SQL Server** reachable for both `FaceDB` and the ROFIMS database.
- Outbound internet on first run (model download) — or a pre-seeded
  `.insightface\models\buffalo_l` folder.
- **.NET 10 SDK/runtime** for the ROFIMS API (already in place for ROFIMS).

---

## 3. Deploy the Python Face Recognition API

### 3.1 Copy the project
Place it somewhere stable, e.g. `C:\Apps\face_recognition_api` (the folder
containing `main.py`, `requirements.txt`, `.env.example`).

### 3.2 Create the virtual environment and install dependencies
```powershell
cd C:\Apps\face_recognition_api
python --version                       # note version → wheel tag (cp310/cp311/cp312)
python -m venv venv
.\venv\Scripts\Activate.ps1
python -m pip install --upgrade pip

# InsightFace has no Windows PyPI wheel — install a prebuilt one FIRST:
pip install cython numpy==1.26.4
pip install https://github.com/Gourieff/Assets/raw/main/Insightface/insightface-0.7.3-cp310-cp310-win_amd64.whl
#   ^ replace cp310 with your Python version

pip install -r requirements.txt
```

### 3.3 Create the FaceDB schema
Run **`database/schema.sql`** in SSMS against the SQL Server that will host
`FaceDB`. It creates the `EmployeePhotos` and `RecognitionLog` tables.

### 3.4 Configure `.env`
```powershell
copy .env.example .env
notepad .env
```
Minimum settings:

| Key | Value |
|-----|-------|
| `DB_CONNECTION_STRING` | Connection URL to **FaceDB** (see examples in `.env.example`). |
| `REQUIRE_AUTH` | `false` if firewalled to the app server; `true` for token auth. |
| `ADMIN_PASSWORD_HASH` | Required only if `REQUIRE_AUTH=true` (bcrypt hash). |
| `JWT_SECRET_KEY` | Long random string if auth is enabled. |
| `RECOGNITION_THRESHOLD` | Cosine accept threshold (default 0.50). |

Generate a bcrypt hash (auth mode):
```powershell
.\venv\Scripts\python.exe -c "from passlib.hash import bcrypt; print(bcrypt.hash('YourPassword'))"
```

> **Auth must match on both sides.** Python `REQUIRE_AUTH` ⇔ .NET
> `FaceApi:RequireAuth`; Python admin password ⇔ .NET `FaceApi:Password`.

### 3.5 Smoke test
```powershell
.\venv\Scripts\python.exe -m uvicorn main:app --host 0.0.0.0 --port 8000 --workers 1
```
- First run downloads `buffalo_l` (~300 MB).
- Verify `http://localhost:8000/health` → `status: ok` and
  `http://localhost:8000/docs`.
- Stop with `Ctrl+C`.

### 3.6 Run as a Windows Service (NSSM)

**Install NSSM first.** It's a single `.exe` — no installer. On a server without
`winget`, download and extract it directly:
```powershell
# Download + extract the stable release
Invoke-WebRequest -Uri "https://nssm.cc/release/nssm-2.24.zip" -OutFile "$env:TEMP\nssm.zip"
Expand-Archive "$env:TEMP\nssm.zip" -DestinationPath "C:\nssm" -Force

# Put the 64-bit binary on PATH
Copy-Item "C:\nssm\nssm-2.24\win64\nssm.exe" "C:\Windows\System32\nssm.exe"
nssm version          # confirm it runs
```
> If `nssm.cc` is unreachable from the server, download the zip on another
> machine and copy `win64\nssm.exe` over.

Create the log folder, then register the service (adjust the path to wherever
the project lives, e.g. `D:\RAB\face_recognition_api`):
```powershell
New-Item -ItemType Directory -Force "C:\Apps\face_recognition_api\storage\logs"

nssm install FaceRecognitionAPI "C:\Apps\face_recognition_api\venv\Scripts\python.exe" "-m uvicorn main:app --host 0.0.0.0 --port 8000 --workers 1"
nssm set FaceRecognitionAPI AppDirectory "C:\Apps\face_recognition_api"
nssm set FaceRecognitionAPI AppStdout   "C:\Apps\face_recognition_api\storage\logs\service-out.log"
nssm set FaceRecognitionAPI AppStderr   "C:\Apps\face_recognition_api\storage\logs\service-err.log"
nssm set FaceRecognitionAPI Start SERVICE_AUTO_START

# If the DB connection uses Windows/Integrated auth, run under an account
# that can reach SQL Server:
# nssm set FaceRecognitionAPI ObjectName "DOMAIN\svc_face" "Password"

nssm start FaceRecognitionAPI
```
`AppDirectory` is required so `storage/`, `.env`, and the FAISS files resolve.

Service control:
```powershell
nssm restart FaceRecognitionAPI
nssm stop FaceRecognitionAPI
nssm status FaceRecognitionAPI
# Remove:  nssm remove FaceRecognitionAPI confirm
```

> **`.env` is read only at startup.** After editing `.env` (e.g. changing
> `REQUIRE_AUTH`, the DB string, or thresholds) you **must**
> `nssm restart FaceRecognitionAPI` for changes to take effect — otherwise the
> service keeps running with the old config. A common symptom of forgetting
> this is *"Face recognition service authentication failed"* even though
> `REQUIRE_AUTH=false` in the file.

### 3.7 Lock down the network
- **Same server as the .NET API** → bind to localhost (`--host 127.0.0.1`); no
  firewall rule needed.
- **Separate server** → allow TCP 8000 only from the app server:
```powershell
New-NetFirewallRule -DisplayName "FaceAPI 8000 from AppServer" -Direction Inbound `
  -Protocol TCP -LocalPort 8000 -RemoteAddress <APP_SERVER_IP> -Action Allow
```

---

## 4. Configure the ROFIMS .NET API

### 4.1 Run the history table script
Run **`rab.Data/Sql/FaceSearchHistory.sql`** in SSMS against the **ROFIMS**
database. It creates `dbo.FaceSearchHistory` (search audit log + query image).

### 4.2 appsettings.json
```json
"FaceApi": {
  "BaseUrl": "http://localhost:8000",   // or http://<face-server-ip>:8000
  "RequireAuth": false,                  // must match Python REQUIRE_AUTH
  "Username": "admin",
  "Password": "",                        // must match Python admin password if auth on
  "MaxImageSizeMB": 10,
  "MaxFilesPerRequest": 10
},
"FaceSearchHistory": {
  "RetentionDays": 30                    // history auto-deleted after N days
}
```
Restart the ROFIMS API after editing.

### 4.3 Background cleanup job
A Hangfire recurring job **`face-search-history-cleanup`** runs daily
(19:00 UTC / 01:00 Asia-Dhaka) and deletes history rows older than
`RetentionDays`. It registers automatically on startup. You can trigger/inspect
it from the Hangfire dashboard at **`/hangfire`** → Recurring Jobs.

---

## 5. Frontend

No special build step beyond the normal Angular deployment. Pages/routes:

| Route | Purpose |
|-------|---------|
| `/employee-signature-upload` | Signature upload **+ enroll face images** for an employee. |
| `/employee-face-search` | Identify an employee from a photo. |
| `/employee-face-search-history` | Global audit log of all searches. |

The frontend calls only the ROFIMS .NET API (existing `apis.core` base URL); no
new environment entry is required.

---

## 6. Operational notes

- **Single worker only.** Multiple uvicorn workers each hold a divergent
  in-memory FAISS index. Keep `--workers 1`.
- **FAISS persistence.** The index is saved to `storage/faiss_index.bin` +
  `storage/faiss_id_map.pkl` and rebuilt from FaceDB if missing. After changing
  the FaceDB schema or wiping data, delete those two files so it rebuilds.
- **Query frame storage.** `storage/photos/queries/` keeps every recognition
  frame on the Python box. Add a scheduled cleanup if volume is high (this is
  separate from the ROFIMS-side 30-day history retention).
- **Model cache.** `buffalo_l` lives in the service account's
  `%USERPROFILE%\.insightface\models`. For offline servers, copy this folder
  from a machine that already downloaded it.
- **HTTPS.** Server-to-server over a trusted LAN, HTTP is acceptable. For TLS,
  front uvicorn with IIS + Application Request Routing (ARR), or pass
  `--ssl-keyfile/--ssl-certfile` to uvicorn.

---

## 7. Health checks & smoke test

| Check | Expected |
|-------|----------|
| `GET http://<face-host>:8000/health` | `{"status":"ok","database_connected":true,...}` |
| ROFIMS → Enroll faces for an employee | `photos_enrolled > 0` |
| ROFIMS → Face Search with that person | `matched: true` + correct employee |
| `/employee-face-search-history` | New row with picture, result, confidence, searcher |

---

## 8. Troubleshooting

| Symptom | Cause / Fix |
|---------|-------------|
| **"Face recognition service authentication failed"** | `REQUIRE_AUTH` mismatch between Python and .NET, or wrong `FaceApi:Password`. Align both sides. |
| **Logged out when using face features** | Old build: upstream 401 was surfaced as 401. Ensure the .NET build maps Face-API 401/403 → 502 (already in `EmployeeInfoController.FaceError`). Restart the .NET app. |
| **"Face recognition service is unreachable" (502/503)** | Python service down, wrong `FaceApi:BaseUrl`, or firewall. Check `nssm status` and `/health`. |
| **`pyodbc` connection error** | ODBC Driver 18 not installed, wrong `DB_CONNECTION_STRING`, or the service account can't reach SQL Server. |
| **Slow / hangs on first request** | Model still downloading on first start (~300 MB). The .NET HttpClient timeout is 120s for this reason. |
| **InsightFace install fails** | Use the prebuilt wheel matching your Python version (cp310/cp311/cp312); install `cython` + `numpy==1.26.4` first. |
| **Searcher rank/Service ID blank in history** | The logged-in user isn't linked to an employee in **IdentityUserMapping**. Map them on the Identity User Mapping screen. |
| **Recognition matches wrong/none** | Tune `RECOGNITION_THRESHOLD` in `.env`; ensure good-quality enrollment photos. |

---

## 9. Upgrade / redeploy checklist

1. `nssm stop FaceRecognitionAPI`
2. Replace code (keep `.env` and `storage/`).
3. `.\venv\Scripts\Activate.ps1` → `pip install -r requirements.txt` (if changed).
4. If FaceDB schema changed: apply the SQL, then delete
   `storage/faiss_index.bin` + `storage/faiss_id_map.pkl`.
5. `nssm start FaceRecognitionAPI` → verify `/health`.
6. Redeploy ROFIMS .NET API / frontend as usual if those changed.
