# Task Management REST API — ASP.NET Core Backend Project

A portfolio-ready **C# ASP.NET Core Web API** for task and issue management. The project demonstrates backend development fundamentals including REST APIs, JWT authentication, Entity Framework Core, SQLite persistence, repository pattern, LINQ filtering, Swagger documentation, reporting endpoints, and unit tests.

## Why This Project Matters

This project was built to strengthen a junior software developer portfolio by showing practical backend skills beyond console applications. It demonstrates how to structure a real API project with authentication, database persistence, clean separation of concerns, and automated CI checks.

## Tech Stack

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- JWT Authentication
- Swagger / OpenAPI
- LINQ
- xUnit
- GitHub Actions

## Features

- User registration and login
- JWT-secured endpoints
- Password hashing with BCrypt
- Task CRUD operations
- Task status tracking:
  - Todo
  - InProgress
  - Done
  - Archived
- Priority levels:
  - Low
  - Medium
  - High
  - Critical
- Search, filtering, sorting, and pagination
- Dashboard report endpoint
- Seed users and demo tasks
- Repository pattern
- DTO-based request/response design
- Unit tests
- GitHub Actions CI workflow

## Project Structure

```text
task-management-rest-api/
├── src/
│   └── TaskManagement.Api/
│       ├── Controllers/
│       ├── Data/
│       ├── DTOs/
│       ├── Models/
│       ├── Repositories/
│       ├── Services/
│       ├── Program.cs
│       └── TaskManagement.Api.csproj
├── tests/
│   └── TaskManagement.Api.Tests/
├── docs/
│   ├── API_ENDPOINTS.md
│   └── RUN_IN_VSCODE.md
├── .github/
│   └── workflows/
│       └── dotnet-ci.yml
├── .gitignore
├── LICENSE
├── README.md
└── TaskManagementRestApi.sln
```

## How to Run

### 1. Restore dependencies

```bash
dotnet restore
```

### 2. Run the API

```bash
dotnet run --project src/TaskManagement.Api/TaskManagement.Api.csproj
```

### 3. Open Swagger

The terminal will show a local URL. Open the Swagger endpoint:

```text
https://localhost:PORT/swagger
```

## Demo Login

The database is created automatically on first run and seeded with demo users.

### Admin User

```text
Email: admin@example.com
Password: Admin123!
```

### Normal User

```text
Email: user@example.com
Password: User123!
```

## Example Workflow in Swagger

1. Run the API.
2. Open Swagger.
3. Use `POST /api/auth/login` with the admin account.
4. Copy the returned JWT token.
5. Click **Authorize** in Swagger.
6. Paste the token.
7. Test secured task endpoints.

## Main Endpoints

### Auth

- `POST /api/auth/register`
- `POST /api/auth/login`

### Tasks

- `GET /api/tasks`
- `GET /api/tasks/{id}`
- `POST /api/tasks`
- `PUT /api/tasks/{id}`
- `DELETE /api/tasks/{id}`

### Reports

- `GET /api/reports/dashboard`

## Filtering Example

```text
GET /api/tasks?status=InProgress&priority=High&search=document&page=1&pageSize=10
```

## Run Tests

```bash
dotnet test
```

## Resume Description

**Task Management REST API — C# · ASP.NET Core · EF Core · SQLite · JWT**

- Built a secure RESTful task management API using ASP.NET Core, Entity Framework Core, SQLite, JWT authentication, and Swagger documentation.
- Implemented user registration/login, password hashing, task CRUD operations, search, filtering, pagination, priority/status tracking, and dashboard reporting.
- Structured the project using DTOs, services, repository pattern, LINQ queries, unit tests, and GitHub Actions CI for automated build and test validation.

## Future Improvements

- Add refresh tokens
- Add role-based admin endpoints
- Add FluentValidation
- Add integration tests
- Add Docker support
- Deploy to Azure App Service or Render
- Add React frontend dashboard

## License

MIT License.
