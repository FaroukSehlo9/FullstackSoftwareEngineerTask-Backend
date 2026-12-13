# FullstackSoftwareEngineerTask-Backend

## Project Overview

A .NET 10 Clean Architecture API for a MENA music catalog, built with ASP.NET Core, EF Core, SQL Server, and stateless JWT authentication.

The solution contains five projects:

- `FullstackSoftwareEngineerTask.Domain` — Artist, Track, DSP, and TrackDistribution entities, audit base types, enums, and repository contracts.
- `FullstackSoftwareEngineerTask.Application` — feature services, DataAnnotations DTOs, `GeneralResponse<T>`, mapping profiles, and localized messages.
- `FullstackSoftwareEngineerTask.Infrastructure` — EF Core persistence, repositories, UnitOfWork, migrations, and `DatabaseSeeder`.
- `FullstackSoftwareEngineerTask.API` — HTTP controllers, JWT authorization, request localization, Swagger, and middleware.
- `FullstackSoftwareEngineerTask.Tests` — xUnit unit and API integration tests.

## Prerequisites and Setup

- .NET 10 SDK or later; projects target `net10.0`, and CI installs the latest .NET 10 SDK.
- SQL Server for local API use (Docker Compose instructions follow). Integration tests use SQLite in-memory and do not require SQL Server.
- `dotnet-ef` 10.0.12 to generate migrations, if needed:

  ```sh
  dotnet tool install --global dotnet-ef --version 10.0.12
  ```

Set `ConnectionStrings:DefaultConnection`, a `JwtSettings:Key` of at least 32 UTF-8 bytes, `JwtSettings:Issuer`, `JwtSettings:Audience`, `Auth:Username`, and `Auth:Password` in local .NET User Secrets. Signing keys and database passwords are not checked into the repository. The hosted reviewer account below is for demo access only; configure separate credentials for local development and every deployment environment.

```sh
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<sql-server-connection-string>" --project FullstackSoftwareEngineerTask.API
dotnet user-secrets set "JwtSettings:Key" "<random-secret-at-least-32-bytes>" --project FullstackSoftwareEngineerTask.API
dotnet user-secrets set "Auth:Username" "<local-operator-username>" --project FullstackSoftwareEngineerTask.API
dotnet user-secrets set "Auth:Password" "<local-operator-password>" --project FullstackSoftwareEngineerTask.API
```

For production, set the corresponding environment variables `ConnectionStrings__DefaultConnection`, `JwtSettings__Key`, `JwtSettings__Issuer`, `JwtSettings__Audience`, `Auth__Username`, and `Auth__Password` through a deployment secret manager. Rotate any credentials previously distributed outside a secret manager.

### Local SQL Server with Docker Compose

Docker Compose starts SQL Server 2022 Developer with a persistent volume. Set `MSSQL_SA_PASSWORD` in the shell or a git-ignored `.env` file, then run:

```sh
docker compose up -d sqlserver
```

Use a connection string such as `Server=localhost,1433;Database=FullstackSoftwareEngineerTask;User Id=sa;Password=<MSSQL_SA_PASSWORD>;Encrypt=True;TrustServerCertificate=True` in User Secrets. The API does not silently switch database providers; tests use their own SQLite in-memory database. Apply migrations to the local container only when you intentionally choose to provision it.

## Base URL and API Prefix

The launch profile serves `http://localhost:5043` and `https://localhost:7043`; all API routes use the `/api` prefix. For review, the deployed API is `https://fullstacksoftwareengineertask-backend.runasp.net`; configure the frontend base URL with its `/api` prefix.

Start the API and open Swagger at `https://localhost:7043/swagger` in Development. Swagger is not enabled in production:

```sh
dotnet run --project FullstackSoftwareEngineerTask.API
```

## Authentication and Authorization

`POST /api/Auth/Login` accepts `username` and `password` and returns a JWT for valid configured credentials. Include it as `Authorization: Bearer <token>` on protected write endpoints. Controllers inherit `[Authorize]` from `BaseApiController`; login and read endpoints explicitly allow anonymous access.

An unauthenticated or invalid-token request to a protected endpoint returns HTTP 401 with a JSON `GeneralResponse<T>` body: `success: false`, a localized `message`, `status: 401`, `resource: null`, and `resourceCount: 0`. The response retains `WWW-Authenticate: Bearer`.

`GET /api/Auth/Me` requires a Bearer token and returns the authenticated user's name as a plain response object. Login, Artist, Track, DSP, and authorization error responses use the shared `GeneralResponse<T>` envelope. Successful create operations return `201 Created` with a `Location` header when a read route exists for the created resource.

### Reviewer demo account (demo only)

Use this account only to review the hosted demo. It is not for production or local development:

| Username | Password | Use |
|---|---|---|
| `farouk` | `admin` | Demo only |

Request a JWT from the deployed API:

```sh
curl -X POST "https://fullstacksoftwareengineertask-backend.runasp.net/api/Auth/Login" \
  -H "Content-Type: application/json" \
  -d '{"username":"farouk","password":"admin"}'
```

Read `resource.accessToken` from the JSON response and send it as `Authorization: Bearer <token>` to protected endpoints.

## Localization

`UseRequestLocalization` reads the request culture from `Accept-Language`. English (`en`) and Arabic (`ar`) are supported, including regional tags such as `en-US` and `ar-EG`; English is the default. Shared message text is stored in `GeneralMessages.en.resx` and `GeneralMessages.ar.resx`, and is read through `IStringLocalizer<GeneralMessages>`. This includes login/auth messages, Artist messages, Track messages, and JWT 401 challenges.

## API Endpoints

| Method | Endpoint | Access | Purpose |
|---|---|---|---|
| `POST` | `/api/Auth/Login` | Anonymous | Validate configured credentials and issue a JWT. |
| `GET` | `/api/Auth/Me` | Bearer JWT | Return the authenticated user's claim name. |
| `GET` | `/api/artists?page=1&pageSize=20` | Anonymous | Paginated artist list. |
| `GET` | `/api/artists/{id}` | Anonymous | Retrieve one artist. |
| `POST` | `/api/artists` | Bearer JWT | Validate and create an artist. |
| `GET` | `/api/tracks?artistId=&genre=&status=&page=1&pageSize=20` | Anonymous | Paginated track list with optional Artist, genre, and status filters; each item includes `artistId` and `artistName`. |
| `POST` | `/api/tracks` | Bearer JWT | Validate and create a track. |
| `GET` | `/api/tracks/{id}` | Anonymous | Return track details, including `artistId`, `artistName`, and DSP distribution statuses. |
| `GET` | `/api/tracks/{id}/details` | Anonymous | Return core track fields, an `artists` list with ArtistDto details, and a `dsps` list with DSP and distribution details. |
| `POST` | `/api/tracks/{id}/distribute` | Bearer JWT | Submit a track to one or more DSPs. A Draft track becomes Submitted; duplicate track/DSP submissions are rejected. |
| `PATCH` | `/api/tracks/{id}/status` | Bearer JWT | Update the track status (`Draft`, `Submitted`, or `Distributed`). |
| `GET` | `/api/dsps?page=1&pageSize=20` | Anonymous | Paginated DSP IDs and names in `GeneralResponse<List<DspDto>>`. |
| `GET` | `/api/Enums` | Anonymous | List CommonEnums enum names and values. |
| `GET` | `/api/Enums/{enumName}` | Anonymous | Look up an enum name case-insensitively. |
| `GET` | `/api/Enums/TrackStatus` | Anonymous | Return TrackStatus values; shown as an explicit operation under the `Enums` Swagger tag. |
| `GET` | `/api/Enums/DistributionStatus` | Anonymous | Return DistributionStatus values; shown as an explicit operation under the `Enums` Swagger tag. |

Successful and feature-level error responses use `GeneralResponse<T>`. Artist email and Track ISRC values are trimmed and checked for uniqueness; Track ISRC is normalized to uppercase. Track status values are `Draft`, `Submitted`, and `Distributed`.

Track creation requires a non-empty `artistId` and valid release date before checking the Artist foreign key. `PATCH /api/tracks/{id}/status` requires a status and permits forward transitions Draft → Submitted → Distributed (no reverse transition); distribution submission also moves a Draft track to Submitted.

Track ISRCs must contain exactly 12 characters: a two-letter country code, three-character registrant code, two-digit year, and five-digit designation. Hyphens are not accepted. `TrackInput` validation and its OpenAPI description expose the format. Lists accept `page` and `pageSize` (defaults 1 and 20; maximum page size 100); responses include the returned page's `resourceCount` and `pagination` metadata with total count and pages. Invalid model state and page settings return localized `GeneralResponse<T>` bodies. Unknown routes and missing resource IDs return 404 envelopes.

### Track model

`Track` inherits the shared `Auditable` base and contains `Id`, `Title`, required `ArtistId`, unique `Isrc`, `ReleaseDate` (`DateOnly`), `Genre`, and `Status`, plus the creation audit fields `CreatedBy` and `CreatedAtUtc`. `ArtistId` is a foreign key to `Artist`. `TrackStatus` is defined in `FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums` under `Domain/Helpers/CommonEnums`, separate from the entity folder.

`Dsp` has an `Id`, unique `Name` (seeded examples: Spotify, Apple Music, YouTube), and the `Auditable` creation fields. `TrackDistribution` has an `Id`, `TrackId`, `DspId`, UTC `SubmittedAt`, `DistributionStatus` (`Pending`, `Live`, `Rejected`) from `CommonEnums`, and the same creation audit fields. Each distribution links a Track and a DSP, and a track can have at most one distribution for a given DSP.

Track list and single-track responses include both `ArtistId` and the related `ArtistName`. The dedicated full-details response at `GET /api/tracks/{id}/details` returns the track fields, the associated artist's `ArtistDto` in `artists`, and its DSP distribution information in `dsps` (`DspId`, `DspName`, `DistributionId`, status, and submission time). `GET /api/dsps` provides the available DSP IDs and names in a localized `GeneralResponse<List<DspDto>>` with a resource count.

`EnumsController` is anonymous and grouped under the `Enums` Swagger tag. It exposes the list and case-insensitive lookup routes plus explicit `TrackStatus` and `DistributionStatus` routes. All return the shared `GeneralResponse<T>` envelope with enum names and integer values.

## EF Core Migrations and Seeding

The migrations include `20261212013649_AddArtistEntity`, `20261212032557_AddTrackEntity`, and `AddDspAndTrackDistribution`. The DSP/distribution migration creates the DSP table with a unique name index and TrackDistribution with Track/DSP foreign keys and a unique `(TrackId, DspId)` constraint. Migrations are not applied automatically; apply them manually with `dotnet ef database update` when you choose to update a configured database.

Generate a future migration from the solution root with:

```sh
dotnet ef migrations add <MigrationName> --project FullstackSoftwareEngineerTask.Infrastructure --startup-project FullstackSoftwareEngineerTask.API
```

Apply migrations only when you intentionally choose to update a configured database:

```sh
dotnet ef database update --project FullstackSoftwareEngineerTask.Infrastructure --startup-project FullstackSoftwareEngineerTask.API
```

At API startup, `DatabaseSeeder` idempotently adds three sample artists, nine linked sample tracks, three DSPs (Spotify, Apple Music, and YouTube), and three sample distribution rows for all seeded Distributed tracks when missing. The tracks span Pop, Jazz, Arabic Pop, Electronic, Hip-Hop, Indie, and Classical Fusion, and cover `Draft`, `Submitted`, and `Distributed`. The fresh baseline is 3 Artists, 9 Tracks, 3 DSPs, and 3 TrackDistributions; a repeat run inserts zero existing records. It checks stable IDs and natural keys (Artist email, ISRC, DSP name, and Track/DSP pair), sets audit fields, and does not create or migrate the database. Startup logs insertion counts separately for each entity type. If the schema is unavailable, startup logs that seeding was skipped; apply the migrations separately and restart the API.

To remove known manual-test rows from an existing SQL Server database, first back up the database and inspect `scripts/cleanup-test-data.sql`, then run it against the intended database with `sqlcmd -S <server> -d <database> -E -i scripts/cleanup-test-data.sql` (use `-U` / `-P` or a secure prompt if SQL authentication is required). It deletes only records named `Atomic Test` or `Smoke Artist 6022` and tracks with the placeholder release date `0001-01-01`, along with dependent distributions. Restart the API afterward; `DatabaseSeeder` restores any missing canonical sample data. The script has not been run against a deployed database.

## Tests

On a fresh clone, restore and run the standard `.sln` (also available alongside `.slnx` for IDE compatibility):

```sh
dotnet restore FullstackSoftwareEngineerTask-Backend.sln
dotnet build FullstackSoftwareEngineerTask-Backend.sln --no-restore
dotnet test FullstackSoftwareEngineerTask-Backend.sln --no-restore
```

API integration tests run in the `Testing` environment against an isolated SQLite in-memory database held open for the `WebApplicationFactory` lifetime. The fixture creates the schema and seeds it through `DatabaseSeeder`, so the tests do not require LocalDB. It also uses ephemeral data protection keys; error logging is guarded so logging-provider failures cannot mask API errors.

Coverage includes login validation and JWT claims, open/protected endpoint access, structured localized 401 responses, Artist and Track validation/creation, duplicate checks, Track filters and full details, DSP listing, bilingual messages, and idempotent seeding.

## Frontend Integration

Configure the frontend API base URL as `http://localhost:5043/api` or `https://localhost:7043/api` for local runs. There is no live backend URL configured in this repository; use the deployment URL supplied by the deployment owner. Set `App:CorsOrigins` as a comma-separated allowlist of exact frontend origins (for example `http://localhost:4200,https://localhost:4200`) in deployment configuration. The API accepts JSON and selects English or Arabic response text from `Accept-Language`; send a Bearer token for protected writes and `/api/Auth/Me`.
