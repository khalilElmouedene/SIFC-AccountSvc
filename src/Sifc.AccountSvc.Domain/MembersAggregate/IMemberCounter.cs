namespace Sifc.AccountSvc.Domain.MembersAggregate;
public interface IMemberCounter
{
    int CountMemberWithEmail(string email);
    int CountMemberWithPhoneNumber(string phoneNumber);
    Task<int> CountMemberWithCommuneId(Guid communeId);
}
