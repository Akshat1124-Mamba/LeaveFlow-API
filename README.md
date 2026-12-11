# LeaveFlow API

[![.NET 8 Build & Test](https://github.com/Akshat1124-Mamba/LeaveFlow-API/actions/workflows/ci.yml/badge.svg)](https://github.com/Akshat1124-Mamba/LeaveFlow-API/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

An original **ASP.NET Core 8 Web API** for employee leave management, manager approval workflows, role-based access control (RBAC), and compliance audit logging — backed by **Entity Framework Core** and **Microsoft SQL Server**.

## Problem Solved

Organizations need predictable leave-approval pipelines with overlap prevention, manager-level authorization boundaries, and an immutable audit trail of every status change. LeaveFlow API implements these rules cleanly in a layered REST API with automated xUnit test coverage and Docker support.

## Key Features

- **JWT Authentication & RBAC:** `Employee`, `Manager`, and `Admin` roles enforced via `[Authorize(Roles = ...)]` and manager-to-employee ownership checks.
- **Overlap & Business Rule Validation:** Prevents overlapping `Pending`/`Approved` leave dates, enforces `EndDate >= StartDate`, and requires a reviewer comment on rejections.
- **Immutable Audit Trail (`AuditLogs`):** Records `Submitted`, `Approved`, `Rejected`, and `Cancelled` transitions with `OldValue`, `NewValue`, `PerformedByUserId`, and UTC timestamp.
- **Global Error Handling:** `ExceptionHandlingMiddleware` returns RFC 7807 `ProblemDetails` JSON responses.
- **Swagger / OpenAPI:** Interactive Swagger UI with JWT Bearer authorization support.
- **Seeded Demo Accounts:** Auto-seeds Admin, Manager, and Employee accounts on startup for instant testing.

## Tech Stack

- **Runtime & Framework:** .NET 8, ASP.NET Core Web API, C#
- **ORM & Database:** Entity Framework Core 8, Microsoft SQL Server (with InMemory option for quick local testing)
- **Auth & Security:** JWT Bearer Authentication, BCrypt password hashing
- **Testing & CI:** xUnit, GitHub Actions
- **Containers:** Docker, Docker Compose (API + SQL Server 2022)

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

### Option 1: Docker Compose (API + SQL Server 2022)
```bash
docker compose up --build
```
Open Swagger UI at `http://localhost:8080/swagger`.

### Option 2: Local .NET 8 CLI (InMemory DB)
```bash
dotnet restore
dotnet test
dotnet run --project src/LeaveFlow.Api --UseInMemoryDatabase=true
```

### Seeded Demo Credentials
- **Admin:** `admin@leaveflow.local` / `Admin@123`
- **Manager:** `manager@leaveflow.local` / `Manager@123`
- **Employee:** `employee@leaveflow.local` / `Employee@123`
