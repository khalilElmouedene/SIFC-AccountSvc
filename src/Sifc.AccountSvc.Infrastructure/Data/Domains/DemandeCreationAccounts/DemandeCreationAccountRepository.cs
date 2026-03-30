using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;

namespace Sifc.AccountSvc.Infrastructure.Data.Domains.DemandeCreationAccounts;

internal class DemandeCreationAccountRepository(ApplicationDbContext dbContext) : BaseEFRepository<DemandeCreationAccount, DemandeCreationAccountId>(dbContext), IDemandeCreationAccountRepository
{

    public async Task<int> GetDemandeByNumeroIdentificationAsync(string numeroIdentification, CancellationToken cancellationToken = default)
    {

        return await DbSet.AsNoTracking()
            .AsNoTracking()
            .CountAsync(p => p.NumeroIdentification == numeroIdentification, cancellationToken);
    }

    public async Task<int> GetDemandeByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
       return await DbSet.AsNoTracking()
           .CountAsync(e => e.Email == email, cancellationToken);
    }

  
   
}