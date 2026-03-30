namespace Sifc.AccountSvc.Application.Features.Members.KeycloackMember;

public class GetMemberKeycloackDto
{
    public Guid Id { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public string UserName { get; set; }
    public bool Status { get; set; }
    public string KeycloakAccountId { get; set; }
}