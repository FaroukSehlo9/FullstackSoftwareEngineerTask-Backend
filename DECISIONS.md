# Architectural & AI Collaboration Decisions (`DECISIONS.md`)

> **Note:** This document is maintained incrementally across commits to transparently track how AI tools and manual engineering were combined throughout the build.

---

## 1. What did AI generate for you, and what did you write or modify yourself?

### Foundation & Environment Setup (Initial Baseline)
* **What I provided / authored myself:**
  * Started from my own pre-built .NET 10 Clean Architecture boilerplate (`Domain`, `Application`, `Infrastructure`, `API`, `Tests`), which already included my base abstractions (`IAuditable`, `Auditable`, generic `IRepository`/`IUnitOfWork`, `BaseApiController`, `GeneralResponse`, `BaseActionFilter`, `GeneralResponseFilter`, global exception handling middleware, security headers middleware, and JWT authentication setup).
  * Audited the codebase manually to decide which core infrastructure and pipeline files to retain vs. strip out so the solution stays lean and purpose-built for Takwene's MENA Track & DSP Distribution domain.
* **What AI generated / assisted with:**
  * Automated the solution-wide rename to `FullstackSoftwareEngineerTask-Backend` across project files, folders, namespaces, and configuration defaults.
  * Removed legacy feature entities, controllers, services, DTOs, mappings, and old migrations, then updated DI extensions (`ApplicationExtensions`, `GeneralExtensions`, `InfrastructureExtensions`) and `Program.cs` so the clean baseline compiles with zero warnings/errors.
  * Simplified authentication to a stateless configured-user JWT flow (`POST /api/Auth/Login` and open `GET /api/Auth/Me`), removed unused refresh-token cookie configuration/services/options, and kept authentication independent of persistence so the task model does not require an unrelated `Users` table. The API uses a fallback authorization policy, with explicitly anonymous login and read endpoints.
  * Added xUnit tests in `FullstackSoftwareEngineerTask.Tests` for the stateless JWT login endpoint (`200`/`400`/`401` cases), `JwtSettingsValidator` startup validation, and `[Authorize]` bearer verification on `/api/Auth/Me`, so the authentication baseline is verified before building the domain features.

### Domain, Persistence, API & Frontend (Updated as built)
* **Artist and Track feature conventions:**
  * Implemented Artist and Track through Domain, Application, Infrastructure, API, and Tests. Each feature uses `*Input` / `*Dto` types, DataAnnotations for input validation, feature repository contracts through `IUnitOfWork`, application services, and controllers returning `GeneralResponse<T>`.
  * Reads are explicitly anonymous; create endpoints are protected by the API's fallback authorization policy. The configured development login remains `farouk` / `admin`; credentials and JWT signing keys can be overridden through local configuration.
  * `Track` contains its title, required `ArtistId`, unique `Isrc`, `DateOnly` release date, genre, status, and inherited creation audit fields. Track rows reference an Artist through a required foreign key.
  * `TrackStatus` (`Draft`, `Submitted`, `Distributed`) lives in `Domain/Helpers/CommonEnums/TrackStatus.cs` under `FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums`, rather than in `Entities`. The unused Application `CommonEnums.cs` placeholder enum (`CommonEnum.Unknown`) and nested `RoleType` were removed.
  * `DatabaseSeeder` adds three artists and nine linked sample tracks idempotently, checking normalized Artist email and ISRC before insertion. The samples span Pop, Jazz, Arabic Pop, Electronic, Hip-Hop, Indie, and Classical Fusion and include all three status values. Seeding does not create or migrate the database.
  * `GET /api/tracks` is anonymous and accepts optional `artistId`, `genre`, and `status` filters. `POST /api/tracks` is protected and validates the Artist foreign key and unique ISRC before saving.
  * Track details are available anonymously through `GET /api/tracks/{id}` and include DSP distribution states. Protected `POST /api/tracks/{id}/distribute` submits a track to one or more DSPs; protected `PATCH /api/tracks/{id}/status` changes its `TrackStatus`.
  * Track list and single-track DTOs include the related Artist's name alongside `ArtistId`. The anonymous `GET /api/dsps` endpoint returns DSP IDs and names in a localized `GeneralResponse<List<DspDto>>` with a resource count, so clients can retrieve available DSPs through the API.
  * Anonymous `GET /api/tracks/{id}/details` provides a `GeneralResponse<TrackFullDetailsDto>` containing core Track metadata, the related `ArtistDto` in an `artists` list, and DSP distribution metadata (`TrackDspInfoDto`) in a `dsps` list.
  * `Dsp` records have unique names. `TrackDistribution` links a Track and a DSP, stores UTC `SubmittedAt`, `DistributionStatus` (`Pending`, `Live`, `Rejected`), and creation audit fields. A composite unique constraint on `(TrackId, DspId)` prevents duplicate submissions; deleting a Track cascades to its distributions, while deleting a DSP is restricted when referenced.
  * A Draft track transitions to Submitted when a distribution request is accepted, in the same UnitOfWork transaction as its distribution records.
  * `DatabaseSeeder` also inserts Spotify, Apple Music, and YouTube DSPs idempotently, alongside three artists and nine tracks.
  * `EnumsController` provides anonymous `GET /api/Enums`, case-insensitive `GET /api/Enums/{enumName}`, and explicit `GET /api/Enums/TrackStatus` and `GET /api/Enums/DistributionStatus` operations. The controller tags all enum operations as `Enums` in Swagger, and the explicit actions share the same `GeneralResponse<EnumDto>` mapping logic.
  * EF migrations are committed as schema artifacts and are applied manually. Feature migrations include `20261212013649_AddArtistEntity`, `20261212032557_AddTrackEntity`, and `AddDspAndTrackDistribution`; implementation and tests do not run `dotnet ef database update`.

* **Simplified auditable base entity:**
  * `Auditable` and `IAuditable` contain only `Id`, nullable `CreatedBy`, and `CreatedAtUtc`; update/modification timestamps were removed.
  * `CreatedAtUtc` defaults to UTC at entity creation. Application `Add` services set it explicitly and assign `CreatedBy` from the authenticated user when available. Seeded records keep a null creator and receive a UTC timestamp if unset.
  * The EF model, snapshot, and migrations match these creation audit fields.

* **Clean contracts and extensible types:**
  * Removed unnecessary `sealed` modifiers from classes and records so types remain straightforward to extend where needed.
  * Artist service contracts use `GetAll()` and `Add(input, userId)` without cancellation tokens. Feature-specific Track repository and service methods also avoid unnecessary cancellation-token parameters; generic EF repository operations retain optional tokens where used.
  * Services use repository methods for data access rather than embedding persistence details in controllers. DTO validation is expressed with standard DataAnnotations.

* **Direct Artist email uniqueness:**
  * Artist email is trimmed by the service, checked for duplicates through `IArtistRepository`, and protected by a unique index on `Artist.Email`.
  * No separate `NormalizedEmail` column is maintained. The same pattern is used for normalized Track ISRC with a unique `Isrc` index.

* **Bilingual resource localization and response envelopes:**
  * Shared English and Arabic text lives in `GeneralMessages.en.resx` and `GeneralMessages.ar.resx`, accessed through `IStringLocalizer<GeneralMessages>` rather than a custom translation switch.
  * `UseRequestLocalization` selects from `Accept-Language`, supports English and Arabic regional cultures, and defaults to English.
  * JWT Bearer challenges return a localized `GeneralResponse<T>` JSON body with `success: false`, HTTP/status 401, null resource, and zero resource count, while retaining `WWW-Authenticate: Bearer`. Login and feature-level responses use the same envelope. `GET /api/Auth/Me` remains a plain claims response by design.

* **Isolated integration testing:**
  * `AuthApiFactory` runs the API in `Testing` against one open SQLite in-memory connection. It creates the EF schema and invokes `DatabaseSeeder`; API tests therefore do not depend on LocalDB or a pre-applied migration.
  * The test host uses ephemeral data-protection keys. The error handler guards logging calls so Windows Event Log permission failures cannot replace the intended error response.
  * Tests cover authentication, authorization, localization, feature writes/reads and filters, uniqueness and validation failures, and idempotent seeding.

---

## 2. What security issues did you find (or introduce) in the AI-generated code? How did you handle them?

* **Secrets hygiene and authentication attack-surface reduction:**
  * Kept `ConnectionStrings:DefaultConnection` and `JwtSettings:Key` out of Git by using .NET User Secrets. A ready-to-use `secrets.json` is provided securely in the Google Drive submission document rather than being committed to the public GitHub repository.
  * Removed unused cookie/refresh-token plumbing to reduce the stateless Bearer API's attack surface and avoid unnecessary CSRF and cookie-handling complexity.
  * Used `CryptographicOperations.FixedTimeEquals` over SHA-256 password digests when verifying the configured development credential.
  * Retained `JwtSettingsValidator` for the minimum 32-byte signing key, required issuer/audience, enabled lifetime/signature validation, and kept JWT clock skew at zero alongside security headers middleware.
* *Additional findings from domain/endpoint implementation will be documented here as features are added.*

---

## 3. One thing the AI got wrong that you had to fix. What was it and why was it wrong?

* **Over-deletion of Core Base Framework Files during Automated Cleanup:**
  * **What happened:** On the first automated cleanup pass, the AI agent treated shared infrastructure abstractions (`BaseActionFilter`, `GeneralResponseFilter`, `BaseApiController`, `GeneralResponse`, `GeneralMessages`, `IGeneric`/`Generic` service, and DI extension files) as legacy feature code and deleted or truncated them.
  * **Why it was wrong:** Removing those files broke the standardized API response envelope, localization/shared messages, and DI registration conventions that the rest of the architecture depends on.
  * **How I fixed it:** I rolled back to a clean copy, explicitly mapped out the exact base folders/files to preserve across `API`, `Application`, `Domain`, and `Infrastructure`, and constrained the cleanup strictly to unused feature modules while keeping the base framework intact.
