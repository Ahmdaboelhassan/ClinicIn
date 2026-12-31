namespace ClinicIn.Domain.IRepositories;

public interface IUnitOfWork
{
    ICompanyRepository Companies { get; }
    IBranchRepository Branches { get; }
    ISystemPageRepository SystemPages { get; }
    ICompanyPageRepository CompanyPages { get; }
    IUsersPageRepository UsersPages { get; }
    IPatientRepository Patients { get; }
    IPatientHabitRepository PatientHabits { get; }
    IPatientChronicDiseaseRepository PatientChronicDiseases { get; }

    Task<int> SaveChangesAsync();
}
