namespace Sifc.AccountSvc.Api.Controllers.AggentsCommunals;

public class CreateMemberRequest
{
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public string MemberRole { get; set; }
    public Guid CommuneId { get; set; }
}
