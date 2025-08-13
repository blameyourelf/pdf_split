# Project Improvement Specification

## 1. Introduction

This document outlines the specification for improving the PDF Splitter and Care Notes application. The primary goal is to refactor the existing application to enhance security, simplify the architecture, and improve maintainability, while preserving the current look and feel. The application will be brought in line with UK healthcare data protection standards, including the NHS Data Security and Protection Toolkit (DSPT).

## 2. High-Level Requirements

*   **Security:** The application must be highly secure, adhering to UK data protection laws and NHS information governance standards. This includes secure user authentication, robust access control, and protection against common web vulnerabilities.
*   **Authentication:** User authentication will be handled by Microsoft 365 (M365) in a production environment. For development and testing, a secure local authentication mechanism will be used.
*   **Data Management:** The data architecture will be simplified to use a single, robust database. The current reliance on parsing data from PDF files will be replaced with a more reliable data import and management system.
*   **User Interface:** The existing user interface will be preserved. The front-end will be updated to communicate with the new back-end API.
*   **Maintainability:** The codebase will be refactored to be more modular, well-documented, and easier to maintain and extend.

## 3. Architecture

The refactored application will follow a modern, decoupled architecture:

*   **Frontend:** A single-page application (SPA) built with a modern JavaScript framework (e.g., React, Vue.js). The existing HTML templates will be migrated to this new framework.
*   **Backend:** A RESTful API built with a modern Python framework (e.g., FastAPI, Flask with extensions). The API will handle all business logic, data processing, and communication with the database.
*   **Database:** A single PostgreSQL database will be used to store all application data. PostgreSQL is a robust, open-source object-relational database system with a strong reputation for reliability, feature robustness, and performance.

## 4. Security Specifications

### 4.1. Authentication and Authorization

*   **M365 Integration:** In a production environment, user authentication will be delegated to M365 using OpenID Connect (OIDC).
*   **Local Authentication:** For development and testing, a local authentication system will be implemented using username and password. Passwords will be securely hashed using a strong, modern algorithm (e.g., Argon2, scrypt).
*   **Role-Based Access Control (RBAC):** The application will implement RBAC to control access to different features and data. The following roles will be defined:
    *   **User:** Can view patient data and add notes.
    *   **Admin:** Can manage users, wards, and system settings.
*   **Session Management:** Secure session management will be implemented, including session timeouts and protection against session hijacking.

### 4.2. Data Protection

*   **Data Encryption:** All sensitive data will be encrypted at rest and in transit.
*   **Input Validation:** All user input will be strictly validated to prevent common vulnerabilities such as SQL injection and cross-site scripting (XSS).
*   **Auditing:** All significant actions performed by users will be logged in an audit trail. This includes logins, data access, and data modifications.

## 5. API Specification

The backend will expose a RESTful API with the following endpoints:

*   **/auth/**: User authentication and session management.
*   **/patients/**: CRUD operations for patients.
*   **/wards/**: CRUD operations for wards.
*   **/notes/**: CRUD operations for care notes.
*   **/admin/**: Endpoints for administrative tasks.

The API will be fully documented using the OpenAPI specification.

## 6. Database Schema

The database will have the following tables:

*   **users:** Stores user information, including their M365 ID, role, and preferences.
*   **patients:** Stores patient information.
*   **wards:** Stores ward information.
*   **notes:** Stores care notes, linked to patients and users.
*   **audit_log:** Stores audit trail information.

## 7. Development Plan

The development will be divided into the following phases:

1.  **Phase 1: Project Setup and Backend Refactoring**
    *   Set up the new project structure.
    *   Implement the new database schema using an ORM (e.g., SQLAlchemy).
    *   Refactor the backend to use the new architecture and database.
    *   Implement the RESTful API.
2.  **Phase 2: Frontend Migration**
    *   Set up the frontend project using a modern JavaScript framework.
    *   Migrate the existing HTML templates to the new framework.
    *   Implement communication with the backend API.
3.  **Phase 3: Security and Compliance**
    *   Implement M365 authentication.
    *   Implement RBAC and other security features.
    *   Conduct a security audit and penetration testing.
4.  **Phase 4: Testing and Deployment**
    *   Write comprehensive unit and integration tests.
    *   Set up a CI/CD pipeline for automated testing and deployment.
    *   Deploy the application to a production environment.

## 8. Technology Stack

*   **Frontend:** React or Vue.js
*   **Backend:** Python with FastAPI or Flask
*   **Database:** PostgreSQL
*   **Authentication:** M365 (OIDC)
*   **Deployment:** Docker, Kubernetes

## 9. Conclusion

This specification provides a roadmap for refactoring the PDF Splitter and Care Notes application into a secure, robust, and maintainable system. By following this plan, we can deliver a high-quality application that meets the needs of its users and complies with the stringent requirements of the UK healthcare environment.
