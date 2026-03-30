
namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;

public interface IDemandeCreationAccountRepository : IRepository<DemandeCreationAccount, DemandeCreationAccountId>
{
    Task<int> GetDemandeByEmailAsync(string email, CancellationToken cancellationToken = default(CancellationToken));
    Task<int> GetDemandeByNumeroIdentificationAsync(string numeroIdentification, CancellationToken cancellationToken = default(CancellationToken));


}