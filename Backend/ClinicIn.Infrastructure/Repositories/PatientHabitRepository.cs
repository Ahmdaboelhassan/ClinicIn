using ClinicIn.Domain.Entities.Clinic;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Infrastructure.Context;

namespace ClinicIn.Infrastructure.Repositories;

public class PatientHabitRepository : Repository<PatientHabit>, IPatientHabitRepository
{
    public PatientHabitRepository(AppDbContext context) : base(context) { }
}
