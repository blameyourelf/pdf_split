# Development Plan and To-Do List

This document outlines the development plan and to-do list for refactoring the PDF Splitter and Care Notes application.

## Phase 1: Project Setup and Backend Refactoring

*   **To-Do:**
    *   [ ] Set up a new project directory with a `frontend` and `backend` subdirectory.
    *   [ ] Initialize a new Python project for the backend using Poetry or a similar tool.
    *   [ ] Set up a new FastAPI application.
    *   [ ] Define the database models using SQLAlchemy.
    *   [ ] Implement the database schema using Alembic for migrations.
    *   [ ] Create a new PostgreSQL database.
    *   [ ] Implement CRUD operations for patients, wards, and notes.
    *   [ ] Implement the RESTful API endpoints.
    *   [ ] Implement user authentication and authorization for development.
    *   [ ] Write unit and integration tests for the backend.

## Phase 2: Frontend Migration

*   **To-Do:**
    *   [ ] Set up a new React project using Create React App or a similar tool.
    *   [ ] Migrate the existing HTML templates to React components.
    *   [ ] Implement routing using React Router.
    *   [ ] Implement state management using Redux or a similar tool.
    *   [ ] Implement communication with the backend API using Axios or a similar tool.
    *   [ ] Write unit and integration tests for the frontend.

## Phase 3: Security and Compliance

*   **To-Do:**
    *   [ ] Implement M365 authentication using OpenID Connect (OIDC).
    *   [ ] Implement Role-Based Access Control (RBAC) in the backend and frontend.
    *   [ ] Implement a comprehensive audit trail.
    *   [ ] Conduct a security audit and penetration testing.
    *   [ ] Address any security vulnerabilities found during the audit.

## Phase 4: Testing and Deployment

*   **To-Do:**
    *   [ ] Write end-to-end tests using Cypress or a similar tool.
    *   [ ] Set up a CI/CD pipeline using GitHub Actions or a similar tool.
    *   [ ] Create Dockerfiles for the frontend and backend.
    *   [ ] Create a `docker-compose.yml` file for local development.
    *   [ ] Create Kubernetes deployment files.
    *   [ ] Deploy the application to a staging environment for testing.
    *   [ ] Deploy the application to a production environment.