

namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
public class Fichier : AuditableEntity<FichierId>
{

    public string FileName { get; private set; }
    public string NodeId { get; private set; }
    public DemandeCreationAccountId DemandeCreationAccountId { get; private set; }
    public StatusFichier Status { get; private set; }
    public TypeIdentification Typepieces { get; private set; }

    private Fichier()
    {
        
    }
    private Fichier(DemandeCreationAccountId demandeCreationAccountId, TypeIdentification typeIdentification, string fileName, string nodeId)
    {
        Id = FichierId.New();
        DemandeCreationAccountId = demandeCreationAccountId;
        FileName = fileName;
        Status = StatusFichier.Nouveau;
        NodeId = nodeId;
        Typepieces = typeIdentification;
    }

    public static Fichier CreateNew(DemandeCreationAccountId demandeCreationAccountId, TypeIdentification typeIdentification, string fileName, string nodeId)
    {
        return new Fichier(demandeCreationAccountId, typeIdentification, fileName, nodeId);
    }

    public void EditStatus(StatusFichier status)
    {
        Status = status;
    }

}
