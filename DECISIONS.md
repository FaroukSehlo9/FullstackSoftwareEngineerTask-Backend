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

### Domain, Persistence, API & Frontend (Updated as built)
* *To be updated across subsequent feature commits.*

---

## 2. What security issues did you find (or introduce) in the AI-generated code? How did you handle them?

* **Secrets & Hardcoded Credential Hygiene during Baseline Cleanup:**
  * During cleanup, placeholder/default credentials and JWT signing key configurations in `appsettings.json` needed strict separation from checked-in source control. I ensured sensitive keys/connection strings rely on `.NET User Secrets` / environment variables rather than committing real secrets, and retained `JwtSettingsValidator` (enforcing a minimum 32-byte signing key, issuer, audience, and zero clock skew) alongside security headers middleware.
* *Additional findings from domain/endpoint implementation will be documented here as features are added.*

---

## 3. One thing the AI got wrong that you had to fix. What was it and why was it wrong?

* **Over-deletion of Core Base Framework Files during Automated Cleanup:**
  * **What happened:** On the first automated cleanup pass, the AI agent treated shared infrastructure abstractions (`BaseActionFilter`, `GeneralResponseFilter`, `BaseApiController`, `GeneralResponse`, `GeneralMessages`, `IGeneric`/`Generic` service, and DI extension files) as legacy feature code and deleted or truncated them.
  * **Why it was wrong:** Removing those files broke the standardized API response envelope, localization/shared messages, and DI registration conventions that the rest of the architecture depends on.
  * **How I fixed it:** I rolled back to a clean copy, explicitly mapped out the exact base folders/files to preserve across `API`, `Application`, `Domain`, and `Infrastructure`, and constrained the cleanup strictly to unused feature modules while keeping the base framework intact.
