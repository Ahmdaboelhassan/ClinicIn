namespace ClinicIn;

public static class ClinicInRoles
{
    /* For the developers only. Lives outside every clinic, can open all of them,
     * and is never offered to or listed for end users.
     */
    public const string SuperAdmin = "superadmin";

    /* The role ABP seeds. Opens every page of its clinic. */
    public const string Admin = "admin";

    /* These two open the pages ticked for each user. */
    public const string Doctor = "Doctor";
    public const string Receptionist = "Receptionist";

    /* The roles a clinic can give to its staff. */
    public static readonly string[] Staff = [Admin, Doctor, Receptionist];
}
