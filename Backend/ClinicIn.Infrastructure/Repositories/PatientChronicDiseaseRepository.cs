using ClinicIn.Domain.Entities.Clinic;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Infrastructure.Context;

namespace ClinicIn.Infrastructure.Repositories;

public class PatientChronicDiseaseRepository : Repository<PatientChronicDisease>, IPatientChronicDiseaseRepository
{
    public PatientChronicDiseaseRepository(AppDbContext context) : base(context) { }
}
