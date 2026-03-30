namespace Sifc.AccountSvc.Application.Features.Communes.GetCommune;

public class CommuneDto
{
    public Guid Id { get; set; }
    public string Libelle { get; set; }
    public DateTimeOffset CreatedOn { get; set; }
    public DateTimeOffset? LastModifiedOn { get; set; }
}
