# API Endpoints

## Authentication

### Register
`POST /api/auth/register`

```json
{
  "fullName": "Youssef Mohamed",
  "email": "youssef@example.com",
  "password": "Password123!"
}
```

### Login
`POST /api/auth/login`

```json
{
  "email": "admin@example.com",
  "password": "Admin123!"
}
```

Use the returned token in Swagger using the **Authorize** button.

## Tasks

- `GET /api/tasks`
- `GET /api/tasks/{id}`
- `POST /api/tasks`
- `PUT /api/tasks/{id}`
- `DELETE /api/tasks/{id}`

Query filters:

```text
/api/tasks?status=Todo&priority=High&search=document&page=1&pageSize=10
```

## Reports

- `GET /api/reports/dashboard`

Returns totals, overdue count, tasks by status, and tasks by priority.
