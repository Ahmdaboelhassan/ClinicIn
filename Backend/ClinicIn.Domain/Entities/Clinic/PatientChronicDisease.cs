using System.ComponentModel.DataAnnotations.Schema;
using ClinicIn.Domain.BaseModels;
using ClinicIn.Domain.Enums;

namespace ClinicIn.Domain.Entities.Clinic;

[Table("PatientChronicDiseases", Schema = nameof(Schemes.Clinic))]
public class PatientChronicDisease : BaseEntity
{
    public int PatientId { get; set; }
    public int DiseaseId { get; set; }
    public string? Notes { get; set; }

    [ForeignKey(nameof(PatientId))]
    public Patient? Patient { get; set; }
}
