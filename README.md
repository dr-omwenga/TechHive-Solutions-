# UserManagementAPI

A .NET 10 Web API for managing users with JWT authentication, Serilog-based request auditing, Swagger/OpenAPI support, and a separate NSwag client generator.

## Overview

This repository contains two projects:

- `UserManagementAPI` - the ASP.NET Core Web API
- `UserManagementAPI.ClientGenerator` - a console tool that generates a C# API client from the Swagger JSON document

The API uses:

- ASP.NET Core controllers
- Entity Framework Core with SQL Server
- JWT Bearer authentication
- Serilog for console and file logging
- Swagger / OpenAPI via Swashbuckle

## Solution Structure

```text
UserManagementAPI/
├─ UserManagementAPI.sln
├─ README.md
├─ UserManagementAPI/
│  ├─ Controllers/
│  ├─ Data/
│  ├─ Middleware/
│  ├─ Models/
│  ├─ Services/
│  ├─ Logs/
│  ├─ Program.cs
│  └─ UserManagementAPI.csproj
└─ UserManagementAPI.ClientGenerator/
   ├─ Program.cs
   └─ UserManagementAPI.ClientGenerator.csproj
```

## Features

- CRUD endpoints for user management
- JWT-protected API endpoints by default
- Development-only login endpoint for generating test tokens
- Request/response audit logging middleware
- Separate log streams for audit logs and general application logs
- OpenAPI/Swagger UI in development
- NSwag-based client code generation
- Automatic database creation and seed data on startup

## Prerequisites

- .NET SDK 10.0
- SQL Server instance available on `localhost`
- Windows authentication / trusted connection for the configured SQL Server connection string

## Packages Used

Main API project packages:

- `Microsoft.AspNetCore.Authentication.JwtBearer`
- `Microsoft.AspNetCore.OpenApi`
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Design`
- `Serilog.AspNetCore`
- `Serilog.Settings.Configuration`
- `Serilog.Sinks.Console`
- `Serilog.Sinks.File`
- `Swashbuckle.AspNetCore`

Client generator packages:

- `NSwag.CodeGeneration.CSharp`
- `NSwag.Core`

## Configuration

Key application settings live in:

- `UserManagementAPI/appsettings.json`
- `UserManagementAPI/appsettings.Development.json`

### Connection String

The API uses this SQL Server connection string by default:

```json
"ConnectionStrings": {
  "UserManagementDb": "Server=localhost;Database=UserManagementApiDb;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True"
}
```

### JWT Settings

Development JWT settings are configured in `appsettings.Development.json`:

```json
"Jwt": {
  "Issuer": "UserManagementAPI",
  "Audience": "UserManagementAPI.Client",
  "Key": "PleaseChangeThisToASecureLongJwtSigningKey12345",
  "ExpiresMinutes": 60,
  "DevUsername": "dev",
  "DevPassword": "dev123"
}
```

For any non-local usage, replace the signing key and development credentials.

## Running the API

From the repository root:

```powershell
dotnet run --project .\UserManagementAPI\UserManagementAPI.csproj
```

Default launch URLs:

- `http://localhost:5143`
- `https://localhost:7157`

Swagger UI is available in development at:

- `http://localhost:5143/swagger`
- `https://localhost:7157/swagger`

Swagger JSON is available at:

- `http://localhost:5143/swagger/v1/swagger.json`
- `https://localhost:7157/swagger/v1/swagger.json`

## Authentication

All API endpoints require a valid JWT by default.

JWT authentication is configured through `AddJwtAuthentication(...)` and applied through `UseJwtAuthentication()`.

### Development Login Endpoint

A development-only endpoint is available to generate a JWT for testing.

Endpoint:

```http
POST /auth/login
```

Request body:

```json
{
  "username": "dev",
  "password": "dev123"
}
```

Successful response:

```json
{
  "accessToken": "<jwt>",
  "tokenType": "Bearer",
  "expiresAtUtc": "2026-06-02T10:13:49.0000000Z"
}
```

Use the token in subsequent requests:

```http
Authorization: Bearer <jwt>
```

If no token is sent, or the token is invalid, protected endpoints return `401 Unauthorized`.

## API Endpoints

### Auth

- `POST /auth/login` - issues a development JWT token

### Users

- `GET /users` - get all users
- `GET /users/{id}` - get a user by ID
- `POST /users` - create a new user
- `PUT /users/{id}` - update an existing user
- `DELETE /users/{id}` - delete a user

## User Model

```json
{
  "id": 1,
  "name": "Ava Patel",
  "email": "ava.patel@techhive.local",
  "department": "HR",
  "jobTitle": "HR Specialist"
}
```

## Sample Requests

### 1. Get a token

```powershell
$loginResponse = Invoke-RestMethod -Method Post -Uri "http://localhost:5143/auth/login" -ContentType "application/json" -Body '{"username":"dev","password":"dev123"}'
$token = $loginResponse.accessToken
```

### 2. Call a protected endpoint

```powershell
Invoke-WebRequest -UseBasicParsing -Headers @{ Authorization = "Bearer $token" } -Uri "http://localhost:5143/users"
```

### 3. Create a user

```powershell
Invoke-RestMethod -Method Post -Uri "http://localhost:5143/users" `
  -Headers @{ Authorization = "Bearer $token" } `
  -ContentType "application/json" `
  -Body '{
    "name": "Mia Johnson",
    "email": "mia.johnson@techhive.local",
    "department": "Finance",
    "jobTitle": "Analyst"
  }'
```

## Database Behavior

On startup, the application:

- ensures the database exists
- seeds initial users if the table is empty

Seeded users:

- Ava Patel
- Noah Brooks

## Logging

The API uses Serilog with two separate file streams:

- `UserManagementAPI/Logs/audit-YYYYMMDD.log` - request/response audit entries from `LoggingMiddleware`
- `UserManagementAPI/Logs/app-YYYYMMDD.log` - non-middleware application logs

Audit log example:

```text
2026-06-02 08:29:33.316 +03:00 [INF] Incoming request: GET /users
2026-06-02 08:29:33.446 +03:00 [INF] Outgoing response: GET /users -> 200
```

To live-tail the audit log in PowerShell:

```powershell
Set-Location .\UserManagementAPI
Get-Content .\Logs\audit-$(Get-Date -Format yyyyMMdd).log -Wait
```

## Middleware

### LoggingMiddleware

Custom middleware logs:

- HTTP method
- request path
- response status code

### Authentication / Authorization

Authentication and authorization setup is wrapped in extension methods inside `Middleware/AuthenticationMiddlewareExtensions.cs`.

### Serilog Host Setup

Serilog host configuration is wrapped in `Middleware/SerilogMiddlewareExtensions.cs`.

## Generating a C# Client

The repository contains a separate generator project that downloads the Swagger JSON and generates a typed C# client.

Run it from the repository root:

```powershell
dotnet run --project .\UserManagementAPI.ClientGenerator\UserManagementAPI.ClientGenerator.csproj
```

Default behavior:

- Swagger URL: `http://localhost:5143/swagger/v1/swagger.json`
- Output file: `GeneratedClient.cs` in the generator project's working directory

Custom usage:

```powershell
dotnet run --project .\UserManagementAPI.ClientGenerator\UserManagementAPI.ClientGenerator.csproj -- "http://localhost:5143/swagger/v1/swagger.json" ".\GeneratedClient.cs"
```

## Building

Build the API project:

```powershell
dotnet build .\UserManagementAPI\UserManagementAPI.csproj
```

Build the whole solution:

```powershell
dotnet build .\UserManagementAPI.sln
```

## Notes

- `UserManagementAPI.http` still contains an old sample `weatherforecast` request and can be updated or removed.
- The development login endpoint is intended only for local testing.
- All protected endpoints require a JWT unless explicitly marked with `AllowAnonymous`.

## Next Improvements

Potential next steps for this project:

- replace the dev login endpoint with a real identity provider or user store
- move secrets out of appsettings into user secrets or environment variables
- add integration tests for auth and user endpoints
- add token refresh / role-based authorization if needed
