using ClinicIn.Pages;

namespace ClinicIn.Permissions;

public static class ClinicInPermissions
{
    public const string GroupName = "ClinicIn";

    /* One permission per page: use them as [Authorize(ClinicInPermissions.Pages.X)]. */
    public static class Pages
    {
        private const string Prefix = GroupName + ".Pages.";

        public const string Patients = Prefix + nameof(ESystemPages.Patients);
        public const string Doctors = Prefix + nameof(ESystemPages.Doctors);
        public const string Users = Prefix + nameof(ESystemPages.Users);

        public static string For(ESystemPages page) => Prefix + page;
    }
}
