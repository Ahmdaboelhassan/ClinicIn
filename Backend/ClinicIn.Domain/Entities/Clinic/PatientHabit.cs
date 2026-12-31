using System.ComponentModel.DataAnnotations.Schema;
using ClinicIn.Domain.BaseModels;
using ClinicIn.Domain.Enums;

namespace ClinicIn.Domain.Entities.Clinic;

[Table("PatientHabits", Schema = nameof(Schemes.Clinic))]
public class PatientHabit : BaseEntity
{
    public int PatientId { get; set; }
    public int HabitTypeId { get; set; }
    public int HabitStatusId { get; set; }
    public string? Notes { get; set; }

    [ForeignKey(nameof(PatientId))]
    public Patient? Patient { get; set; }
}
