# Architectural & AI Collaboration Decisions (`DECISIONS.md`)

> This record describes the current implementation and the cleanup decisions made during development. No database migration was applied as part of this work.

## 1. What AI generated for you, and what did you write or modify yourself?

### Foundation and environment

- The project began from a .NET 10 Clean Architecture boilerplate with Domain, Application, Infrastructure, API, and Tests projects. The original boilerplate source URL was not retained in the repository or supplied with this task, so no source link is asserted here. The task repository is `https://github.com/FaroukSehlo9/FullstackSoftwareEngineerTask-Backend`.
- AI-assisted changes renamed and narrowed the boilerplate for the music-catalog API, implemented the Artist, Track, DSP, distribution, enum, localization, and test features, and performed the reliability cleanup documented below.
- Login is a stateless configured-user JWT flow. `POST /api/Auth/Login` validates `Auth:Username` and `Auth:Password`; `GET /api/Auth/Me` requires `[Authorize]`. There are no checked-in demo credentials. Local credentials, the connection string, and JWT signing key belong in .NET User Secrets; deployments should inject separate rotated values from a secret manager.
- Controllers inherit `[Authorize]` from `BaseApiController`; anonymous reads and login opt out with `[AllowAnonymous]`. This explicit controller convention keeps write actions protected without relying on a global fallback policy.

### Domain, persistence, API, and conventions

- Artist and Track use `*Input` / `*Dto` types with DataAnnotations, application services, feature repositories through `IUnitOfWork`, and a common `GeneralResponse<T>` envelope for feature responses.
- `Auditable` and `IAuditable` contain `Id`, nullable `CreatedBy`, and `CreatedAtUtc`. Add services and the seeder set creation audit fields; no modification timestamp is stored.
- `Artist.Email`, `Track.Isrc`, and `Dsp.Name` have unique indexes. Services trim and normalize Artist email and Track ISRC before duplicate checks and persistence. Track ISRC validation accepts exactly 12 alphanumeric characters in `CCXXXYYNNNNN` form (two letters, three registrant characters, two digits for year, and five digits for designation); hyphens are rejected. Input annotations and the OpenAPI description state the format.
- Track requires an Artist foreign key and `DateOnly` release date. Required/non-empty Artist IDs and valid release dates are rejected during request validation before foreign-key lookup. Track status values are `Draft`, `Submitted`, and `Distributed`, defined in `Domain/Helpers/CommonEnums/TrackStatus.cs`. `DistributionStatus` (`Pending`, `Live`, `Rejected`) is in the same `CommonEnums` helper folder.
- `PATCH /api/tracks/{id}/status` requires a status, permits only Draft → Submitted → Distributed forward transitions (including no reverse transition), and returns a localized 400 `GeneralResponse` for an invalid transition. Distribution submission moves a Draft track to Submitted in the same UnitOfWork transaction as new distribution rows.
- A distribution batch with repeated DSP IDs receives a clear localized validation error instead of an empty-selection error. A track cannot be distributed to the same DSP twice due to both service validation and the unique `(TrackId, DspId)` constraint.
- `TrackDistribution` records UTC `SubmittedAt`, a distribution status, and creation audit fields. Its Track foreign key cascades on Track deletion; its DSP foreign key restricts deletion of a referenced DSP.
- `GET /api/tracks` supports `artistId`, `genre`, `status`, `page`, and `pageSize`; `GET /api/tracks/{id}` and `/details` return the related Artist name and distribution details. Full details return Track metadata with an `artists` list and a `dsps` list. `GET /api/dsps` lists DSP identifiers and names. `EnumsController` exposes open list, case-insensitive lookup, and explicit TrackStatus/DistributionStatus endpoints grouped under the `Enums` Swagger tag.
- List endpoints use bounded pagination (defaults 1/20, maximum page size 100) with page resource counts and pagination metadata. `GeneralResponse<T>` infers a count of one for a non-null singular resource and zero for errors; error responses have a null resource, including value-typed responses.
- Successful creates return HTTP 201 and a `Location` header where a corresponding read endpoint is available. Unknown routes and missing resources return 404 envelopes. Model validation errors return localized 400 envelopes rather than framework `ProblemDetails`. Track distribution timestamps serialize as UTC ISO-8601 values with a trailing `Z`.
- English and Arabic text is in `GeneralMessages.en.resx` and `GeneralMessages.ar.resx`, read with `IStringLocalizer<GeneralMessages>`. `UseRequestLocalization` honors `Accept-Language` (including regional tags) and defaults to English. JWT Bearer challenges return a localized `GeneralResponse<T>` 401 body (`success: false`, `status: 401`, null resource, and zero resource count) and retain `WWW-Authenticate: Bearer`.
- `DatabaseSeeder` is idempotent across stable IDs and natural keys, assigns creation audit fields, and logs insert counts independently by entity. Fresh seed baseline: three Artists, nine Tracks, three DSPs (Spotify, Apple Music, YouTube), and three distributions covering every seeded Distributed track. Re-running the seeder inserts no duplicates. Seeding does not create a schema or apply migrations.
- EF migrations are checked in and remain unapplied by this cleanup: `20261212013649_AddArtistEntity`, `20261212032557_AddTrackEntity`, and `AddDspAndTrackDistribution`.

### Security, local development, and delivery

- No runtime login password, JWT key, database password, or `Encryption:PassPhrase` is committed in application configuration. `Auth:Username`, `Auth:Password`, `JwtSettings:Key`, issuer/audience, and database connection are supplied locally through User Secrets or in deployments through environment/secret providers. `README.md` documents one explicitly demo-only account for the hosted review API; it is not a configuration default and must not be reused in production.
- CORS reads exact origins from `App:CorsOrigins`; configure the deployed frontend origins there. `UseCors` runs after routing and before authentication so browser preflight requests are handled.
- SQL Server is the development/runtime provider. `docker-compose.yml` offers a SQL Server Developer container and persistent volume as a local option; the password is supplied through `MSSQL_SA_PASSWORD`. Integration tests use isolated SQLite in-memory and need no SQL Server.
- Swagger registration and middleware are enabled only in Development or Testing. `.github/workflows/dotnet.yml` restores, builds, and tests the standard `FullstackSoftwareEngineerTask-Backend.sln`; that compatibility solution is kept alongside `.slnx`.
- README documents the local launch-profile URLs and the supplied hosted review API URL; the application itself keeps deployment hosts environment-configurable. Git branches named `artist` and `track` were present in the inspected repository and were left intact; a repository owner should verify whether local and remote branches are still needed before deleting them. No branch history was rewritten and no commit was created.

### Tests and persistence safety

- `AuthApiFactory` runs in `Testing` with an open SQLite in-memory connection for the factory lifetime, creates the EF schema, and seeds through `DatabaseSeeder`. API integration tests do not connect to LocalDB.
- The test host uses isolated test credentials, ephemeral data-protection keys, and logging that does not let a Windows Event Log permission failure mask an API response. Tests cover authentication, model validation, status transitions, CORS, error envelopes, localization, filters, details, duplicate distribution handling, and idempotent seed counts.
- Migrations must be applied manually by an operator choosing a configured database. This cleanup did not run `dotnet ef database update`.

## 2. What security issues did you find (or introduce) in the AI-generated code? How did you handle them?

- **Tracked credentials:** earlier appsettings and documentation carried a demo login pair and development auth configuration. Those values were removed. Auth now requires configured `Auth:Username` / `Auth:Password`, while the JWT key, issuer, audience, and connection string are configured outside tracked files. Deployments must use secret management and rotate any credentials already distributed.
- **JWT configuration:** `JwtSettingsValidator` requires a sufficiently long key, issuer, and audience. Token validation checks signature, issuer, audience, and lifetime with zero clock skew. Password comparison uses fixed-time digest comparison.
- **Authorization defaults:** `BaseApiController` requires authentication; only intended reads and login are explicitly anonymous. `/api/Auth/Me` is protected. Bearer challenges use the structured localized 401 response.
- **CORS:** origins are configured as an allowlist rather than wildcarded with credentials. Frontend deployments should specify only their actual origins.
- **Database and test isolation:** the API does not silently fall back to an in-memory production database. Tests use an isolated SQLite connection and dedicated credentials; Docker SQL Server passwords are environment supplied.
- **Error handling:** validation, missing routes/resources, and authorization failures use controlled response envelopes. Error logging is guarded so a logging-provider error cannot replace the intended response.

## 3. One thing the AI got wrong that you had to fix

### Bug: API result filter registration did not compile

**Before:** `FullstackSoftwareEngineerTask.API/Extensions/ApplicationExtensions.cs` registered `GeneralResponseFilter` without importing its `FullstackSoftwareEngineerTask.API.ActionFilter` namespace, producing CS0246.

**After:** Added the correct namespace import and kept the existing DI registration, preserving the filter's HTTP status behavior for `GeneralResponse<T>` results.

### Security findings

- **CORS configuration:** the API lacked an effective configured origin policy. `Program.cs` now reads the allowlist from `App:CorsOrigins` and runs `UseCors` after routing and before authentication, allowing expected frontend preflight requests.
- **Repository password:** a hardcoded development password was removed from tracked application settings. Runtime credentials now come from User Secrets or deployment secret providers. The hosted reviewer account shown in `README.md` is explicitly demo-only and is not embedded in application configuration.
