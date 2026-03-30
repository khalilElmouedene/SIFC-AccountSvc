namespace Sifc.AccountSvc.Domain.MembersAggregate;
public class MemberFichier : AuditableEntity<MemberFichierId>
{
    public string FileName { get; private set; }
    public string NodeId { get; private set; }
    public TypeFichierMember TypeFichier { get; private set; }
    public MemberId MemberId { get; private set; }

    private MemberFichier() { }

    private MemberFichier(string fileName, string nodeId, TypeFichierMember typeFichier, MemberId memberId)
    {
        Id = MemberFichierId.New();
        FileName = fileName;
        NodeId = nodeId;
        TypeFichier = typeFichier;
        MemberId = memberId;
    }

    public static MemberFichier CreateNew(string fileName, string nodeId, TypeFichierMember typeFichier, MemberId memberId)
    {
        if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("FileName cannot be null or empty.", nameof(fileName));
        if (string.IsNullOrWhiteSpace(nodeId)) throw new ArgumentException("NodeId cannot be null or empty.", nameof(nodeId));
        if (typeFichier == null) throw new ArgumentNullException(nameof(typeFichier));
        if (memberId == null) throw new ArgumentNullException(nameof(memberId));

        return new MemberFichier(fileName, nodeId, typeFichier, memberId);
    }


}
