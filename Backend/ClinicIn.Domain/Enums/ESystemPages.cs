namespace ClinicIn.Domain.Enums;

// Stored in the database and mirrored in Frontend/src/shared/pages.ts, so never renumber.
// New values are added to Auth.SystemPages at startup.
public enum ESystemPages
{
    Patients = 1,
    Doctors = 2,
    Users = 3,
    Branches = 4
}
