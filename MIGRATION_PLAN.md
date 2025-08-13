## Care Notes Migration Plan to .NET (NHS On‑Prem)

This plan migrates the current Python/FastAPI backend to a modern, secure .NET stack suitable for on‑prem NHS deployment with SQL Server and Azure AD SSO. It incorporates GDPR/HIPAA, NHS Information Security and IG considerations, formal audit/retention policies, and robust testing.

### Target architecture (final state)
- **API**: .NET 8 (ASP.NET Core Minimal APIs or Controllers) with OpenAPI/Swagger.
- **AuthN**: Azure AD (Entra ID) OpenID Connect; optional local fallback only for DR testing. Tokens validated via Microsoft.Identity.Web.
- **AuthZ**: Role-based (admin/clinician/viewer) enforced via `[Authorize(Roles="...")]` + policy-based checks.
- **Data**: Microsoft SQL Server (on‑prem managed by NHS). Access via EF Core with code‑first migrations.
- **Models**: Users, Patients, Wards, Notes, AuditLogs (+ future: Settings, TemplateCategory, NoteTemplate if needed).
- **Auditing**: Structured audit on all CRUD and PHI reads; immutable store table with minimal PHI, user identity from AAD.
- **Observability**: Serilog structured logging (JSON), Application Insights compatible sinks for on‑prem collector (or ELK).
- **Packaging/Deploy**: Self‑contained build; Windows Service or IIS. Config via appsettings + environment overrides; secrets via Windows Credential Manager/KeyVault (if hybrid) or DPAPI.

### Database migration strategy
- **RDBMS**: Move from Postgres/sqlite to SQL Server.
- **Schema**: Recreate using EF Core Migrations with compatible types:
  - `User`: Id, AADObjectId (nullable if local), Username, Role, IsActive.
  - `Patient`: Id, HospitalId (unique), Name, Dob (date), CurrentWard, CreatedAt, UpdatedAt, IsActive.
  - `Ward`: Id, WardNumber (unique), DisplayName, LastUpdated, CreatedAt.
  - `Note`: Id, PatientId FK, OwnerUserId FK, StaffName, NoteText (NVARCHAR(MAX)), WardId, Timestamp (UTC), IsPdfNote.
  - `AuditLog`: Id, UserId, Username, Action, PatientId (nullable), Timestamp (UTC), Route/Ip/UserAgent (optional).
- **Data migration**:
  - If legacy PDFs remain the source of truth: keep `IsPdfNote` and parsing service; otherwise pull from EPR when available.
  - Provide a one‑time ETL from existing Postgres/sqlite into SQL Server (small console using Dapper or EF bulk insert).

### Patient page extensions (DNACPR, Treatment Escalation, NOK)
To support richer patient context on the notes page while keeping flexibility and compliance:

- Schema additions (EF Core entities, SQL Server tables):
  - `PatientClinicalStatus`
    - `Id`, `PatientId` (FK)
    - `DNACPRStatus` (enum: Unknown, NotApplicable, NotInPlace, InPlace)
    - `DNACPRDetails` (NVARCHAR(1024))
    - `DNACPRDocumentUrl` (NVARCHAR(512)) [optional link to scanned directive]
    - `DNACPRLastReviewedAt` (UTC DateTime)
    - `TreatmentEscalationLevel` (enum: WardBased, HDU, ICU, Other)
    - `TreatmentEscalationNotes` (NVARCHAR(2048))
    - `TEPDocumentUrl` (NVARCHAR(512))
    - `TEPLastReviewedAt` (UTC DateTime)
    - `EffectiveFromUtc`, `EffectiveToUtc` (versioning, optional)
    - `CreatedByUserId`, `UpdatedByUserId`, `CreatedAtUtc`, `UpdatedAtUtc`
    - Indexes: `IX_PatientClinicalStatus_PatientId`, `IX_PatientClinicalStatus_EffectiveToUtc`
  - `PatientContact`
    - `Id`, `PatientId` (FK)
    - `FullName`, `Relationship`, `Phone`, `Email`, `PreferredContactMethod` (enum)
    - `IsNextOfKin` (bit), `IsPrimary` (bit), `ConsentToContact` (bit)
    - `LastVerifiedAtUtc` (DateTime)
    - `CreatedAtUtc`, `UpdatedAtUtc`
    - Indexes: `IX_PatientContact_PatientId`, `IX_PatientContact_IsNextOfKin`

- API design:
  - GET `GET /api/patients/{id}/summary` → aggregates patient, ward, latest clinical status, NOK contacts (minimal PHI, paginated contacts if needed)
  - Clinical status
    - `GET /api/patients/{id}/clinical-status` (latest or by effective date)
    - `PUT /api/patients/{id}/clinical-status` (upsert latest; server sets audit fields)
  - Contacts
    - `GET /api/patients/{id}/contacts`
    - `POST /api/patients/{id}/contacts` (create), `PATCH /api/contacts/{contactId}` (partial update), `DELETE` (soft delete)

- RBAC and privacy:
  - View: authenticated users; configurable policy to restrict DNACPR/TEP visibility to clinician/admin if required by local policy.
  - Write: clinician/admin only. Every create/update/delete action audited.
  - Audit READ for clinical status access, recording intent minimally (no PHI in audit message).
  - Mask contact details in logs; never emit phone/email in logs.

- UI/UX (patient notes page):
  - Add cards above notes:
    - DNACPR: status pill, last reviewed timestamp, link to directive if present
    - Treatment escalation: level indicator, notes, last reviewed
    - NOK/Contacts: primary NOK with relationship and last verified; expandable list for more contacts
  - Visual alerts if DNACPR/TEP status is Unknown or review is stale (> X days, configurable).
  - Inline edit for authorized roles with optimistic concurrency (rowversion) and clear audit banners.

- Validation and lifecycle:
  - Require `LastVerifiedAtUtc` when creating/updating contacts; phone/email format validation.
  - Require review timestamps for DNACPR/TEP when status/level is set; allow document URL or stored document reference (future: blob storage integration).
  - Optional effective dating to retain history; display only active record in summary.

- Retention and audit:
  - These fields are clinical record; default retention aligns with notes (e.g., 8 years or per NHS policy).
  - Dedicated audit entries: `clinical_status.read`, `clinical_status.update`, `contact.create|update|delete` with patientId and user.

- Testing:
  - Unit: enum parsing, validation rules, effective dating logic, contact normalization.
  - Integration: authorization matrix (viewer vs clinician vs admin), audit generation on reads/writes, summary aggregation.
  - UI integration (if SPA later): e2e tests for editing flows and stale status highlighting.

### Security controls
- **SSO**: Azure AD OpenID Connect (code flow). Enforce HTTPS, validate audiences/issuers, clock skew, token lifetime.
- **RBAC**: Map AAD groups to roles; maintain local Roles table as fallback/override. Default: all authenticated users can read wards/patients; writes limited to clinician/admin. Admin manages users and templates.
- **Secrets**: No secrets in source. Use environment variables or Windows secrets store. Rotate keys regularly. Disable `create_all` analogs in prod.
- **Web hardening**: Strict CORS (known intranet origins), HSTS, X-Content-Type-Options, Referrer-Policy, CSP (if serving any UI), rate limiting and request size limits.
- **PII/PHI**: Minimize in logs; redact; use data retention policies and purge jobs. Access audit on read/write.
- **Backups and DR**: SQL Server backups (full/diff/log), encryption at rest, offsite copies, restore tests. Define RTO/RPO with NHS.

### Formal audit and retention
- **Audit scope**: Log userId (AAD OID), username, action, resource type/id, timestamp (UTC), minimal context. Log READ of PHI where feasible.
- **Retention**: Configurable via policy (e.g., 8 years for clinical notes; audit logs 1–3 years depending on NHS policy). Implement scheduled purge with legal hold exceptions.
- **Reports**: Export endpoints with filters (time range, user, action, patient). Access controlled to admins.

### Project structure (.NET)
- `src/CareNotes.Api/` ASP.NET Core API (Controllers), Swagger, DI setup
- `src/CareNotes.Domain/` Entities, value objects, interfaces
- `src/CareNotes.Infrastructure/` EF Core DbContext, Migrations, Repositories, SQL Server config
- `src/CareNotes.Application/` Use cases, services (PDF parsing adapter), policies
- `tests/Unit/` xUnit unit tests (domain, application)
- `tests/Integration/` WebApplicationFactory tests (API + EF in-memory/LocalDB)
- `ops/` deployment scripts, IIS profiles, SQL DACPAC (optional)

### Incremental migration phases
1) Foundations
- Create new `dotnet` solution in `care-notes-dotnet` folder (parallel to Python).
- Add projects (Api/Domain/Application/Infrastructure), set up DI, logging (Serilog), Swagger.
- Configure SQL Server connection, EF Core DbContext, initial migration for baseline schema.
- Add Azure AD auth (Microsoft.Identity.Web), map AAD groups to roles.
- Tests: baseline unit tests for entities and policies; integration smoke test for health endpoint.

2) Core entities and endpoints (parity)
- Implement `Patients`, `Wards`, `Notes`, `Users` endpoints mirroring current API shapes where sensible.
- Add RBAC: `[Authorize]` on all; writes restricted to clinician/admin.
- Implement audit logging middleware/service to capture user, action, resource.
- Tests: controller tests (happy/edge cases), DB tests with testcontainers/LocalDB.

3) Data migration and compatibility
- Build a one‑time ETL tool to import from existing DBs to SQL Server; validate counts and spot‑check.
- Provide connection string flags for dry‑run and mapping.
- Tests: ETL dry‑run unit tests, sample dataset import integration test.

4) PDF ingestion (optional depending on EPR)
- If still required, create a background worker (HostedService) for PDF parsing; write to `Notes` with `IsPdfNote=true`.
- Sanitization: strip sensitive metadata; validate text length; reject malformed inputs.
- Tests: parser unit tests with sample PDFs; worker integration test.

5) Observability, resilience, and hardening
- Add rate limiting and request size limits.
- Add health checks (DB, storage), readiness/startup probes.
- Configure structured logging, request correlation, and masking.
- Finalize CORS, headers, TLS, and secure config for IIS/Windows Service.
- Tests: load tests for key endpoints; security linting (e.g., DevSkim), dependency updates.

6) Cutover and DR drills
- UAT in NHS on‑prem environment; connect to SQL Server.
- Run migration; verify data and RBAC; execute acceptance tests.
- Document DR runbook; perform restore test and SSO failover simulation.

### Testing strategy
- **Unit**: Entities, policies, services; pure logic coverage targets >80%.
- **Integration**: API endpoints via WebApplicationFactory; EF Core against LocalDB/Testcontainers SQL Server.
- **Security**: AuthZ tests (role matrix), token validation tests, negative tests for over‑posting and IDOR.
- **Performance**: Notes listing pagination and search; DB index verification.
- **Migration validation**: Row counts per table; checksum subsets; sampling assertions.

### SQL Server specifics
- NVARCHAR for text fields; NVARCHAR(MAX) for `NoteText`.
- UTC datetime columns; default constraints and indexes: 
  - Unique: `Patient.HospitalId`, `Ward.WardNumber`
  - Index: `Note.PatientId`, `Note.WardId`, `Note.Timestamp DESC`, `AuditLog.Timestamp DESC`
- Application login with least privilege; separate read vs write roles optional.

### Identity and RBAC mapping
- Configure Azure AD app registration with redirect URIs for on‑prem URL.
- Map AAD Security Groups to roles via configuration:
```json
"Authorization": {
  "GroupToRole": {
    "<AAD-GUID-Admins>": "admin",
    "<AAD-GUID-Clinicians>": "clinician",
    "<AAD-GUID-Viewers>": "viewer"
  }
}
```
- Fallback local roles only for DR test accounts; disable in production by policy.

### Operational runbooks
- Start/Stop service; rotate secrets; how to apply EF Core migrations; database backup/restore steps.
- Audit export procedure; subject access requests (SAR) response workflow for GDPR.
- Data retention purge job configuration and legal hold process.

### Risks and mitigations
- **Pydantic/Poetry drift**: Superseded by .NET; keep Python tree read‑only during migration.
- **Auth gaps**: Enforced globally in .NET; legacy API remains internal only until cutover.
- **Data divergence**: Freeze writes on legacy during final cutover window; ETL re-run delta or scheduled downtime.
- **Environment variance**: Dev parity using Docker SQL Server; prod scripts documented in `ops/`.

### Next steps (actionable)
- Scaffold solution and projects; commit baseline.
- Define EF Core models from this plan; generate initial migration.
- Implement Azure AD auth and a protected `/api/health/secure` check.
- Build Patients/Wards/Notes controllers with RBAC and auditing.
- Stand up SQL Server dev instance; wire integration tests.
- Draft ETL tool scaffold for importing current data.
