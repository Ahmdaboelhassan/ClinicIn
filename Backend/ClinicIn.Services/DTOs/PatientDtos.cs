using System.ComponentModel.DataAnnotations;

namespace ClinicIn.Services.DTOs;

public class PatientDto
{
    public int Id { get; set; }
    public int Code { get; set; }
    [Required, StringLength(200)] public string Name { get; set; } = string.Empty;
    [StringLength(200)] public string? NameEn { get; set; }
    public bool IsActive { get; set; }
    public string? Description { get; set; }
    [EmailAddress] public string? Email { get; set; }
    public string? Phone { get; set; }
    public byte Gender { get; set; }
    public DateOnly? Birthdate { get; set; }
    public string? Address { get; set; }
    public List<PatientHabitDto> Habits { get; set; } = new();
    public List<PatientChronicDiseaseDto> ChronicDiseases { get; set; } = new();
}

public class PatientHabitDto
{
    public int HabitTypeId { get; set; }
    public int HabitStatusId { get; set; }
    public string? Notes { get; set; }
}

public class PatientChronicDiseaseDto
{
    public int DiseaseId { get; set; }
    public string? Notes { get; set; }
}
