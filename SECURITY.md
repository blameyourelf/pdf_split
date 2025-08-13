## Security and Privacy

This application is intended to store highly sensitive healthcare data (PHI). Below is a concise threat model, current posture, and an actionable hardening plan.

### Threat model (abridged)
- **Assets**: PHI in notes/patients; user credentials; audit logs; tokens; backups.
- **Actors**: Internal staff, administrators, external attackers, malware/ransomware, curious insiders.
- **Surfaces**: HTTP API, database, CI/CD, backups, logs, file storage, PDF ingestion.

### Current posture (findings)
- **Secrets in code**: JWT `SECRET_KEY` and DB URL are hard-coded in repo.
- **AuthZ gaps**: Most routes accept unauthenticated requests; no RBAC enforced on create/read of PHI.
- **Session/Token**: Short-lived JWT without refresh or rotation; no revocation mechanism.
- **Schema management**: DB is created at startup, not via migrations; risk of drift.
- **Version mismatch**: Pydantic v1 code with v2 declared in Poetry; increases supply-chain and runtime risk.
- **No request limits**: Missing rate limiting, body size limits, and general abuse protections.
- **No CORS/security headers**: Missing strict origins and headers policy for web clients.
- **Logging**: No centralized/structured logging; unclear PHI minimization policy.
- **Audit**: Model exists, but audit logging not yet integrated into routes.

### Immediate actions (week 1)
1. **Externalize secrets**
   - Read `SECRET_KEY`, `DATABASE_URL`, and `ACCESS_TOKEN_EXPIRE_MINUTES` from environment; remove literals from source.
   - Use a secrets manager in non-local environments (e.g., AWS Secrets Manager, GCP Secret Manager, HashiCorp Vault).
2. **Enforce authentication**
   - Require `get_current_user` on all routes that access PHI; return 401/403 appropriately.
   - Implement **RBAC**: at minimum roles `admin`, `clinician`, `viewer` with route-level checks.
3. **Harden token handling**
   - Increase token entropy; at least 256-bit key. Use `HS256` or `RS256` with key rotation.
   - Add refresh tokens (httpOnly, sameSite=strict if browser-based), and a server-side denylist or versioning for revocation.
4. **Input/Output controls**
   - Add request body size limit; reject overly long `note_text`.
   - Add rate limiting per user/IP. Consider captcha or step-up auth for sensitive operations.
5. **CORS and headers**
   - Configure CORS allowlist; set `Strict-Transport-Security`, `X-Content-Type-Options`, `Referrer-Policy`, `Content-Security-Policy` (for any HTML responses), `Permissions-Policy`.
6. **Migrations**
   - Create Alembic baseline and revisions; disable `create_all` in production.
7. **Audit log**
   - Record user, action, patient_id, timestamp on all create/update/delete and on reads of PHI. Store minimal necessary data.

### Near-term (month 1)
- **Password policy**: Minimum length, complexity, and breach-check (k-Anonymity via HIBP). Account lockout/backoff on repeated failures.
- **Bcrypt settings**: Set appropriate work factor (e.g., `bcrypt` rounds that meet SLOs on your hardware). Monitor performance.
- **PII/PHI minimization**: Do not log PHI; scrub from error messages. Add data classification and retention policies.
- **Backups**: Encrypted backups with tested restore procedures. PITR; offsite storage; key management and rotation.
- **Monitoring**: Centralized logs with alerting on auth failures, unusual access patterns. Metrics and APM traces.
- **Secure build/deploy**: Pin dependencies; use Dependabot/Renovate; verify images; sign artifacts; least-privileged runtime.
- **DR planning**: Document RTO/RPO, run game days.

### Medium-term (quarter)
- **Object-level security**: Ensure users can only access patients/wards they are assigned to; beware of IDORs.
- **Data at rest**: Use encrypted storage for DB and any blob storage (PDFs). Consider per-tenant encryption if multi-tenant.
- **Key rotation**: Implement scheduled rotation for JWT keys and DB credentials; short-lived credentials via IAM where possible.
- **Privacy compliance**: Map to HIPAA/GDPR as applicable (access controls, audit, breach notification, data subject rights).
- **DLP**: Prevent exfiltration via exports; watermark and permission-checks for downloads.

### Checklist (operational)
- **Env vars**: `DATABASE_URL`, `SECRET_KEY`, `ACCESS_TOKEN_EXPIRE_MINUTES`, `ENV`, `LOG_LEVEL`, `ALLOWED_ORIGINS`.
- **Network**: API behind TLS; disable plaintext; enable trusted proxies or static egress.
- **App**: Protect all PHI endpoints; validate inputs; limit sizes; sanitize PDF text.
- **DB**: Minimal privileges for app user; separate read vs write roles where possible.
- **Logs**: Structured JSON; redact secrets/PII; restrict access.
- **Backups**: Automated, encrypted, tested restores.
- **Migrations**: Versioned; repeatable; CI gate.

### Notable code items to refactor
- `backend/app/api/users.py`: Replace inline `SECRET_KEY` with env var, add key rotation strategy.
- `backend/app/core/database.py`: Use env `DATABASE_URL`. Remove duplicate `Base` in favor of shared `models.Base`.
- Align `requirements.txt` and `pyproject.toml` for Pydantic version.

### References
- FastAPI Security: `https://fastapi.tiangolo.com/advanced/security/`
- OWASP ASVS & Top 10: `https://owasp.org/`
- HIPAA Security Rule summary: `https://www.hhs.gov/hipaa/for-professionals/security/index.html`
