using Sifc.AccountSvc.Domain.CommuneAggregate;

namespace Sifc.AccountSvc.Infrastructure.Data.Domains.Communes;
internal class CommuneRepository(ApplicationDbContext dbContext) : BaseEFRepository<Commune, CommuneId>(dbContext), ICommuneRepository;
