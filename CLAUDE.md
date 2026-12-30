# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Layout

ClinicIn is a clinic management system in an early state: `Backend/` is an ABP Framework layered (DDD) solution on .NET 10 with SQL Server, and `Frontend/` is a React 19 + TypeScript + Vite app.

## Commands

### Backend (run from `Backend/`)

```bash
dotnet build ClinicIn.slnx
abp install-libs                                      # after cloning, or when client-side packages change
dotnet run --project src/ClinicIn.DbMigrator          # apply migrations and seed data
dotnet run --project src/ClinicIn.HttpApi.Host        # https://localhost:44358, Swagger at /swagger
dotnet test ClinicIn.slnx
dotnet test test/ClinicIn.EntityFrameworkCore.Tests --filter "FullyQualifiedName~SampleRepositoryTests"   # one class or method
```

New migration (run from `Backend/src/ClinicIn.EntityFrameworkCore`):

```bash
dotnet ef migrations add <Name>
```

The design-time factory reads the connection string from `../ClinicIn.DbMigrator/appsettings.json`, not from the host's settings. Apply migrations with the DbMigrator rather than `dotnet ef database update`, so that data is seeded too.

### Frontend (run from `Frontend/`)

```bash
npm run dev
npm run build     # type-check (tsc -b) and bundle
npm run lint      # oxlint
```

There is no frontend test runner.

## Backend architecture

Dependencies run `Domain.Shared` → `Domain` → `Application` → `HttpApi.Host`, with `Application.Contracts` (DTOs, service interfaces, permissions) between `Domain.Shared` and `Application`, and `EntityFrameworkCore` depending on `Domain`. Each project has an `AbpModule` class whose `[DependsOn]` list wires it in.

- **API endpoints are generated**: `ClinicInHttpApiHostModule` registers conventional controllers for the `Application` assembly, so an application service becomes a REST endpoint without a controller. HTTP verbs come from method name prefixes.
- **Mapping** uses Mapperly (`ClinicInApplicationMappers.cs`), not AutoMapper.
- **One DbContext**: `ClinicInDbContext` replaces the Identity and Tenant Management DbContexts, so their tables can be joined with the clinic tables.
- **Extending ABP's user**: `IdentityUser` has a `BranchId` foreign key to `Branch`. It is declared twice: as an extra property in `ClinicInModuleExtensionConfigurator` (Domain.Shared) and as an EF mapping in `ClinicInEfCoreEntityExtensionMappings`.
- **Localization** files are in `Domain.Shared/Localization/ClinicIn/` (`en`, `ar`, `fr`).

### Entity conventions in this repo

These differ from the generic ABP examples in `Backend/.cursor/rules/`; follow the existing code.

- Entities live in `Domain/Entities/` and use `int` keys through `ClinicInBaseEntity` (`FullAuditedEntityWithUser<int, IdentityUser>`, so deletes are soft) or `ClinicInBaseNamedEntity` (adds `Name` and `IsActive`).
- They are plain classes with public setters. `AddDefaultRepositories(includeAllEntities: true)` gives every entity an `IRepository<T, int>`, including child entities such as `PatientHabit`.
- Entities are registered as `DbSet`s with no `OnModelCreating` configuration, so their tables have no `App` prefix (`ClinicInConsts.DbTablePrefix` is unused by them).
- Multi-tenancy is enabled (`MultiTenancyConsts.IsEnabled`), but the clinic entities do not implement `IMultiTenant`, so their rows are not filtered by tenant.

## Tests

xUnit with Shouldly, against in-memory SQLite. Test classes in `Application.Tests` and `Domain.Tests` are abstract and generic over the startup module; they only execute through a concrete subclass in `EntityFrameworkCore.Tests`. A new test class there needs a matching subclass, otherwise it never runs.

## ABP rules

`Backend/.cursor/rules/` holds the ABP guidelines (`framework/`, `template/app.mdc`). The main ones:

- Application services use repositories, never the `DbContext`, and accept and return DTOs, never entities.
- Use the base class properties (`Clock`, `CurrentUser`, `GuidGenerator`, `L`) instead of `DateTime.Now` or injecting those services.
- Register services with `ITransientDependency` / `ISingletonDependency` rather than `AddScoped` and friends.
- No MediatR or Minimal APIs.
- Define permissions in `ClinicInPermissions` and `ClinicInPermissionDefinitionProvider`, and throw `BusinessException` with namespaced codes for domain rule violations.

## Frontend

Still largely the Vite starter: `App.tsx` is the template page, the pages under `src/features/<feature>/pages/` are empty, and there is no router or API client yet. The React Compiler is enabled in `vite.config.ts`. The host's `appsettings.json` sets no `App:CorsOrigins`, so the dev server's origin must be added before the browser can call the API.
