using Sifc.AccountSvc.Domain.RoleAggregate;

namespace Sifc.AccountSvc.Infrastructure.Data.Domains.Roles;
internal class RoleRepository(ApplicationDbContext context) : BaseEFRepository<Role, RoleId>(context), IRoleRepository
{
    public int GetCountRoleByCode(string code)
    {
        return DbSet.Count(p =>
               EF.Property<string>(p, "Code") == code);
    }
}
