# FullstackSoftwareEngineerTask-Backend

## 1. Project Overview

A starter API for Takwene's MENA Media-Tech Track & DSP Distribution domain, built with **.NET 10**, **ASP.NET Core Web API**, **EF Core with SQL Server**, and **Clean Architecture**.

The solution is split into five projects:

- `FullstackSoftwareEngineerTask.Domain` — domain base types and repository contracts.
- `FullstackSoftwareEngineerTask.Application` — generic application service and shared response types.
- `FullstackSoftwareEngineerTask.Infrastructure` — SQL Server `DBContext`, generic repository, and UnitOfWork.
- `FullstackSoftwareEngineerTask.API` — HTTP API, stateless Bearer JWT authentication, Swagger, and middleware.
- `FullstackSoftwareEngineerTask.Tests` — xUnit tests for the stateless JWT authentication baseline.

The Artist persistence model and read/create endpoints are implemented. Track, DSP, and TrackDistribution domain features remain future work.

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

Authentication is stateless Bearer JWT. Configure `ConnectionStrings:DefaultConnection` and `JwtSettings:Key` locally; both values are intentionally blank/excluded from checked-in `appsettings.json` and `appsettings.Development.json`. The JWT key must contain at least 32 UTF-8 bytes.

For reviewer convenience, a ready-to-use `secrets.json` is provided alongside the submission in the Google Drive submission document **`FIRSTNAME_SECONDNAME_FULLSTACKDEVELOPER`**. Copy its contents directly into this project's .NET User Secrets file, or apply the keys using the `dotnet user-secrets set` commands below. The project `UserSecretsId` is `FullstackSoftwareEngineerTask-Backend-LocalDevelopment`; on Windows, the file is `%APPDATA%\Microsoft\UserSecrets\FullstackSoftwareEngineerTask-Backend-LocalDevelopment\secrets.json`. User Secrets are local to your machine and are not committed to the repository.

```sh
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<sql-server-connection-string>" --project FullstackSoftwareEngineerTask.API
dotnet user-secrets set "JwtSettings:Key" "<random-secret-at-least-32-bytes>" --project FullstackSoftwareEngineerTask.API
```

The configured development login is `farouk` / `admin` (`JwtSettings:DevelopmentUser` / `JwtSettings:DevelopmentPassword`). Override them locally with User Secrets if desired:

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

The current EF model contains the Artist entity. Migration `20261212013649_AddArtistEntity` creates its table. Create future migrations from the solution root with:

```sh
dotnet ef migrations add <MigrationName> --project FullstackSoftwareEngineerTask.Infrastructure --startup-project FullstackSoftwareEngineerTask.API
dotnet ef database update --project FullstackSoftwareEngineerTask.Infrastructure --startup-project FullstackSoftwareEngineerTask.API
```

Configure `ConnectionStrings:DefaultConnection` before applying migrations. Applying migrations remains a manual step; no migration is applied automatically.

After the Artist migration has been applied, API startup runs an idempotent seeder for three sample MENA artists (Qatar, Egypt, and Jordan). It adds missing records by normalized email and does not create or update the database. If the database is unavailable or the migration has not been applied, startup logs that seeding was skipped; apply the migration and restart the API.

## 5. Obtaining & Using a JWT Token

1. Start the API and open Swagger UI, or call `POST /api/Auth/Login`. The request accepts `username` and `password` from `JwtSettings:DevelopmentUser` and `JwtSettings:DevelopmentPassword`.
2. Example with cURL (replace the sample credentials if you overrode them):

   ```sh
   curl -X POST "https://localhost:7043/api/Auth/Login" \
     -H "Content-Type: application/json" \
     -d '{"username":"farouk","password":"admin"}'
   ```

3. Copy `resource.accessToken` from the JSON response. The token is returned in the standard `GeneralResponse<T>` envelope with `resource.expiresAtUtc` and `resource.tokenType` metadata.
4. Send it on protected write requests using `Authorization: Bearer <token>`, or click Swagger's **Authorize** button and enter the bearer token. Endpoints are protected by default; explicitly anonymous login and read endpoints remain open.

`GET /api/Auth/Me` is open and returns current claims when a valid token is provided, or a null name without one. Artist listing is open; creating an artist and future endpoints require a Bearer token unless marked anonymous.

## 6. Running Tests

Run the xUnit suite from the solution root:

```sh
dotnet test FullstackSoftwareEngineerTask-Backend.slnx
```

The current tests cover `POST /api/Auth/Login` with valid credentials (`200 OK` and an `accessToken`), invalid credentials (`401 Unauthorized`), and missing or blank credentials (`400 Bad Request`). They also verify `JwtSettingsValidator` configuration rules and bearer-token access to `GET /api/Auth/Me`.

## 7. API Endpoints Overview

| Method | Endpoint | Status | Purpose |
|---|---|---|---|
| `POST` | `/api/Auth/Login` | Implemented | Authenticate the configured development user and issue a stateless JWT. |
| `POST` | `/api/artists` | Implemented (JWT required) | Create an artist. |
| `GET` | `/api/artists` | Implemented (anonymous) | List artists. |
| `POST` | `/api/tracks` | Upcoming | Create a track. |
| `GET` | `/api/tracks?artistId=&genre=&status=` | Upcoming | Filter tracks by artist, genre, or status. |
| `GET` | `/api/tracks/{id}` | Upcoming | Get a track by ID. |
| `POST` | `/api/tracks/{id}/distribute` | Upcoming | Start distribution to selected DSPs. |
| `PATCH` | `/api/tracks/{id}/status` | Upcoming | Update a track's status. |

