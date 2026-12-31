using ClinicIn.Localization;
using ClinicIn.Pages;
using System;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace ClinicIn.Permissions;

public class ClinicInPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(ClinicInPermissions.GroupName, L("Permission:ClinicIn"));

        foreach (var page in Enum.GetValues<ESystemPages>())
        {
            myGroup.AddPermission(ClinicInPermissions.Pages.For(page), L("Permission:" + page));
        }
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ClinicInResource>(name);
    }
}
