namespace Sifc.AccountSvc.Domain.MembersAggregate.Rules;
internal class CannotCreateMemberWithSamePhoneNumber(string phoneNumber, IMemberCounter memberCounter) : IBusinessRule
{
    public string Message => "Impossible de créer un member avec le même numéro de téléphone";

    public bool IsBroken() => memberCounter.CountMemberWithPhoneNumber(phoneNumber) > 0;
}
