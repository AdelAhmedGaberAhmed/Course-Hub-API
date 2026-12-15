<div align="center">

# 🎓 CourseHub API

**A layered ASP.NET Core Web API for an online learning platform, built with Entity Framework Core and SQL Server.**

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-14-239120?logo=csharp&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?logo=swagger&logoColor=black)

</div>

---

## 📖 Overview

CourseHub manages the core data of an online course platform: **students**, **instructors** and **courses**. It is a learning project with two goals:

1. Practise **Entity Framework Core** (Code First, Fluent API, relationships, migrations).
2. Build a clean **3-tier architecture** that follows **separation of concerns**, as a base for learning **API security** step by step.

> [!WARNING]
> **Security is intentionally left out of this version.** There is no authentication, authorization or rate limiting, and every endpoint is public. Do not deploy it publicly or store real personal data in it. See the [security roadmap](#-roadmap).

## ✨ Features

- Full **CRUD** for Students, Instructors and Courses
- **3-tier architecture** with one-way dependencies (API → Business → Data Access)
- **Repository pattern** with generic and specific repositories
- **DTOs** for every request and response, so entities never reach the client
- **Validation** with data annotations plus business rules in the service layer
- **Global exception handling** that returns standard [Problem Details](https://www.rfc-editor.org/rfc/rfc9457) responses
- **Fluent API configurations**, one class per table
- **One-to-one**, **one-to-many** and **self-referencing** relationships
- Interactive documentation with **Swagger UI**

## 🏗️ Architecture

```mermaid
flowchart LR
    Client[Swagger / HTTP client] --> Api
    Api["CourseHub.Api<br/>Presentation"] --> Business["CourseHub.Business<br/>Business logic"]
    Business --> Data["CourseHub.DataAccess<br/>Data access"]
    Data --> DB[(SQL Server)]
```

| Layer | Responsibility | Contains |
|---|---|---|
| **CourseHub.Api** | HTTP only: receive requests, return responses | Controllers, exception handler, Swagger, configuration |
| **CourseHub.Business** | Business rules and data shaping | Services, DTOs, mappings, business exceptions |
| **CourseHub.DataAccess** | All database work | DbContext, entities, enums, table configurations, repositories |

**Rules each layer follows**

- Controllers never touch the `DbContext`. They only call service interfaces.
- Services never write EF queries. They only call repository interfaces.
- Entities never leave the business layer. Clients send and receive DTOs.
- The API registers everything through one call, `AddBusiness(...)`.

## 🗄️ Database

```mermaid
erDiagram
    Students ||--o| StudentProfiles : has
    Students ||--o{ Enrollments : makes
    Courses ||--o{ Enrollments : receives
    Instructors ||--o{ Courses : teaches
    Instructors |o--o{ Instructors : manages
```

| Table | Notes |
|---|---|
| `Students` | Unique email, status (`Active`, `Inactive`, `Suspended`) |
| `StudentProfiles` | One-to-one with `Students`, shares its primary key |
| `Instructors` | Self-reference through `ManagerId` |
| `Courses` | Unique code, level, status, belongs to one instructor |
| `Enrollments` | Links students and courses (table only, no endpoints yet) |

Delete behaviour is `Restrict` on courses and enrollments, so data in use can't be removed by accident. Deleting a student also deletes their profile.

## 📁 Project structure

```text
CourseHub.slnx
src/
├── CourseHub.Api/
│   ├── Controllers/        Students, Instructors, Courses
│   ├── Middleware/         GlobalExceptionHandler
│   ├── Properties/         launchSettings.json
│   ├── Program.cs
│   └── appsettings.json
├── CourseHub.Business/
│   ├── DTOs/               Request and response models
│   ├── Services/           CRUD logic (+ Interfaces/)
│   ├── Mappings/           Entity <-> DTO
│   ├── Exceptions/         NotFound, Conflict, BusinessRule
│   └── DependencyInjection.cs
└── CourseHub.DataAccess/
    ├── Context/            CourseHubDbContext
    ├── Entities/
    ├── Enums/
    ├── Configurations/     Fluent API, one file per table
    ├── Repositories/       (+ Interfaces/)
    └── DependencyInjection.cs
```

## 🚀 Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (Developer, Express or LocalDB)
- Visual Studio 2026 or VS Code (optional)

### 1. Clone

```bash
git clone https://github.com/<your-username>/CourseHub.git
cd CourseHub
```

### 2. Configure the connection string

Edit `src/CourseHub.Api/appsettings.json` and set `Server` to the name you use to connect in SSMS. Write each `\` as `\\`.

```json
"DefaultConnection": "Server=localhost;Database=CourseHubDb;Trusted_Connection=True;TrustServerCertificate=True"
```

| Your setup | `Server=` value |
|---|---|
| Default instance | `localhost` |
| SQL Server Express | `.\\SQLEXPRESS` |
| LocalDB | `(localdb)\\MSSQLLocalDB` |

> `TrustServerCertificate=True` is for local development only. If you use a SQL login, keep the password out of Git with [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets).

### 3. Create the database

```bash
dotnet tool install --global dotnet-ef --version "10.*"
dotnet restore
dotnet ef migrations add InitialCreate --project src/CourseHub.DataAccess --startup-project src/CourseHub.Api
dotnet ef database update --project src/CourseHub.DataAccess --startup-project src/CourseHub.Api
```

In Visual Studio's Package Manager Console:

```powershell
Add-Migration InitialCreate -Project CourseHub.DataAccess -StartupProject CourseHub.Api
Update-Database -Project CourseHub.DataAccess -StartupProject CourseHub.Api
```

### 4. Run

```bash
dotnet dev-certs https --trust   # first time only
dotnet run --project src/CourseHub.Api
```

Open Swagger at **https://localhost:7080/swagger**.

<!-- Add a screenshot of Swagger UI here:
![Swagger UI](docs/swagger.png)
-->

## 🔌 API endpoints

| Resource | List | Get one | Create | Update | Delete |
|---|---|---|---|---|---|
| **Students** | `GET /api/students` | `GET /api/students/{id}` | `POST /api/students` | `PUT /api/students/{id}` | `DELETE /api/students/{id}` |
| **Instructors** | `GET /api/instructors` | `GET /api/instructors/{id}` | `POST /api/instructors` | `PUT /api/instructors/{id}` | `DELETE /api/instructors/{id}` |
| **Courses** | `GET /api/courses` | `GET /api/courses/{id}` | `POST /api/courses` | `PUT /api/courses/{id}` | `DELETE /api/courses/{id}` |

A student's profile is sent and returned inside the student object.

### Example: create a course

Create an instructor first, because every course needs one.

`POST /api/courses`

```json
{
  "title": "EF Core Basics",
  "code": "EF101",
  "description": "Entity Framework Core from the start",
  "price": 49.99,
  "level": "Beginner",
  "durationHours": 10,
  "instructorId": 1
}
```

`201 Created`

```json
{
  "courseId": 1,
  "title": "EF Core Basics",
  "code": "EF101",
  "description": "Entity Framework Core from the start",
  "price": 49.99,
  "level": "Beginner",
  "durationHours": 10,
  "createdAt": "2026-12-15T18:30:00Z",
  "publishedAt": null,
  "status": "Draft",
  "instructorId": 1
}
```

`PUT` replaces the whole record, so send every field you want to keep. The exception is a student's `profile`: if you leave it out, it stays unchanged.

| Field | Allowed values |
|---|---|
| Course `level` | `Beginner`, `Intermediate`, `Advanced` |
| Course `status` | `Draft`, `Published`, `Archived` |
| Student `status` | `Active`, `Inactive`, `Suspended` |

## 📏 Business rules

- Student emails, instructor emails and course codes are unique.
- A course must belong to an existing instructor.
- A new course starts as `Draft`, and `publishedAt` is set the first time it becomes `Published`.
- A student's date of birth must be in the past.
- An instructor can't be placed in a circular reporting line.
- An instructor with courses or direct reports can't be deleted.
- A student or course with enrollments can't be deleted.

## ⚠️ Error handling

| Status | Meaning |
|---|---|
| `400` | Invalid input or a business rule was broken |
| `404` | Record not found |
| `409` | Duplicate value, or the record is still in use |
| `500` | Unexpected error (logged on the server, details not returned) |

## 🛠️ Troubleshooting

**`A network-related or instance-specific error occurred ... error: 40`**
The app can't find SQL Server. Copy the server name from SSMS into `Server=` in `appsettings.json`, then make sure the SQL Server service is running (`services.msc`).

**`Cannot open database "CourseHubDb"`**
The database doesn't exist yet. Run `dotnet ef database update` as shown above.

**`No migrations were found` or `Build failed`**
Run the `dotnet ef` commands from the repository root, and check that both `--project` and `--startup-project` are set.

## 🗺️ Roadmap

Already in place: DTOs that limit which fields a client can set, input validation, no `PasswordHash` in any request or response, and no internal error details sent to clients.

Still to do:

- [ ] Authentication (JWT or ASP.NET Core Identity) and password hashing
- [ ] Role-based and ownership-based authorization
- [ ] Enrollment endpoints
- [ ] Pagination, filtering and sorting on list endpoints
- [ ] Rate limiting and a CORS policy
- [ ] Security headers, HSTS and secrets management
- [ ] Unit and integration tests
- [ ] Audit logging

## 🧰 Built with

[.NET](https://dotnet.microsoft.com/) · [ASP.NET Core](https://learn.microsoft.com/aspnet/core) · [Entity Framework Core](https://learn.microsoft.com/ef/core/) · [SQL Server](https://www.microsoft.com/sql-server) · [Swashbuckle](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)

## 👤 Author

**Your Name**
GitHub: [@your-username](https://github.com/your-username) · LinkedIn: [your-profile](https://www.linkedin.com/in/your-profile)
