using ClinicIn.Domain.IRepositories;
using ClinicIn.Infrastructure.Context;

namespace ClinicIn.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    public UnitOfWork(AppDbContext context) => _context = context;

    public ICompanyRepository Companies => new CompanyRepository(_context);
    public IBranchRepository Branches => new BranchRepository(_context);
    public ISystemPageRepository SystemPages => new SystemPageRepository(_context);
    public ICompanyPageRepository CompanyPages => new CompanyPageRepository(_context);
    public IUsersPageRepository UsersPages => new UsersPageRepository(_context);
    public IPatientRepository Patients => new PatientRepository(_context);
    public IPatientHabitRepository PatientHabits => new PatientHabitRepository(_context);
    public IPatientChronicDiseaseRepository PatientChronicDiseases => new PatientChronicDiseaseRepository(_context);

    public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
}
