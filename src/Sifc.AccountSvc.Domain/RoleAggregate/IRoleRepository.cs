
namespace Sifc.AccountSvc.Domain.RoleAggregate;
public interface IRoleRepository : IRepository<Role, RoleId>
{
    int GetCountRoleByCode(string email);
}
