namespace Sifc.AccountSvc.Domain.MembersAggregate.Exeptions;

internal class UnsupportedMemberRoleExceptio(string value)
    : Exception($"Role \"{value}\" is unsupported.")
{
}
