using Sifc.AccountSvc.Domain.PaysAggregate;
namespace Sifc.AccountSvc.Infrastructure.Data.Domains.Pays;
internal class PaysRepository(ApplicationDbContext context) : BaseEFRepository<Domain.PaysAggregate.Pays, PaysId>(context), IPaysRepository;

