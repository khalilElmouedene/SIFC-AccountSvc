using Sifc.AccountSvc.Domain.MembersAggregate.Exeptions;

namespace Sifc.AccountSvc.Domain.MembersAggregate;
public class MemberStatus : ValueObject
{
    public MemberStatus(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static MemberStatus Actif => new("Actif");
    public static MemberStatus NonActif => new("Non-Actif");

    protected static IEnumerable<MemberStatus> SupportedAggentsCommunalStatus
    {
        get
        {
            yield return Actif;
            yield return NonActif;
        }
    }

    public static MemberStatus From(string value)
    {
        var status = new MemberStatus(value);

        if (!SupportedAggentsCommunalStatus.Contains(status))
        {
            throw new UnsupportedMemberStatusException(value);
        }

        return status;
    }
}
