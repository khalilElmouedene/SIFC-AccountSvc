namespace Sifc.AccountSvc.Domain.MembersAggregate.Rules;
internal class CannotCreateMemberWithSameEmail(string email, IMemberCounter memberCounter) : IBusinessRule
{
    public string Message => "Impossible de créer un agent communal avec le même email";

    public bool IsBroken() => memberCounter.CountMemberWithEmail(email) > 0;
}
