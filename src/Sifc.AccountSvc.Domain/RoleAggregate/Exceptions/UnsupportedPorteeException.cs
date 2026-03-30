namespace Sifc.AccountSvc.Domain.RoleAggregate.Exceptions;

internal class UnsupportedPorteeException(string value)
    : Exception($"Portée \"{value}\" is unsupported.")
{
}
