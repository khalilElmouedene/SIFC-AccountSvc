namespace Sifc.AccountSvc.Domain.MembersAggregate.Exeptions;


internal class UnsupportedMemberStatusException(string value)
    : Exception($"Status \"{value}\" is unsupported.")
{
}
