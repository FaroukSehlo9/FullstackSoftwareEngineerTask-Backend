# FullstackSoftwareEngineerTask-Backend

## 1. Project Overview

A starter API for Takwene's MENA Media-Tech Track & DSP Distribution domain, built with **.NET 10**, **ASP.NET Core Web API**, **EF Core with SQL Server**, and **Clean Architecture**.

The solution is split into five projects:

- `FullstackSoftwareEngineerTask.Domain` — domain base types and repository contracts.
- `FullstackSoftwareEngineerTask.Application` — generic application service and shared response types.
- `FullstackSoftwareEngineerTask.Infrastructure` — SQL Server `DBContext`, generic repository, and UnitOfWork.
- `FullstackSoftwareEngineerTask.API` — HTTP API, JWT authentication, Swagger, and middleware.
- `FullstackSoftwareEngineerTask.Tests` — xUnit test project, ready for feature tests.

The current repository is a clean base layer. Track, Artist, DSP, and TrackDistribution models and their endpoints have not been added yet.

## 2. Prerequisites

- .NET 10 SDK. `global.json` pins SDK `10.0.100` and permits later minor versions.
- SQL Server LocalDB or a SQL Server instance.
- `dotnet-ef` CLI for creating and applying EF Core migrations. Install it if needed:

  ```sh
  dotnet tool install --global dotnet-ef --version 10.0.12
  ```

## 3. Setup Instructions

Clone the repository and enter its root directory:

```sh
git clone <repository-url> FullstackSoftwareEngineerTask-Backend
cd FullstackSoftwareEngineerTask-Backend
```

Configure the SQL Server connection string and a JWT signing key containing at least 32 UTF-8 bytes. In Development, .NET User Secrets are preferred:

```sh
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<sql-server-connection-string>" --project FullstackSoftwareEngineerTask.API
dotnet user-secrets set "JwtSettings:Key" "<random-secret-at-least-32-bytes>" --project FullstackSoftwareEngineerTask.API
```

The API project already has a `UserSecretsId`. You can also put these values in `FullstackSoftwareEngineerTask.API/appsettings.Development.json` under `ConnectionStrings:DefaultConnection` and `JwtSettings:Key`; keep real credentials and production secrets out of source control.

The sample login credentials are configured by `JwtSettings:DevelopmentUser` and `JwtSettings:DevelopmentPassword` in appsettings (`admin` / `change-me`). Override them through User Secrets for local use:

```sh
dotnet user-secrets set "JwtSettings:DevelopmentUser" "<your-user-name>" --project FullstackSoftwareEngineerTask.API
dotnet user-secrets set "JwtSettings:DevelopmentPassword" "<your-password>" --project FullstackSoftwareEngineerTask.API
```

Run the API:

```sh
dotnet run --project FullstackSoftwareEngineerTask.API
```

With the provided HTTPS launch profile, Swagger UI is at [https://localhost:7043/swagger](https://localhost:7043/swagger). Swagger is also enabled by `Swagger:Enabled`.

## 4. Running EF Core Migrations

The current `DBContext` is intentionally empty and there are no migrations yet. After adding the Track, Artist, DSP, and TrackDistribution entities and registering their model configuration, create and apply a migration from the solution root:

```sh
dotnet ef migrations add <MigrationName> --project FullstackSoftwareEngineerTask.Infrastructure --startup-project FullstackSoftwareEngineerTask.API
dotnet ef database update --project FullstackSoftwareEngineerTask.Infrastructure --startup-project FullstackSoftwareEngineerTask.API
```

Configure `ConnectionStrings:DefaultConnection` before applying the migration. Database seeding is also upcoming: the target development dataset should include **at least 3 artists**, **8 tracks across multiple genres and statuses**, and **3 DSPs: Spotify, Apple Music, and YouTube**. Seeding has not been implemented in this base layer.

## 5. Obtaining & Using a JWT Token

1. Start the API and open Swagger UI, or call the login endpoint directly. The login request accepts `username` and `password` from `JwtSettings:DevelopmentUser` and `JwtSettings:DevelopmentPassword`.
2. Example with cURL (replace the credentials if you overrode the sample settings):

   ```sh
   curl -X POST "https://localhost:7043/api/Auth/Login" \
     -H "Content-Type: application/json" \
     -d '{"username":"admin","password":"change-me"}'
   ```

3. Copy the `accessToken` value from the JSON response.
4. Send it on protected requests as `Authorization: Bearer <token>`, or click Swagger's **Authorize** button and enter the bearer token.

`GET /api/Auth/Me` is the current protected example endpoint. The Track and Artist endpoints below are planned and are not available yet.

## 6. API Endpoints Overview

| Method | Endpoint | Status | Purpose |
|---|---|---|---|
| `POST` | `/api/Auth/Login` | Implemented | Authenticate configured development credentials and issue a JWT. |
| `POST` | `/api/artists` | Upcoming | Create an artist. |
| `GET` | `/api/artists` | Upcoming | List artists. |
| `POST` | `/api/tracks` | Upcoming | Create a track. |
| `GET` | `/api/tracks?artistId=&genre=&status=` | Upcoming | Filter tracks by artist, genre, or status. |
| `GET` | `/api/tracks/{id}` | Upcoming | Get a track by ID. |
| `POST` | `/api/tracks/{id}/distribute` | Upcoming | Start distribution to selected DSPs. |
| `PATCH` | `/api/tracks/{id}/status` | Upcoming | Update a track's status. |
