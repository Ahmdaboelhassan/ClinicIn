# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Layout

ClinicIn is a clinic management system in an early state: `Backend/` is a layered ASP.NET Core 10 Web API with EF Core and SQL Server, and `Frontend/` is a React 19 + TypeScript + Vite app. The backend follows the structure of the ERPIN project: `ClinicIn.Domain` (entities, enums, repository interfaces) ← `ClinicIn.Services` (business services, DTOs) ← `ClinicIn.Infrastructure` (DbContext, repositories, Identity/JWT) ← `ClinicIn` (API host).

## Commands

### Backend (run from `Backend/`)

```bash
dotnet build ClinicIn.slnx
dotnet tool restore
dotnet user-secrets set JWT:Key "<at least 32 characters>" --project ClinicIn          # once per machine
dotnet user-secrets set SeedData:SuperAdmin:Password "<password>" --project ClinicIn   # once, before the first run
dotnet ef database update --project ClinicIn.Infrastructure --startup-project ClinicIn
dotnet run --project ClinicIn                                                          # https://localhost:44358
dotnet ef migrations add <Name> --project ClinicIn.Infrastructure --startup-project ClinicIn
```

The connection string is chosen in `ConnectionStringsKeys.CurrentConnection`: by default `ConnectionStrings:Production` (AES encrypted, made with `dotnet run --project ClinicIn -- encrypt "<connection string>"`) if it is set, otherwise `ConnectionStrings:Default`.

There are no backend tests. `ClinicIn/ClinicIn.http` has sample requests. Sign in with clinic code `Admin` and user `superadmin`.

### Frontend (run from `Frontend/`)

```bash
npm run dev
npm run build     # type-check (tsc -b) and bundle
npm run lint      # oxlint
```

There is no frontend test runner. The dev server proxies `/api` to the backend.

## Backend rules

- Services use `IUnitOfWork` / `IRepository<T>` (and `UserManager<AppUser>` for users), never the DbContext. A new entity needs: the entity, `I<X>Repository` + `<X>Repository`, a property on `IUnitOfWork`, a query filter in `AppDbContext.GlobalFilters.cs`, and a migration.
- Services return `ResultResponse<T>` (built with `ResultFactory`); controllers derive from `ApiController` and call `Respond`. Messages come from `ClinicIn/Resources/{ar,en,fr}.json`, so add new keys to all three. A response carries `StatusCode` (also the HTTP status), and one `Message` (`EMessageType` type, body, title); the frontend shows them with SweetAlert2 (`Frontend/src/shared/notifications.ts`, called by `request`), so pages do not render API errors themselves.
- Services are registered in `ClinicIn.Services/DependencyInjection.cs`.

### Multi-tenancy

`Company` is the tenant (a clinic). Entities implementing `ICompanyScoped` are filtered by the `CompanyId` claim, and `AppDbContext` fills in `CompanyId`, audit fields and soft delete on save. **An entity without a filter is visible to every clinic.** Use `IgnoreQueryFilters()` only where there is no current company (login, token check, seed) or for super admin work across companies, and then filter explicitly.

### Roles and page permissions

- `ERole` on `AppUser`: SuperAdmin, Admin, Doctor, Receptionist. Lower is stronger. Users are the staff, doctors included; patients are a separate table and do not sign in.
- Pages: `SystemPages` (all, from `ESystemPages`) → `CompanyPages` (what a clinic has) → `UsersPages` (what a doctor or receptionist has). Admins get every company page; the super admin gets everything. `PageAccessService` is the only place that decides this.
- Protect endpoints with `[HasPermission(ESystemPages.X)]` or `[HasPermission(ERole.X)]`. A new page needs a value in `ESystemPages` and in `Frontend/src/shared/pages.ts`, then has to be given to each clinic.
- `TokenValidation` checks every token against the database, so deactivation, deletion, role and password changes apply on the next request. There are no refresh tokens.

## Frontend

Login, the clinic switcher and the Users page are connected to the API; the patient, doctor and portal pages are placeholders, and there are no branch or company screens. The React Compiler is enabled in `vite.config.ts`.
