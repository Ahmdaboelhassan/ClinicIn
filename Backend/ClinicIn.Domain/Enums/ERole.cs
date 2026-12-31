namespace ClinicIn.Domain.Enums;

// Stored in the database and mirrored in the frontend, so never renumber.
// A lower number means more access.
public enum ERole : byte
{
    SuperAdmin = 0,   // every clinic, every page
    Admin = 1,        // every page assigned to the clinic
    Doctor = 2,       // the pages ticked for the user
    Receptionist = 3  // the pages ticked for the user
}
