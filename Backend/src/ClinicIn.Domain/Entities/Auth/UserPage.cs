using ClinicIn.Pages;
using System;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace ClinicIn.Entities.Auth;

/* A page a (non admin) user is allowed to open. */
public class UserPage : Entity<int>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public ESystemPages Page { get; private set; }

    private UserPage()
    {
    }

    public UserPage(Guid? tenantId, Guid userId, ESystemPages page)
    {
        TenantId = tenantId;
        UserId = userId;
        Page = page;
    }
}
