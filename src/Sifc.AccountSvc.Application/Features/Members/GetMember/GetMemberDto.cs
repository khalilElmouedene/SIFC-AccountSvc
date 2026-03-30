namespace Sifc.AccountSvc.Application.Features.Members.GetMember;
public class GetMemberDto
{
    public Guid Id { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string MemberRole { get; set; }
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public string UserName { get; set; }
    public bool Status { get; set; }
    public Guid CommuneId { get; set; }
    public string CommuneName { get; set; }
    public List<string> RoleNames { get; set; } = new List<string>(); // New property

}
