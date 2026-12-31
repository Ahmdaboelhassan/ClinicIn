using System.ComponentModel.DataAnnotations.Schema;
using ClinicIn.Domain.BaseModels;
using ClinicIn.Domain.Enums;

namespace ClinicIn.Domain.Entities.Clinic;

[Table("Patients", Schema = nameof(Schemes.Clinic))]
public class Patient : BaseNamedEntity
{
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public byte Gender { get; set; }
    public DateOnly? Birthdate { get; set; }
    public string? Address { get; set; }
    public List<PatientHabit> Habits { get; set; } = new();
    public List<PatientChronicDisease> ChronicDiseases { get; set; } = new();
}
