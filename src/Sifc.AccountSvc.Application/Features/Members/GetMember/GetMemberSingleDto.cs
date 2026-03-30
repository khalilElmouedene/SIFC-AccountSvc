using System.Text.Json;

namespace Sifc.AccountSvc.Application.Features.Members.GetMember;
public class GetMemberSingleDto
{
    public Guid Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? KeycloakAccountId { get; set; } // Now handled by type handler
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime? DateNaissance { get; set; }
    public string? NodeId { get; set; } // Now handled by type handler
    public string PhoneNumber { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string NumeroIdentification { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Sexe { get; set; } = string.Empty;
    public string TypeIdentification { get; set; } = string.Empty;
    public List<MemberFichierDto> MemberFichiers { get; set; } = new();
    public List<MemberAccountDto> MemberAccounts { get; set; } = new();
}

public class MemberFichierDto
{
    public Guid Id { get; set; }
    public string NodeId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string TypeFichier { get; set; } = string.Empty;
}

public class MemberAccountDto
{
    public Guid Id { get; set; }
    public Guid PartiePrenantId { get; set; }
    public string Email { get; set; }
    public List<Guid> RoleIds { get; set; } = new();
    public List<Guid> ObjectIds { get; set; } = new();
    public List<string> RoleNames { get; set; } = new(); // New property for role names
    public List<string> CommuneNames { get; set; } = new(); // New property for commune names
}

public class GetMemberSingleDtoRaw
{
    public Guid Id { get; set; }
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public string Email { get; set; }
    public string? KeycloakAccountId { get; set; }
    public DateTime? DateNaissance { get; set; }
    public string? NodeId { get; set; }
    public string PhoneNumber { get; set; }
    public string Username { get; set; }
    public string NumeroIdentification { get; set; }
    public string Status { get; set; }
    public string Sexe { get; set; }
    public string TypeIdentification { get; set; }
    public string? MemberFichiers { get; set; }   // JSON array as string
    public string? MemberAccounts { get; set; }   // JSON array as string
}

public class MemberAccountDtoRaw
{
    public Guid Id { get; set; }
    public Guid PartiePrenantId { get; set; }
    public string Email { get; set; }
    public string? RoleIds { get; set; }   // comma-separated Guids
    public string? ObjectIds { get; set; } // comma-separated Guids
    public string? RoleNames { get; set; }   // comma-separated role names (new property)
    public string? CommuneNames { get; set; } // comma-separated commune names (new property)
}