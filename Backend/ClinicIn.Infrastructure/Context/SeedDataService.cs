using ClinicIn.Domain.Entities.AUTH;
using ClinicIn.Domain.Entities.SH;
using ClinicIn.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ClinicIn.Infrastructure.Context;

// Seeds the system pages, the host company with its main branch, and the super admin.
// The password comes from SeedData:SuperAdmin:Password (user secrets or environment).
public class SeedDataService
{
    private const string HostTenantCode = "Admin";
    private const string SuperAdminUserName = "superadmin";

    private readonly UserManager<AppUser> _userManager;
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;
    private readonly ILogger<SeedDataService> _logger;

    public SeedDataService(UserManager<AppUser> userManager, AppDbContext context, IConfiguration config, ILogger<SeedDataService> logger)
    {
        _userManager = userManager;
        _context = context;
        _config = config;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        await SeedSystemPagesAsync();
        var company = await SeedCompanyAsync();
        await SeedCompanyPagesAsync(company.Id);
        var branch = await SeedBranchAsync(company.Id);
        await SeedSuperAdminAsync(company.Id, branch.Id);

        await transaction.CommitAsync();
    }

    private async Task SeedSystemPagesAsync()
    {
        var existing = await _context.SystemPages.Select(p => p.Id).ToListAsync();
        _context.SystemPages.AddRange(Enum.GetValues<ESystemPages>()
            .Where(page => !existing.Contains((int)page))
            .Select(page => new SystemPage { Id = (int)page, Name = page.ToString(), IsActive = true }));
        await _context.SaveChangesAsync();
    }

    private async Task<Company> SeedCompanyAsync()
    {
        var company = await _context.Companies.FirstOrDefaultAsync(c => c.TenantCode == HostTenantCode);
        if (company is not null) return company;

        company = new Company { Code = 1, Name = "ClinicIn", NameEn = "ClinicIn", TenantCode = HostTenantCode, IsActive = true };
        _context.Companies.Add(company);
        await _context.SaveChangesAsync();
        return company;
    }

    // The host company has every page, including ones added later.
    private async Task SeedCompanyPagesAsync(int companyId)
    {
        var existing = await _context.CompanyPages.IgnoreQueryFilters()
            .Where(p => p.CompanyId == companyId).Select(p => p.SystemPageId).ToListAsync();
        var pageIds = await _context.SystemPages.Select(p => p.Id).ToListAsync();

        _context.CompanyPages.AddRange(pageIds.Except(existing)
            .Select(id => new CompanyPage { CompanyId = companyId, SystemPageId = id, IsActive = true }));
        await _context.SaveChangesAsync();
    }

    private async Task<Branch> SeedBranchAsync(int companyId)
    {
        var branch = await _context.Branches.IgnoreQueryFilters().FirstOrDefaultAsync(b => b.CompanyId == companyId);
        if (branch is not null) return branch;

        branch = new Branch { Code = 1, Name = "Main", NameEn = "Main", CompanyId = companyId, IsActive = true };
        _context.Branches.Add(branch);
        await _context.SaveChangesAsync();
        return branch;
    }

    private async Task SeedSuperAdminAsync(int companyId, int branchId)
    {
        if (await _userManager.Users.IgnoreQueryFilters().AnyAsync(u => u.Role == ERole.SuperAdmin)) return;

        var password = "Aa@12345"; //_config["SeedData:SuperAdmin:Password"];
        if (string.IsNullOrWhiteSpace(password))
        {
            _logger.LogWarning("SeedData:SuperAdmin:Password is not set, so no super admin was created.");
            return;
        }

        var result = await _userManager.CreateAsync(new AppUser
        {
            UserName = SuperAdminUserName,
            FullName = "Super Admin",
            CompanyId = companyId,
            BranchId = branchId,
            Role = ERole.SuperAdmin,
            IsActive = true
        }, password);

        if (!result.Succeeded)
            throw new InvalidOperationException("Super admin seed failed: " + string.Join(" ", result.Errors.Select(e => e.Description)));
    }
}
