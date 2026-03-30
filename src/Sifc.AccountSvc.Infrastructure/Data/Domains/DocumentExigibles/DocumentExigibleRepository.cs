using Sifc.AccountSvc.Domain.DocumentExigibleAggregate;

namespace Sifc.AccountSvc.Infrastructure.Data.Domains.DocumentExigibles;

internal class DocumentExigibleRepository(ApplicationDbContext dbContext) : BaseEFRepository<DocumentExigible, DocumentExigibleId>(dbContext), IDocumentExigibleRepository;
