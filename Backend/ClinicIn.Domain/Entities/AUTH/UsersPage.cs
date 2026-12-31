using System.ComponentModel.DataAnnotations.Schema;
using ClinicIn.Domain.Enums;

namespace ClinicIn.Domain.Entities.AUTH;

// The pages of the clinic that a doctor or receptionist can open.
[Table("UsersPages", Schema = nameof(Schemes.Auth))]
public class UsersPage
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int PageId { get; set; }

    [ForeignKey(nameof(UserId))]
    public AppUser? User { get; set; }

    [ForeignKey(nameof(PageId))]
    public CompanyPage? CompanyPage { get; set; }
}
