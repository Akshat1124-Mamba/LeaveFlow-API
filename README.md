# LeaveFlow — Full Stack .NET 8 & Angular 18 Leave Approval System

[![.NET 8 Build & Test](https://github.com/Akshat1124-Mamba/LeaveFlow-API/actions/workflows/ci.yml/badge.svg)](https://github.com/Akshat1124-Mamba/LeaveFlow-API/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

An original **Full Stack .NET 8 + Angular 18** application for employee leave management, manager approval workflows, JWT role-based access control (RBAC), and compliance audit logging — backed by **Entity Framework Core** and **Microsoft SQL Server**.

## Architecture

`mermaid
flowchart LR
    UI["Angular 18 SPA<br/>(Standalone + Bootstrap 5)"] -->|"/api/* (JWT Bearer)"| API["ASP.NET Core 8 Web API<br/>(Controllers + Middleware)"]
    API --> SVC["LeaveService & TokenService<br/>(RBAC + Overlap + Audit Rules)"]
    SVC --> EF["EF Core 8<br/>(AppDbContext)"]
    EF --> DB[("Microsoft SQL Server 2022")]
`

## Problem Solved

Organizations need predictable leave-approval pipelines with date-overlap prevention, manager-level authorization boundaries, and an immutable audit trail of every status change. LeaveFlow implements these rules end-to-end across an **ASP.NET Core 8 Web API** and an **Angular 18 + Bootstrap 5** SPA, complete with xUnit tests and Docker Compose.

## Key Features

- **JWT Authentication & RBAC (API + Angular):** `Employee`, `Manager`, and `Admin` roles enforced via `[Authorize(Roles = ...)]`, Angular route guards (`authGuard`, `roleGuard`), and a functional JWT HTTP interceptor.
- **Overlap & Business Rule Validation:** Prevents overlapping `Pending`/`Approved` leave dates, enforces `EndDate >= StartDate`, and requires a reviewer comment on rejections.
- **Immutable Audit Trail (`AuditLogs`):** Records `Submitted`, `Approved`, `Rejected`, and `Cancelled` transitions with `OldValue`, `NewValue`, `PerformedByUserId`, and UTC timestamp.
- **Angular 18 Standalone UI (`frontend/`):** Login with 1-click demo accounts, Employee leave submission/cancellation, Manager pending approvals queue, and Admin audit log viewer.
- **Global Error Handling & Swagger:** `ExceptionHandlingMiddleware` returns RFC 7807 `ProblemDetails`; Swagger UI supports Bearer JWT auth.

## Tech Stack

- **Backend:** .NET 8, ASP.NET Core Web API, C#, Entity Framework Core 8, Microsoft SQL Server
- **Frontend:** Angular 18 (Standalone Components, Signals), TypeScript, Bootstrap 5
- **Auth & Security:** JWT Bearer Authentication, BCrypt password hashing
- **Testing & CI:** xUnit, GitHub Actions
- **Containers:** Docker, Docker Compose (SQL Server 2022 + .NET API + Nginx/Angular)

## API Endpoints

| Method | Route | Access | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/register` | Public | Register a new `Employee` account |
| `POST` | `/api/auth/login` | Public | Authenticate and receive JWT token |
| `GET` | `/api/leaves/my` | Authenticated | List current user's leave requests (paginated) |
| `POST` | `/api/leaves` | Authenticated | Submit a new leave request |
| `GET` | `/api/leaves/pending` | `Manager`, `Admin` | List pending requests for direct reports (or all for Admin) |
| `PATCH` | `/api/leaves/{id}/decision` | `Manager`, `Admin` | Approve or reject a pending request |
| `DELETE` | `/api/leaves/{id}` | Authenticated | Cancel own pending request |
| `GET` | `/api/audit-logs` | `Admin` | View paginated state-change audit logs |

## Quick Start

### Option 1: Docker Compose (Full Stack: SQL Server + .NET API + Angular)
`ash
docker compose up --build
`
- **Angular App:** `http://localhost:4200`
- **Swagger UI:** `http://localhost:8080/swagger`

### Option 2: Run Backend & Frontend Locally
`ash
# Terminal 1 — .NET 8 API (InMemory DB)
dotnet restore
dotnet test
dotnet run --project src/LeaveFlow.Api --UseInMemoryDatabase=true

# Terminal 2 — Angular 18 Frontend
cd frontend
npm install
npm start
`

### Seeded Demo Credentials
- **Admin:** `admin@leaveflow.local` / `Admin@123`
- **Manager:** `manager@leaveflow.local` / `Manager@123`
- **Employee:** `employee@leaveflow.local` / `Employee@123`