# PDF Splitter and Care Notes Application

This application allows users to view patient data and add care notes. It is designed to be used in a healthcare environment in the UK and adheres to strict data protection and security standards.

## Features

*   **Patient Data:** View patient information, including demographics and care notes.
*   **Care Notes:** Add new care notes for patients.
*   **User Authentication:** Secure user authentication using Microsoft 365 (M365).
*   **Role-Based Access Control (RBAC):** Different user roles (User, Admin) have different levels of access.
*   **Audit Trail:** All significant user actions are logged for security and compliance.

## Technology Stack

*   **Frontend:** React
*   **Backend:** Python with FastAPI
*   **Database:** PostgreSQL
*   **Authentication:** Microsoft 365 (OIDC)
*   **Deployment:** Docker, Kubernetes

## Getting Started

### Prerequisites

*   Python 3.10+
*   Node.js 16+
*   Docker
*   Docker Compose

### Installation

1.  **Clone the repository:**

    ```bash
    git clone <repository-url>
    cd <repository-directory>
    ```

2.  **Set up the backend:**

    ```bash
    cd backend
    python -m venv venv
    source venv/bin/activate
    pip install -r requirements.txt
    ```

3.  **Set up the frontend:**

    ```bash
    cd frontend
    npm install
    ```

### Configuration

1.  **Backend:**

    Create a `.env` file in the `backend` directory and add the following environment variables:

    ```
    DATABASE_URL=postgresql://user:password@localhost/mydatabase
    SECRET_KEY=your-secret-key
    M365_CLIENT_ID=your-m365-client-id
    M365_CLIENT_SECRET=your-m365-client-secret
    M365_TENANT_ID=your-m365-tenant-id
    ```

2.  **Frontend:**

    Create a `.env` file in the `frontend` directory and add the following environment variables:

    ```
    REACT_APP_API_URL=http://localhost:8000
    ```

### Running the Application

1.  **Start the database:**

    ```bash
    docker-compose up -d db
    ```

2.  **Run the backend:**

    ```bash
    cd backend
    uvicorn app.main:app --reload
    ```

3.  **Run the frontend:**

    ```bash
    cd frontend
    npm start
    ```

The application will be available at `http://localhost:3000`.

## Development

### Backend

The backend is a FastAPI application. The main application logic is in the `app` directory.

*   **`app/main.py`:** The main application file.
*   **`app/api/`:** API endpoints.
*   **`app/crud/`:** CRUD operations for the database.
*   **`app/models/`:** Database models.
*   **`app/schemas/`:** Pydantic schemas.
*   **`app/core/`:** Application configuration and core functionality.

### Frontend

The frontend is a React application. The main application logic is in the `src` directory.

*   **`src/App.js`:** The main application component.
*   **`src/components/`:** Reusable components.
*   **`src/pages/`:** Application pages.
*   **`src/services/`:** Services for communicating with the backend API.

## Testing

### Backend

```bash
cd backend
pytest
```

### Frontend

```bash
cd frontend
npm test
```

## Deployment

The application is deployed using Docker and Kubernetes. The deployment files are in the `deployment` directory.