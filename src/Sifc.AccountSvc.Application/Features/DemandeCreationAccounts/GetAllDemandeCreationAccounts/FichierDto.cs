
using Sifc.AccountSvc.Domain.DocumentExigibleAggregate;

namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetAllDemandeCreationAccounts;
public class FichierDto
{
    public Guid Id { get; set; }
    public string? FileName { get;  set; }
    public string? NodeId { get;  set; }
    public Guid DemandeCreationAccountId { get;  set; }
    public string? Status { get;  set; }
    public string? Typepieces { get;  set; }

}
