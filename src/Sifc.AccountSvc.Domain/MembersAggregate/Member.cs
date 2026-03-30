using Sifc.AccountSvc.Domain.CommuneAggregate;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.AccountSvc.Domain.MembersAggregate.Rules;

namespace Sifc.AccountSvc.Domain.MembersAggregate;
/// <summary>
/// Représente un membre dans le système.
/// </summary>
public sealed class Member : AuditableEntity<MemberId>, IAggregateRoot
{
    public string PhoneNumber { get; private set; }
    public string Email { get; private set; }
    public string Nom { get; private set; }
    public string Prenom { get; private set; }
    public string Username { get; private set; }
    public bool Status { get; private set; }
    public string? KeycloakAccountId { get; private set; }
    public DateTimeOffset? DateNaissance { get; private set; }
    public Sexe Sexe { get; private set; }
    public TypeIdentificationMember TypeIdentification { get; private set; }
    public string NumeroIdentification { get; private set; }
    public ICollection<MemberAccount> MemberAccounts { get; private set; } = new List<MemberAccount>();
    public ICollection<MemberFichier> MemberFichiers { get; private set; } = new List<MemberFichier>();
    public string NodeId { get; private set; }

    private Member() { }

    private Member(
        string phoneNumber,
        string nom,
        string prenom,
        string username,
        string email,
        string numeroIdentification,
        TypeIdentificationMember typeIdentification,
        Sexe sexe,
        DateTimeOffset? dateNaissance)
    {
        Id = MemberId.New();
        Nom = nom;
        Prenom = prenom;
        Username = username;
        PhoneNumber = phoneNumber;
        Email = email;
        TypeIdentification = typeIdentification;
        Sexe = sexe;
        NumeroIdentification = numeroIdentification;
        Status = true;
        DateNaissance = dateNaissance;
    }

    /// <summary>
    /// Crée un nouveau membre.
    /// </summary>
    /// <param name="phoneNumber">Numéro de téléphone du membre.</param>
    /// <param name="nom">Nom du membre.</param>
    /// <param name="prenom">Prénom du membre.</param>
    /// <param name="username">Nom d'utilisateur du membre.</param>
    /// <param name="email">Email du membre.</param>
    /// <param name="communeId">Identifiant de la commune du membre.</param>
    /// <param name="memberRole">Rôle du membre.</param>
    /// <param name="memberCounter">Compteur de membres pour vérifier les règles de création.</param>
    /// <returns>Une instance de <see cref="Member"/>.</returns>
    /// <exception cref="ArgumentException">Lancé si un des paramètres obligatoires est null ou vide.</exception>
    public static Member CreateNew(
        string phoneNumber,
        string nom,
        string prenom,
        string username,
        string email,
        string numeroIdentification,
        TypeIdentificationMember typeIdentification,
        Sexe sexe,
        DateTimeOffset? dateNaissance,
        IMemberCounter memberCounter)
    {
        ArgumentException.ThrowIfNullOrEmpty(nom, nameof(nom));
        ArgumentException.ThrowIfNullOrEmpty(username, nameof(username));
        ArgumentException.ThrowIfNullOrEmpty(prenom, nameof(prenom));

        CheckRule(new CannotCreateMemberWithSameEmail(email, memberCounter));
        CheckRule(new CannotCreateMemberWithSamePhoneNumber(phoneNumber, memberCounter));

        return new Member(phoneNumber, nom, prenom, username, email, numeroIdentification, typeIdentification, sexe, dateNaissance);
    }

    /// <summary>
    /// Définit l'identifiant du compte Keycloak pour le membre.
    /// </summary>
    /// <param name="keycloakAccountId">Identifiant du compte Keycloak.</param>
    public void SetKeycloakAccountId(string keycloakAccountId)
    {
        KeycloakAccountId = keycloakAccountId;
    }

    /// <summary>
    /// Change le statut du membre.
    /// </summary>
    public void ChangeStatus()
    {
        Status = !Status;
    }

    /// <summary>
    /// Edit membre.
    /// </summary>
    /// 
    public void Edit(
        string nom,
        string prenom,
        string username,
        string numeroIdentification,
        TypeIdentificationMember typeIdentification,
        Sexe sexe,
        DateTimeOffset? dateNaissance)
    {
        Nom = nom;
        Prenom = prenom;
        Sexe = sexe;
        TypeIdentification = typeIdentification;
        Username = username;
        NumeroIdentification = numeroIdentification;
        DateNaissance = dateNaissance;
    }

    public void AddMemberAccount(MemberAccount memberAccount)
    {
        if (memberAccount == null) throw new ArgumentNullException(nameof(memberAccount));
        MemberAccounts.Add(memberAccount);
    }

    public void RemoveMemberAccount(MemberAccount memberAccount)
    {
        if (memberAccount == null) throw new ArgumentNullException(nameof(memberAccount));
        MemberAccounts.Remove(memberAccount);
    }

    public void SetNodeId(string nodeId)
    {
        if (string.IsNullOrEmpty(nodeId)) throw new ArgumentException("NodeId cannot be null or empty.", nameof(nodeId));
        NodeId = nodeId;
    }

    public void AddMemberFichier(MemberFichier memberFichier)
    {
        if (memberFichier == null) throw new ArgumentNullException(nameof(memberFichier));
        MemberFichiers.Add(memberFichier);
    }
}
