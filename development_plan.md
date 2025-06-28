# Development and Refactoring Plan

This document outlines the phased development plan to refactor the PDF Split application. The goal is to improve its security, maintainability, and efficiency to a production-grade standard suitable for handling confidential information.

---

### Phase 0: Foundational Analysis & Security Triage

**Objective:** Understand the current codebase and immediately address the most critical security flaws.

1.  **Codebase Review:**
    -   Read `requirements.txt` to identify all dependencies and check for known vulnerabilities.
    -   Analyze `app.py` to understand the core application logic, routes, and request handling.
    -   Review `models.py` to understand the database schema.
    -   Examine `config.py` to identify hardcoded secrets.

2.  **Critical Security Fixes:**
    -   **Remove `token.pickle`:** Immediately remove this file from the repository and add `*.pickle` to `.gitignore`. Implement a secure alternative for token management (e.g., server-side sessions, secure database storage).
    -   **Externalize Secrets:** Modify the application to load all secrets (database URI, Flask `SECRET_KEY`, etc.) from environment variables instead of `config.py`. Introduce a `.env` file for local development (and add it to `.gitignore`).

---

### Phase 1: Project Restructuring & Modernization

**Objective:** Reorganize the project into a standard, maintainable structure and introduce modern development practices.

1.  **Introduce Blueprints:** Refactor the monolithic `app.py` by organizing routes into logical groups using Flask Blueprints (e.g., `auth`, `patients`, `admin`).
2.  **Implement Database Migrations:**
    -   Integrate `Flask-Migrate` and `Alembic`.
    -   Establish a baseline migration for the existing schema.
    -   Remove the old, script-based `migrations/` directory.
3.  **Organize Scripts:**
    -   Create a `management/` or `scripts/` directory.
    -   Move all utility scripts from the root directory into it.
    -   Consider creating a CLI runner (e.g., using `Flask-CLI` or `Click`) to provide a single entry point for these scripts.
4.  **Clean Up Anomalies:** Investigate and remove `models/UserPreference.js` if it is confirmed to be unused.

---

### Phase 2: Authentication and Feature Enhancement

**Objective:** Implement the required M365 authentication and improve core functionalities.

1.  **M365 Integration:**
    -   Research and implement OAuth 2.0/OIDC for M365 authentication.
    -   Replace the existing `login.html` flow with the M365 SSO flow.
    -   Create a user model that links database users to their M365 identity.
2.  **Background PDF Processing:**
    -   Integrate a task queue (e.g., Celery with Redis or RabbitMQ).
    -   Refactor the PDF upload/processing logic to run as a background task. This will prevent server timeouts and improve user experience.

---

### Phase 3: Testing

**Objective:** Build a comprehensive test suite to ensure application correctness and prevent regressions.

1.  **Setup Testing Framework:**
    -   Create a `tests/` directory.
    -   Configure `pytest` as the testing framework.
2.  **Write Unit Tests:**
    -   Write tests for core business logic (e.g., PDF parsing functions).
    -   Write tests for database models.
3.  **Write Integration Tests:**
    -   Write tests for key application flows, such as:
        -   User authentication and authorization.
        -   Patient data creation and retrieval.
        -   Note submission.

---

### Phase 4: Deployment Preparation

**Objective:** Prepare the application for a repeatable, secure deployment.

1.  **Containerization:** Create a `Dockerfile` to containerize the application, ensuring a consistent runtime environment.
2.  **Production Server:** Configure the app to be served by a production-grade WSGI server like Gunicorn or uWSGI.
3.  **Documentation:**
    -   Update `README.md` with new setup instructions, architecture overview, and deployment steps.
    -   Create `deployment_notes.md` to document the production deployment process.
