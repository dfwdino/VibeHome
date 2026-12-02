# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

VibeHome is a household web app (kids' chores, recipes, weight journal, workouts, gas tracking) on .NET 11: a Blazor Server UI that talks over HTTP to an OData Web API, backed by SQL Server Express (`localhost\SQLEXPRESS`, database `HomeAppsV3`) and hosted on IIS.

## Commands

Run from the repository root.

```bash
dotnet build VibeHome.API
dotnet build VibeHome.UI

# Local development: run both, in separate terminals
dotnet run --project VibeHome.API                      # http://localhost:5000, Swagger at /swagger
dotnet run --project VibeHome.UI -c Local              # http://localhost:5292
```

- **The UI's API address depends on the build configuration.** Only `Local` (which defines `LOCAL`) uses `VibeHomeApi:UseLocal`. `Debug` and `Release` use `VibeHomeApi:BaseUrl`, which points at the IIS-deployed API, so a plain Debug run of the UI does not use the API you just built.
- Build the two projects, not the solution. `dotnet build VibeHome.sln` fails in Debug with a static web assets "scoped css bundles" error (cause unknown), and `VibeHome.DBSchema.sqlproj` needs Visual Studio's SSDT tools in any configuration.
- A running UI or API (Visual Studio, `dotnet run`) locks the output files and makes builds fail with MSB3021/MSB3027.
- The UI's output goes to `bin\<Configuration>\net9.0\net11.0\` because of a custom `OutputPath`; the `net9.0` segment is historical.
- No linter is configured, and `VibeHome.sln` has no test project. `Workout/` is an older standalone solution that is not part of the app; its test project does not currently restore (NU1008, from the root `Directory.Packages.props`).
- Package versions are managed centrally in `Directory.Packages.props`: add the version there and a version-less `PackageReference` in the project.

## Architecture

Projects: `Domain` (entities) ← `Application` (service interfaces, pure logic such as `GasStats`) ← `Infrastructure` (EF Core `VibeHomeDbContext`, `Repository<T>`, services, HTTP services) ← `API` and `UI`.

**Each `I<Thing>Service` has two implementations.** This is the central pattern:

- `Infrastructure/Services` is used by the API and goes to the database through `IRepository<T>`.
- `Infrastructure/HttpServices` is used by the UI and calls `odata/<EntitySet>` with the `X-API-Key` header.

Razor pages inject the interface and never touch the database.

Adding an entity means touching all of: the Domain entity, the Application interface, both implementations, an `ODataController`, `modelBuilder.EntitySet` and service registration in `API/Program.cs`, `AddHttpClient` in `UI/Program.cs`, the `DbSet` and `ToTable(name, schema)` mapping in `VibeHomeDbContext`, and the SQL. The EntitySet name, controller name and HTTP service endpoint must match.

### API behaviour that causes bugs

- **Dates need a time zone.** OData rejects `2026-01-01T10:00:00` with a 400 ("The ... field is required"). Always send with `PostAsJsonAsync`/`PutAsJsonAsync(..., ApiJson.Options)`.
- **Durations are ISO 8601** (`PT20M`). Put `[JsonConverter(typeof(IsoDurationConverter))]` on any `TimeSpan` property.
- **Tables with triggers** must be declared with `t.HasTrigger(...)` in the mapping, or EF updates fail.
- Authentication is a single API key checked by `ApiKeyAuthenticationMiddleware` against hashed rows in `Kids.ApiKeys`. The API does not know which user is calling, so role checks exist only in the UI.

### Deletes

Deletes are soft. `Repository<T>.DeleteAsync` sets `IsDeleted`, and silently does nothing for an entity without that property. `GetAllAsync` returns deleted rows too, so pages filter on `!IsDeleted` themselves (and keep deleted lookup rows where old records need their names).

### Database

The schema is maintained by hand in `VibeHome.DBSchema` (one SQL schema per feature area; new `.sql` files must be listed in the `.sqlproj`). The EF migrations folder holds only a stale initial migration, so do not use migrations to change the database. For changes to an existing database, add a re-runnable script like `Database Data/GasTracker_Setup.sql`.

The `Auto` schema is an older, unused set of gas tables. The gas tracker uses `GasTracker`.

### Sign-in and roles

- Users live in `Kids.Users`. `Role` is a comma-separated list (`parent,recipes,GasAccess`).
- Sign-in is cookie based. `/login` and `/logout` are Razor Pages (`Pages/Account`), because the cookie needs a real HTTP request; links to them use `target="_top"` so Blazor does not intercept them.
- Role claims are lower-cased at login, so `[Authorize(Roles = ...)]` values must be lower case (`gasaccess`).
- In components, use `<AuthorizeView>` or the cascading authentication state. Never keep per-user data in `static` fields: one Blazor Server process serves everyone.
- Passwords are currently stored and compared as plain text.

### UI conventions

- Lists render twice: a table (`d-none d-md-block`) and cards for phones (`d-block d-md-none`).
- The menu is all in `Shared/NavMenu.razor`. Under `/gas` it swaps to the gas tracker menu, which has a link back to the main menu.
- Gas tracker location and phone-local time come from `wwwroot/js/gas-tracker.js`. Browser geolocation only works over HTTPS or on localhost.
