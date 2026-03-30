namespace Sifc.AccountSvc.Domain.RoleAggregate.Rules;
internal class CannotCreateRoleWithSameCodeRule(string code, IRoleRepository roleRepository) : IBusinessRule
{
    public string Message => "Impossible de créer un rôle avec le même libellé";

    public bool IsBroken() => roleRepository.GetCountRoleByCode(code) > 0;
}
