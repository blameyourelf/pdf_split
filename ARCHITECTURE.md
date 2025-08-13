## Architecture

### High-level
- **API**: FastAPI (`backend/app/main.py`) with routers in `backend/app/api/*`.
- **Domain**: SQLAlchemy ORM models in `backend/app/models.py`; CRUD helpers in `backend/app/crud.py`.
- **Schemas**: Pydantic (v1 style) response/request models in `backend/app/schemas.py`.
- **Auth**: OAuth2 password grant with JWT access tokens (`/api/token`), bcrypt hashing via Passlib.
- **DB**: PostgreSQL via SQLAlchemy engine/session in `backend/app/core/database.py`. Docker Compose provides local Postgres.
- **Migrations**: Alembic configured (`backend/alembic.ini`) but no revision files committed yet.

### Code layout
```
backend/
  app/
    api/
      patients.py
      wards.py
      notes.py
      users.py
    core/
      database.py
    crud.py
    main.py
    models.py
    schemas.py
  requirements.txt
  pyproject.toml
alembic.ini
docker-compose.yml
legacy/                # historical scripts/assets (not used by backend)
*.db, ward_*.pdf       # sample data files
```

### Request flow
1. Client calls route (e.g., `POST /api/notes/`).
2. FastAPI validates request body to Pydantic schema (v1 style).
3. Dependency `get_db()` yields a SQLAlchemy `Session` bound to Postgres.
4. Route calls `crud.*` which uses ORM models for DB operations.
5. Response model serializes ORM to JSON (`Config.orm_mode = True`).

### AuthN/AuthZ
- Current: `/api/token` issues short-lived JWT access tokens. `users.me` is protected by `OAuth2PasswordBearer` dependency.
- Gap: `patients`, `wards`, and `notes` routes do not require authentication nor enforce roles.
- Recommendation: introduce a `get_current_user` dependency on all routes, then route-level or object-level authorization (e.g., admins can manage users, clinicians can write notes, read access per ward/patient assignment).

### Database
- Connection URL is currently hard-coded. Replace with `DATABASE_URL` env var.
- Two declarative bases exist (`core/database.py` and `models.py`). Use a single source of truth to avoid metadata divergence.
- Add proper Alembic revision scripts, stop using `create_all` in production.

### Reliability and redundancy (recommended design)
- **Postgres**: Managed HA (e.g., cloud Postgres with synchronous replicas) or self-managed primary/replica with automatic failover; PITR and nightly logical backups stored offsite and encrypted.
- **API**: Run multiple app instances behind a load balancer; use a process manager (e.g., gunicorn/uvicorn workers) with health probes.
- **Statelessness**: Ensure API is stateless; session data belongs in DB/Redis, not memory.
- **Migrations**: Zero-downtime migration strategy; migration gating in CI.
- **Backpressure**: Rate limiting and request body size limits to protect resources.

### Observability
- Structured JSON logs with request IDs and user IDs (no PHI in logs).
- Metrics (latency, error rates, DB pool usage) and health endpoints.
- Tracing for slow queries and endpoints.

### Deployment notes
- There is no Dockerfile for the API. Add one and a compose/service manifest that runs the API with env vars injected.
- Configure CORS, security headers, and TLS termination at the edge.

### Data import (PDFs)
- `is_pdf_note` suggests notes can originate from parsed PDFs. If PDF ingestion is planned, isolate parsing in a separate worker, store original files in encrypted storage, and sanitize extracted text.
