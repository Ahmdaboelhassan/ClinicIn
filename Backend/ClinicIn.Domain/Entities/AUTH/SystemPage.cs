using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicIn.Domain.Enums;

namespace ClinicIn.Domain.Entities.AUTH;

// Every page of the system. The id is the ESystemPages value.
[Table("SystemPages", Schema = nameof(Schemes.Auth))]
public class SystemPage
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
