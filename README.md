# 🏥 Patient Management System

A production-ready, full-stack healthcare application built with **Clean Architecture** principles. This project demonstrates enterprise-grade software engineering practices including layered architecture, dependency injection, JWT authentication, role-based access control, and Docker containerization.

---

## 🚀 Quick Start (Docker)

The entire application runs with **one command**. You need [Docker](https://www.docker.com/get-started) and [Docker Compose](https://docs.docker.com/compose/install/) installed.

```bash
# 1. Clone or navigate to the project directory
cd patient-management-system

# 2. Build and start all services (database + backend + frontend)
docker-compose up --build

# 3. Wait ~30 seconds for everything to start, then open:
#    Frontend:     http://localhost:3000
#    Backend API:  http://localhost:5000/swagger
```

### Default Login Credentials

| Role   | Email                    | Password    |
|--------|--------------------------|-------------|
| Admin  | admin@hospital.com       | Admin123!   |
| Doctor | dr.smith@hospital.com    | Doctor123!  |
| Nurse  | nurse.jones@hospital.com | Nurse123!   |

### Stopping the Application

```bash
# Stop all services (data is preserved)
docker-compose down

# Stop and DELETE all data (full reset)
docker-compose down -v
```

---

## 🏗️ Architecture Overview

This project follows **Clean Architecture** (also called Onion Architecture), which separates the application into concentric layers. Each layer can only depend on layers closer to the center — never the other way around.

```
┌──────────────────────────────────────────────────┐
│                   API Layer                       │  ← Controllers, Middleware, Program.cs
│  ┌────────────────────────────────────────────┐  │
│  │           Application Layer                │  │  ← Services, DTOs, Business Logic
│  │  ┌──────────────────────────────────────┐  │  │
│  │  │       Infrastructure Layer           │  │  │  ← EF Core, Repositories, Database
│  │  │  ┌────────────────────────────────┐  │  │  │
│  │  │  │        Domain Layer            │  │  │  │  ← Entities, Interfaces (ZERO dependencies)
│  │  │  └────────────────────────────────┘  │  │  │
│  │  └──────────────────────────────────────┘  │  │
│  └────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────┘
```

**Why this matters:** The Domain Layer (your core business rules) has ZERO external dependencies. You could swap PostgreSQL for MongoDB, or ASP.NET for a console app, without touching the Domain or Application layers.

---

## 📁 Project Structure

```
patient-management-system/
├── docker-compose.yml              # Orchestrates all 3 services
├── backend/
│   ├── Dockerfile                  # Multi-stage .NET build
│   ├── PatientManagement.sln       # .NET Solution file
│   └── src/
│       ├── PatientManagement.Domain/          # Entities, Interfaces (no dependencies)
│       ├── PatientManagement.Application/     # Services, DTOs, Business Logic
│       ├── PatientManagement.Infrastructure/  # EF Core, Repositories, Database
│       └── PatientManagement.API/             # Controllers, Middleware, Configuration
└── frontend/
    ├── Dockerfile                  # Multi-stage React + nginx build
    ├── nginx.conf                  # SPA routing configuration
    └── src/
        ├── types/                  # TypeScript interfaces
        ├── services/               # API communication layer
        ├── hooks/                  # Auth context & custom hooks
        ├── components/layout/      # Sidebar, header, shared UI
        └── pages/                  # Login, Dashboard, Patients, Appointments
```

---

## 🔧 Tech Stack

### Backend
- **.NET 8** with **ASP.NET Core Web API** — HTTP framework for REST endpoints
- **Entity Framework Core** — ORM (Object-Relational Mapper) for database access
- **PostgreSQL** — Relational database for storing patient data
- **BCrypt** — Password hashing (slow by design to prevent brute-force attacks)
- **JWT (JSON Web Tokens)** — Stateless authentication tokens

### Frontend
- **React 18** with **TypeScript** — Type-safe UI framework
- **React Router v6** — Client-side routing (no page reloads)
- **Axios** — HTTP client with interceptors for auth
- **Tailwind CSS** — Utility-first styling

### DevOps
- **Docker** — Containerized builds for consistent deployments
- **Docker Compose** — Multi-service orchestration
- **Multi-stage builds** — Small production images (~25MB frontend, ~100MB backend)

---

## 📋 API Endpoints

### Authentication
| Method | Endpoint             | Description              | Auth Required |
|--------|----------------------|--------------------------|---------------|
| POST   | /api/auth/register   | Create new user account  | No            |
| POST   | /api/auth/login      | Login and get JWT token  | No            |

### Patients
| Method | Endpoint             | Description              | Auth Required |
|--------|----------------------|--------------------------|---------------|
| GET    | /api/patients        | List patients (paginated)| Yes           |
| GET    | /api/patients/:id    | Get patient details      | Yes           |
| POST   | /api/patients        | Create new patient       | Yes           |
| PUT    | /api/patients/:id    | Update patient           | Yes           |
| DELETE | /api/patients/:id    | Delete patient           | Admin only    |

### Appointments
| Method | Endpoint                          | Description            | Auth Required |
|--------|-----------------------------------|------------------------|---------------|
| GET    | /api/appointments                 | List all appointments  | Yes           |
| GET    | /api/appointments/today           | Today's appointments   | Yes           |
| GET    | /api/appointments/patient/:id     | Patient's appointments | Yes           |
| POST   | /api/appointments                 | Create appointment     | Yes           |
| PUT    | /api/appointments/:id             | Update appointment     | Yes           |
| DELETE | /api/appointments/:id             | Delete appointment     | Admin only    |

### Medical Records & Dashboard
| Method | Endpoint                          | Description            | Auth Required |
|--------|-----------------------------------|------------------------|---------------|
| GET    | /api/medicalrecords/patient/:id   | Patient's records      | Yes           |
| POST   | /api/medicalrecords               | Create record          | Doctor/Admin  |
| GET    | /api/dashboard/stats              | Dashboard statistics   | Yes           |

---

## 🔐 Security Features

- **JWT Authentication** — Tokens signed with HMAC-SHA256, 24-hour expiration
- **BCrypt Password Hashing** — Automatic salting, computationally expensive
- **Role-Based Access Control** — Admin, Doctor, Nurse roles with different permissions
- **CORS Policy** — Only whitelisted origins can call the API
- **Global Exception Handling** — Internal errors never leak to clients
- **EF Core Parameterized Queries** — SQL injection prevention built-in

---

## 🎯 Design Patterns Demonstrated

- **Repository Pattern** — Abstracts data access behind interfaces
- **Unit of Work** — Single transaction across multiple repositories
- **Dependency Injection** — Constructor injection throughout, configured in DI container
- **DTO Pattern** — Separates API contracts from internal domain entities
- **Context + Hook Pattern (React)** — Centralized auth state management
- **Protected Route Pattern** — Route guards based on authentication state
- **Controlled Components** — Form inputs fully managed by React state

---

## 🧪 Development Without Docker

If you prefer to run services individually:

### Prerequisites
- .NET 8 SDK
- Node.js 18+
- PostgreSQL 16+

### Backend
```bash
cd backend/src/PatientManagement.API
# Update appsettings.json with your local PostgreSQL connection string
dotnet run
# API runs at http://localhost:5000
```

### Frontend
```bash
cd frontend
npm install
npm start
# App runs at http://localhost:3000
```

---

## 📚 SOLID Principles Applied

- **Single Responsibility** — Each service handles one entity type, each controller one resource
- **Open/Closed** — Interfaces allow extending behavior without modifying existing code
- **Liskov Substitution** — All repositories implement IRepository<T>, fully interchangeable
- **Interface Segregation** — Specialized interfaces extend generic ones (IPatientRepository → IRepository)
- **Dependency Inversion** — High-level services depend on abstractions (interfaces), not implementations
