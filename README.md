# User Management API

A RESTful ASP.NET Core Web API for managing users with CRUD operations, data validation, custom middleware, and OpenAPI/Swagger documentation.

## Endpoints

- `GET /api/users` — Retrieve all users
- `GET /api/users/{id}` — Retrieve a single user by ID
- `POST /api/users` — Create a new user (validates input and checks for duplicate email)
- `PUT /api/users/{id}` — Update an existing user
- `DELETE /api/users/{id}` — Delete a user by ID

## Validation & Middleware

- **Validation:** Enforces required fields, string lengths, email format, and allowed roles (`Admin`, `User`, `Manager`), returning `400 Bad Request` (`ValidationProblem`) on invalid payloads and `409 Conflict` on duplicate emails.
- **Middleware:** `RequestLoggingAndExceptionMiddleware` logs HTTP method, path, status code, and elapsed milliseconds while catching unhandled exceptions and returning clean JSON errors.

## Copilot Debugging & Refinement Notes

- Used Microsoft Copilot to scaffold CRUD endpoints, DTO validation attributes, and error responses.
- Caught and fixed duplicate email conflicts during updates by excluding the current user's own `Id` when checking existing emails.
- Kept exception handling centralized in middleware rather than repeating `try/catch` blocks inside every route handler.

## Run Locally

```bash
dotnet restore
dotnet run
```
