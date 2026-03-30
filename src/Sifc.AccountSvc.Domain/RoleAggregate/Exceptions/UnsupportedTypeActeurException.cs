namespace Sifc.AccountSvc.Domain.RoleAggregate.Exceptions;
internal class UnsupportedTypeActeurException(string value)
    : Exception($"Type Acteur \"{value}\" is unsupported.")
{
}
