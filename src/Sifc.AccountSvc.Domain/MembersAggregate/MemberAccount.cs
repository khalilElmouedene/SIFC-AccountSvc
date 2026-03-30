namespace Sifc.AccountSvc.Domain.MembersAggregate;
public class MemberAccount : AuditableEntity<MemberAccountId>
{
    public MemberId MemberId { get; private set; }
    public Guid PartiePrenantId { get; private set; }
    public HashSet<Guid> RoleIds { get; private set; } = new HashSet<Guid>();
    public HashSet<Guid>? ObjectIds { get; private set; } = new HashSet<Guid>();
    public string Email { get; private set; } = string.Empty;
    private MemberAccount() { }

    private MemberAccount(
        MemberId memberId, 
        Guid partiePrenantId, 
        HashSet<Guid> roleIds, 
        HashSet<Guid>? objectIds,
        string email)
    {
        Id = MemberAccountId.New();
        MemberId = memberId;
        PartiePrenantId = partiePrenantId;
        RoleIds = roleIds;
        ObjectIds = objectIds;
        Email = email;
    }

    public static MemberAccount CreateNew(
        MemberId memberId,
        Guid partiePrenantId, 
        HashSet<Guid> roleIds,
        HashSet<Guid>? objectIds,
        string email)
    {
        if (memberId == null) throw new ArgumentNullException(nameof(memberId));
        if (partiePrenantId == Guid.Empty) throw new ArgumentException("PartiePrenantId cannot be empty.", nameof(partiePrenantId));

        return new MemberAccount(memberId, partiePrenantId, roleIds, objectIds, email);
    }

    


}
