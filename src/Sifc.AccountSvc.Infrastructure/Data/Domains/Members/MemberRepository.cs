using Sifc.AccountSvc.Domain.MembersAggregate;

namespace Sifc.AccountSvc.Infrastructure.Data.Domains.Members;
internal class MemberRepository(ApplicationDbContext dbContext) : BaseEFRepository<Member, MemberId>(dbContext), IMemberRepository;