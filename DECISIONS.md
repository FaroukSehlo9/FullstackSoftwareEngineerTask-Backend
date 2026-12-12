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
* *To be updated across subsequent feature commits.*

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
