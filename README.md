## Care Notes (Backend)

A FastAPI backend for managing wards, patients, shift notes, and users. The project appears to be a rewrite/modernization of earlier scripts (see `legacy/` and sample ward PDFs) into a proper web API backed by PostgreSQL.

### What it does today
- **Auth**: Username/password login with JWT access tokens (bcrypt password hashing).
- **Patients**: Create and read patients.
- **Wards**: Create and read wards.
- **Notes**: Create and read notes (including a flag for notes sourced from PDFs).
- **Audit log model**: Present, but not yet exposed via API.
- **Persistence**: PostgreSQL (Docker Compose included). SQLAlchemy ORM.
- **Migrations**: Alembic configured (no version scripts committed yet). Current DB is created on startup via SQLAlchemy metadata.

### Key files
- `backend/app/main.py` – FastAPI app, router mounting, startup DB create.
- `backend/app/api/*.py` – Route modules: `patients`, `wards`, `notes`, `users`.
- `backend/app/models.py` – SQLAlchemy ORM models.
- `backend/app/schemas.py` – Pydantic schemas (v1 style).
- `backend/app/crud.py` – Data-access helpers.
- `backend/app/core/database.py` – DB engine/session configuration.
- `backend/requirements.txt` or `backend/pyproject.toml` – Python deps.
- `docker-compose.yml` – PostgreSQL service.

### Current limitations and risks (high-signal)
- **Secrets in code**: JWT `SECRET_KEY` and DB credentials are hard-coded. Move to environment vars immediately.
- **AuthZ gaps**: Most endpoints are unauthenticated/unauthorized. Only `/api/users/me` is protected. Add global auth and role checks (RBAC).
- **Two Base declarations**: `app/core/database.py` and `app/models.py` both declare `Base`; only `models.Base` is used to create tables. Centralize to a single `Base` definition.
- **Pydantic version mismatch**: `requirements.txt` pins v1; `pyproject.toml` declares v2. Align versions or migrate code to v2.
- **Schema management**: Relying on `Base.metadata.create_all` at startup; no Alembic revision files. Add migrations before deploying shared DBs.
- **No CORS, rate limiting, or request size limits**: Add for security and abuse protection.

---

## Getting started

### Prerequisites
- Python 3.10
- Docker (for PostgreSQL)

### 1) Start PostgreSQL
```bash
docker compose up -d
# Exposes Postgres on localhost:5433 with user/password from docker-compose.yml
```

### 2) Configure environment
Create a `.env` file in `backend/` (or export env vars) and remove hard-coded secrets in code (see SECURITY.md for details):
```bash
# backend/.env
DATABASE_URL=postgresql://user:password@localhost:5433/mydatabase
SECRET_KEY=replace-with-a-long-random-string
ACCESS_TOKEN_EXPIRE_MINUTES=30
ENV=local
```

If using `uvicorn`, it can load `.env` via `python-dotenv` (add dependency) or you can export variables in your shell.

### 3a) Install dependencies (pip)
```bash
cd backend
python -m venv .venv
source .venv/bin/activate
pip install -r requirements.txt
```

### 3b) Or install with Poetry
```bash
cd backend
poetry install
poetry shell
```

### 4) Run the API
```bash
cd backend
uvicorn app.main:app --reload
# API: http://127.0.0.1:8000
# Docs: http://127.0.0.1:8000/docs
```

---

## API quick start

### Obtain a token
```bash
curl -X POST http://127.0.0.1:8000/api/token \
  -H 'Content-Type: application/x-www-form-urlencoded' \
  -d 'username=alice&password=secret'
# => {"access_token":"...","token_type":"bearer"}
```
Use the token in `Authorization: Bearer <token>`.

### Create a user
```bash
curl -X POST http://127.0.0.1:8000/api/users/ \
  -H 'Content-Type: application/json' \
  -d '{"username":"alice","password":"secret","role":"admin"}'
```

### Create a patient
```bash
curl -X POST http://127.0.0.1:8000/api/patients/ \
  -H 'Content-Type: application/json' \
  -d '{"hospital_id":"H123","name":"John Smith","dob":"1970-01-01","current_ward":"Rose"}'
```

### Create a note
```bash
curl -X POST http://127.0.0.1:8000/api/notes/ \
  -H 'Content-Type: application/json' \
  -d '{"patient_id":1,"owner_id":1,"staff_name":"Nurse Joy","note_text":"Vitals stable.","ward_id":"Rose","is_pdf_note":false}'
```

### Read notes for a patient
```bash
curl http://127.0.0.1:8000/api/notes/patient/1
```

---

## Data model (summary)
- **User**: `id, username, hashed_password, role, is_active`
- **Patient**: `id, hospital_id, name, dob, current_ward, created_at, updated_at, is_active`
- **Ward**: `id, ward_number, display_name, last_updated, created_at`
- **Note**: `id, patient_id, owner_id, staff_name, note_text, ward_id, timestamp, is_pdf_note`
- **AuditLog**: `id, user_id, username, action, patient_id, timestamp`

---

## Development notes
- Prefer a single `Base` (e.g., from `app.models`) across the project to avoid divergence.
- Add Alembic versions and stop using `create_all` in production.
- Enforce authentication/authorization on all routes (see SECURITY.md).
- Add pydantic v2 migration or pin v1 everywhere.

---

## Roadmap (suggested)
- RBAC and route protection for all resources.
- Secrets via env/secret manager; remove hard-coded values.
- Alembic migrations with CI checks.
- Upload and parse PDF notes into structured records.
- Audit logging on all write/read operations involving PHI.
- Observability: structured logging, tracing, metrics.
- Hardening: CORS, rate limiting, request size limits, TLS, headers.
