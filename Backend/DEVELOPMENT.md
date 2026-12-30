# ClinicIn Backend: Architecture and Development Guide

## 1. Architecture

A layered monolith built on ABP Framework 10.6, .NET 10, EF Core and SQL Server, following Domain Driven Design.

```
        HTTP client (React app, Swagger)
                     │
          ┌──────────▼──────────┐
          │    HttpApi.Host     │  startup, auth (OpenIddict), CORS, Swagger
          └──────────┬──────────┘
          ┌──────────▼──────────┐      ┌───────────────────────┐
          │     Application     │─────►│ Application.Contracts │
          │ services, mappers   │      │ DTOs, interfaces,     │
          └──────────┬──────────┘      │ permissions           │
          ┌──────────▼──────────┐      └───────────┬───────────┘
          │       Domain        │                  │
          │ entities, rules     │                  │
          └──────────┬──────────┘                  │
          ┌──────────▼─────────────────────────────▼───┐
          │               Domain.Shared                │
          │   constants, localization, error codes     │
          └────────────────────────────────────────────┘

  EntityFrameworkCore ──► Domain      (DbContext, migrations)
  DbMigrator          ──► applies migrations and seeds data
```

Arrows mean "depends on". A lower layer never references a higher one.

| Project (`src/ClinicIn.*`) | What goes in it | What does not |
|---|---|---|
| `Domain.Shared` | Constants, localization, error codes, enums | Entities, logic |
| `Domain` | Entities, domain services, repository interfaces | DTOs, EF Core code |
| `Application.Contracts` | DTOs, service interfaces, permissions | Entities |
| `Application` | Service implementations, mappers | `DbContext` |
| `EntityFrameworkCore` | `ClinicInDbContext`, migrations, custom repositories | Business rules |
| `HttpApi` | Hand-written controllers, only if needed | Business rules |
| `HttpApi.Host` | Configuration and middleware | Features |
| `HttpApi.Client` | C# client proxies for other .NET apps | |

### How a request flows

`POST /api/app/doctor` → ABP's generated controller → validation of the DTO → permission check → `DoctorService.CreateAsync` → mapper turns the DTO into an entity → `IRepository<Doctor, int>` → `ClinicInDbContext` → SQL Server.

ABP handles the transaction (unit of work), audit columns and soft delete.

You do not write controllers: every application service in the `Application` project becomes a REST API.

## 2. First-time setup

Needs the .NET 10 SDK, Node, the ABP CLI, the EF Core tool (`dotnet tool install -g dotnet-ef`) and SQL Server. Run from `Backend/`:

1. Set `ConnectionStrings:Default` in **both** `src/ClinicIn.DbMigrator/appsettings.json` and `src/ClinicIn.HttpApi.Host/appsettings.json`.
2. `abp install-libs`
3. `dotnet run --project src/ClinicIn.DbMigrator`
4. `dotnet run --project src/ClinicIn.HttpApi.Host`
5. Open https://localhost:44358/swagger and use **Authorize**. The user is `admin`; the default password is in `ClinicInConsts.cs`.

## 3. Adding a feature

The example is Doctor CRUD. The `Doctor` entity and its table already exist, so for Doctor start at step 3. The code in this guide was compiled and tested against this solution, but it is not yet in `src/`.

| Step | Project | File |
|---|---|---|
| 1. Entity | Domain | `Entities/Doctor.cs` |
| 2. Database | EntityFrameworkCore | `ClinicInDbContext.cs` and a migration |
| 3. Constants | Domain.Shared | `Doctors/DoctorConsts.cs` |
| 4. DTOs | Application.Contracts | `Dtos/Doctor/` |
| 5. Permissions | Application.Contracts | `Permissions/` |
| 6. Interface | Application.Contracts | `Services/IDoctorService.cs` |
| 7. Mapper | Application | `Mappers/DoctorMapper.cs` |
| 8. Service | Application | `Services/DoctorService.cs` |
| 9. Localization | Domain.Shared | `Localization/ClinicIn/*.json` |
| 10. Tests | test | two classes |

### Step 1: Entity (new features only)

Inherit `ClinicInBaseNamedEntity` (gives `int Id`, `Name`, `IsActive`, audit fields and soft delete) or `ClinicInBaseEntity` (the same without `Name` and `IsActive`).

```csharp
public class Specialty : ClinicInBaseNamedEntity
{
    public string? Description { get; set; }
}
```

### Step 2: Database (new or changed entities only)

Add to `ClinicInDbContext`:

```csharp
public DbSet<Specialty> Specialties { get; set; }
```

Then:

```bash
cd src/ClinicIn.EntityFrameworkCore
dotnet ef migrations add Added_Specialty
cd ../..
dotnet run --project src/ClinicIn.DbMigrator
```

Read the generated migration before applying it.

### Step 3: Constants

`src/ClinicIn.Domain.Shared/Doctors/DoctorConsts.cs`. DTOs cannot see `ClinicInConsts`, which is in `Domain`.

```csharp
namespace ClinicIn.Doctors;

public static class DoctorConsts
{
    public const int MaxNameLength = 1000;
}
```

The same rule applies to enums: `EGender` is in `Domain`, so DTOs cannot use it. Move an enum to `Domain.Shared` when a DTO needs it.

### Step 4: DTOs

`src/ClinicIn.Application.Contracts/Dtos/Doctor/DoctorDto.cs` (output):

```csharp
using System;
using Volo.Abp.Application.Dtos;

namespace ClinicIn.Dtos.Doctor;

public class DoctorDto : FullAuditedEntityDto<int>
{
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public byte Gender { get; set; }
    public DateOnly? Birthdate { get; set; }
    public string? Address { get; set; }
    public int SpecialtyId { get; set; }
    public string? Title { get; set; }
}
```

`CreateUpdateDoctorDto.cs` (input, with validation):

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using ClinicIn.Doctors;

namespace ClinicIn.Dtos.Doctor;

public class CreateUpdateDoctorDto
{
    [Required]
    [StringLength(DoctorConsts.MaxNameLength)]
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    [EmailAddress]
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public byte Gender { get; set; }
    public DateOnly? Birthdate { get; set; }
    public string? Address { get; set; }
    public int SpecialtyId { get; set; }
    public string? Title { get; set; }
}
```

### Step 5: Permissions

In `ClinicInPermissions.cs`, inside the class:

```csharp
public static class Doctors
{
    public const string Default = GroupName + ".Doctors";
    public const string Create = Default + ".Create";
    public const string Edit = Default + ".Edit";
    public const string Delete = Default + ".Delete";
}
```

In `ClinicInPermissionDefinitionProvider.Define`:

```csharp
var doctors = myGroup.AddPermission(ClinicInPermissions.Doctors.Default, L("Permission:Doctors"));
doctors.AddChild(ClinicInPermissions.Doctors.Create, L("Permission:Create"));
doctors.AddChild(ClinicInPermissions.Doctors.Edit, L("Permission:Edit"));
doctors.AddChild(ClinicInPermissions.Doctors.Delete, L("Permission:Delete"));
```

Run the DbMigrator again afterwards so the `admin` role is granted the new permissions.

### Step 6: Service interface

Replace the empty `Services/IDoctorService.cs`:

```csharp
using ClinicIn.Dtos.Doctor;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace ClinicIn.Services;

public interface IDoctorService :
    ICrudAppService<DoctorDto, int, PagedAndSortedResultRequestDto, CreateUpdateDoctorDto>
{
}
```

### Step 7: Mapper

`src/ClinicIn.Application/Mappers/DoctorMapper.cs`. Mapperly generates the code at build time; `ITransientDependency` registers the class for injection.

```csharp
using ClinicIn.Dtos.Doctor;
using ClinicIn.Entities;
using Riok.Mapperly.Abstractions;
using Volo.Abp.DependencyInjection;

namespace ClinicIn.Mappers;

[Mapper]
public partial class DoctorMapper : ITransientDependency
{
    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    public partial DoctorDto ToDto(Doctor doctor);

    [MapperRequiredMapping(RequiredMappingStrategy.Source)]
    public partial Doctor ToEntity(CreateUpdateDoctorDto input);

    [MapperRequiredMapping(RequiredMappingStrategy.Source)]
    public partial void Update(CreateUpdateDoctorDto input, Doctor doctor);
}
```

### Step 8: Service

`src/ClinicIn.Application/Services/DoctorService.cs`. `CrudAppService` provides get, list (paged), create, update and delete.

```csharp
using ClinicIn.Dtos.Doctor;
using ClinicIn.Entities;
using ClinicIn.Mappers;
using ClinicIn.Permissions;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace ClinicIn.Services;

public class DoctorService :
    CrudAppService<Doctor, DoctorDto, int, PagedAndSortedResultRequestDto, CreateUpdateDoctorDto>,
    IDoctorService
{
    private readonly DoctorMapper _mapper;

    public DoctorService(IRepository<Doctor, int> repository, DoctorMapper mapper)
        : base(repository)
    {
        _mapper = mapper;

        GetPolicyName = ClinicInPermissions.Doctors.Default;
        GetListPolicyName = ClinicInPermissions.Doctors.Default;
        CreatePolicyName = ClinicInPermissions.Doctors.Create;
        UpdatePolicyName = ClinicInPermissions.Doctors.Edit;
        DeletePolicyName = ClinicInPermissions.Doctors.Delete;
    }

    protected override DoctorDto MapToGetOutputDto(Doctor entity) => _mapper.ToDto(entity);

    protected override DoctorDto MapToGetListOutputDto(Doctor entity) => _mapper.ToDto(entity);

    protected override Doctor MapToEntity(CreateUpdateDoctorDto input) => _mapper.ToEntity(input);

    protected override void MapToEntity(CreateUpdateDoctorDto input, Doctor entity) => _mapper.Update(input, entity);
}
```

This exposes:

| Method | URL |
|---|---|
| GET | `/api/app/doctor` |
| GET | `/api/app/doctor/{id}` |
| POST | `/api/app/doctor` |
| PUT | `/api/app/doctor/{id}` |
| DELETE | `/api/app/doctor/{id}` |

For a feature that is not plain CRUD, inherit `ClinicInAppService` and write the methods yourself. The name prefix picks the HTTP verb (`Get…` → GET, `Create…` → POST, `Update…` → PUT, `Delete…` → DELETE, anything else → POST).

### Step 9: Localization

Add inside `"texts"` in `en.json`, and translate in `ar.json` and `fr.json`:

```json
"Permission:Doctors": "Doctors",
"Permission:Create": "Create",
"Permission:Edit": "Edit",
"Permission:Delete": "Delete"
```

### Step 10: Tests

**Do this once first.** The audit columns (`CreatorId` and others) are foreign keys to `AbpUsers`, but the fake user that tests run as is not in the test database. Without it, any test that saves a clinic entity fails with `FOREIGN KEY constraint failed`.

`test/ClinicIn.Domain.Tests/TestUserDataSeedContributor.cs`:

```csharp
using System;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;

namespace ClinicIn;

public class TestUserDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IIdentityUserRepository _userRepository;

    public TestUserDataSeedContributor(IIdentityUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        // Same id as in FakeCurrentPrincipalAccessor
        var userId = Guid.Parse("2e701e62-0953-4dd3-910b-dc6cc93ccb0d");

        if (await _userRepository.FindAsync(userId) == null)
        {
            await _userRepository.InsertAsync(
                new IdentityUser(userId, "test-user", "test-user@clinicin.test", context.TenantId),
                autoSave: true);
        }
    }
}
```

`test/ClinicIn.Application.Tests/Doctors/DoctorServiceTests.cs`:

```csharp
using System.Threading.Tasks;
using ClinicIn.Dtos.Doctor;
using ClinicIn.Services;
using Shouldly;
using Volo.Abp.Modularity;
using Xunit;

namespace ClinicIn.Doctors;

public abstract class DoctorServiceTests<TStartupModule> : ClinicInApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly IDoctorService _doctorService;

    protected DoctorServiceTests()
    {
        _doctorService = GetRequiredService<IDoctorService>();
    }

    [Fact]
    public async Task Should_Create_And_Update_Doctor()
    {
        var created = await _doctorService.CreateAsync(new CreateUpdateDoctorDto { Name = "Sara" });
        created.Id.ShouldBeGreaterThan(0);

        await _doctorService.UpdateAsync(created.Id, new CreateUpdateDoctorDto { Name = "Sara Ali" });

        (await _doctorService.GetAsync(created.Id)).Name.ShouldBe("Sara Ali");
    }
}
```

`test/ClinicIn.EntityFrameworkCore.Tests/EntityFrameworkCore/Applications/EfCoreDoctorServiceTests.cs`. Without this subclass the test never runs.

```csharp
using ClinicIn.Doctors;
using Xunit;

namespace ClinicIn.EntityFrameworkCore.Applications;

[Collection(ClinicInTestConsts.CollectionDefinitionName)]
public class EfCoreDoctorServiceTests : DoctorServiceTests<ClinicInEntityFrameworkCoreTestModule>
{
}
```

Run `dotnet test ClinicIn.slnx`. Tests use in-memory SQLite and skip permission checks.

## 4. Where business rules go

| Rule | Place | Example |
|---|---|---|
| Input shape | Attributes on the input DTO | name required, valid email |
| One entity's own state | Method on the entity | a closed visit cannot be edited |
| Needs a query or several entities | Domain service (`SpecialtyManager : DomainService`) | specialty name must be unique |
| Coordinating a use case | Application service | register a patient with habits |

For a broken rule, throw `new BusinessException("ClinicIn:SpecialtyNameExists")` and add that code as a key in the localization files.

## 5. Conventions

- Services use `IRepository<T, int>`, never `ClinicInDbContext`.
- Services accept and return DTOs, never entities.
- Use `Clock.Now` and `CurrentUser`, not `DateTime.Now`.
- Register classes with `ITransientDependency` or `ISingletonDependency`, not `AddScoped`.

## 6. Open decisions

- **Multi-tenancy** is on, but clinic entities do not implement `IMultiTenant`, so all tenants would see the same patients and doctors. Decide this before storing real data.
- **CORS:** set `App:CorsOrigins` in the host's `appsettings.json` (for example `http://localhost:5173`) before the React app calls the API.

More detail on ABP patterns is in `.cursor/rules/`.
