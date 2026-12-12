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

- .NET 10 SDK (`global.json` pins `10.0.100` and permits later minor versions).
- SQL Server LocalDB or a SQL Server instance for local API use.
- `dotnet-ef` 10.0.12 to generate migrations, if needed:

  ```sh
  dotnet tool install --global dotnet-ef --version 10.0.12
  ```

Set `ConnectionStrings:DefaultConnection` and a `JwtSettings:Key` of at least 32 UTF-8 bytes in local .NET User Secrets. The project User Secrets ID is `FullstackSoftwareEngineerTask-Backend-LocalDevelopment`.

```sh
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<sql-server-connection-string>" --project FullstackSoftwareEngineerTask.API
dotnet user-secrets set "JwtSettings:Key" "<random-secret-at-least-32-bytes>" --project FullstackSoftwareEngineerTask.API
```

The configured development login is `farouk` / `admin`. It can be overridden locally through `JwtSettings:DevelopmentUser` and `JwtSettings:DevelopmentPassword` User Secrets.

Start the API and open Swagger at `https://localhost:7043/swagger` when using the HTTPS launch profile:

```sh
dotnet run --project FullstackSoftwareEngineerTask.API
```

## Authentication and Authorization

`POST /api/Auth/Login` accepts `username` and `password` and returns a JWT for valid configured credentials. Include it as `Authorization: Bearer <token>` on protected write endpoints. Authorization is required by default; login and the listed read endpoints explicitly allow anonymous access.

An unauthenticated or invalid-token request to a protected endpoint returns HTTP 401 with a JSON `GeneralResponse<T>` body: `success: false`, a localized `message`, `status: 401`, `resource: null`, and `resourceCount: 0`. The response retains `WWW-Authenticate: Bearer`.

`GET /api/Auth/Me` is open and returns the current user's name (or `null`) as a plain response object. Login, Artist, Track, and authorization error responses use the shared `GeneralResponse<T>` envelope.

## Localization

`UseRequestLocalization` reads the request culture from `Accept-Language`. English (`en`) and Arabic (`ar`) are supported, including regional tags such as `en-US` and `ar-EG`; English is the default. Shared message text is stored in `GeneralMessages.en.resx` and `GeneralMessages.ar.resx`, and is read through `IStringLocalizer<GeneralMessages>`. This includes login/auth messages, Artist messages, Track messages, and JWT 401 challenges.

## API Endpoints

| Method | Endpoint | Access | Purpose |
|---|---|---|---|
| `POST` | `/api/Auth/Login` | Anonymous | Validate configured credentials and issue a JWT. |
| `GET` | `/api/Auth/Me` | Anonymous | Return the current claim name or `null`. |
| `GET` | `/api/artists` | Anonymous | List artists. |
| `POST` | `/api/artists` | Bearer JWT | Validate and create an artist. |
| `GET` | `/api/tracks?artistId=&genre=&status=` | Anonymous | List tracks with optional Artist, genre, and status filters; each track includes `artistId` and `artistName`. |
| `POST` | `/api/tracks` | Bearer JWT | Validate and create a track. |
| `GET` | `/api/tracks/{id}` | Anonymous | Return track details, including `artistId`, `artistName`, and DSP distribution statuses. |
| `GET` | `/api/tracks/{id}/details` | Anonymous | Return core track fields, an `artists` list with ArtistDto details, and a `dsps` list with DSP and distribution details. |
| `POST` | `/api/tracks/{id}/distribute` | Bearer JWT | Submit a track to one or more DSPs. A Draft track becomes Submitted; duplicate track/DSP submissions are rejected. |
| `PATCH` | `/api/tracks/{id}/status` | Bearer JWT | Update the track status (`Draft`, `Submitted`, or `Distributed`). |
| `GET` | `/api/dsps` | Anonymous | List DSP IDs and names in `GeneralResponse<List<DspDto>>`, with `resourceCount`. |
| `GET` | `/api/Enums` | Anonymous | List CommonEnums enum names and values. |
| `GET` | `/api/Enums/{enumName}` | Anonymous | Look up an enum name case-insensitively. |
| `GET` | `/api/Enums/TrackStatus` | Anonymous | Return TrackStatus values; shown as an explicit operation under the `Enums` Swagger tag. |
| `GET` | `/api/Enums/DistributionStatus` | Anonymous | Return DistributionStatus values; shown as an explicit operation under the `Enums` Swagger tag. |

Successful and feature-level error responses use `GeneralResponse<T>`. Artist email and Track ISRC values are trimmed and checked for uniqueness; Track ISRC is normalized to uppercase. Track status values are `Draft`, `Submitted`, and `Distributed`.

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

At API startup, `DatabaseSeeder` idempotently adds three sample artists, nine linked sample tracks, and three DSPs (Spotify, Apple Music, and YouTube) when missing. The tracks span Pop, Jazz, Arabic Pop, Electronic, Hip-Hop, Indie, and Classical Fusion, and cover `Draft`, `Submitted`, and `Distributed`. It checks normalized Artist emails, ISRCs, and DSP names before insertion, and does not create or migrate the database. If the schema is unavailable, startup logs that seeding was skipped; apply the migrations separately and restart the API.

## Tests

Run the suite from the solution root:

```sh
dotnet test FullstackSoftwareEngineerTask-Backend.slnx --no-restore
```

API integration tests run in the `Testing` environment against an isolated SQLite in-memory database held open for the `WebApplicationFactory` lifetime. The fixture creates the schema and seeds it through `DatabaseSeeder`, so the tests do not require LocalDB. It also uses ephemeral data protection keys; error logging is guarded so logging-provider failures cannot mask API errors.

Coverage includes login validation and JWT claims, open/protected endpoint access, structured localized 401 responses, Artist and Track validation/creation, duplicate checks, Track filters and full details, DSP listing, bilingual messages, and idempotent seeding.
