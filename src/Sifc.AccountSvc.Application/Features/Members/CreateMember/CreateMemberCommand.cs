using MassTransit;
using Microsoft.AspNetCore.Http;
using Sifc.AccountSvc.Application.IntegrationEvents.Events;
using Sifc.AccountSvc.Application.IntegrationEvents.Events.Members;
using Sifc.AccountSvc.Domain.CommuneAggregate;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.AccountSvc.Domain.MembersAggregate;
using Sifc.AccountSvc.Domain.RoleAggregate;
using Sifc.AlfrescoSvc;
using Sifc.KeyCloakSvc.Services;

namespace Sifc.AccountSvc.Application.Features.Members.CreateMember;

public record CreateMemberFichier(
    IFormFile File,
    string TypeFichierPersonnePhysique);

public record CreateMemberAccount(
    Guid PartiePrenantId,
    HashSet<Guid> RoleIds,
    HashSet<Guid>? ObjectIds,
    string Email);

/// <summary>
/// Commande pour créer un nouvel member.
/// </summary>
/// <param name="PhoneNumber">Le numéro de téléphone de l'member.</param>
/// <param name="Email">L'email de l'member.</param>
/// <param name="Nom">Le nom de l'member.</param>
/// <param name="Prenom">Le prénom de l'member.</param>
/// <param name="MemberRole">Le memberRole de l'member.</param>
/// <param name="CommuneId">L'ID de la commune.</param>
public record CreateMemberCommand(
    string PhoneNumber,
    string Email,
    string Nom,
    string Prenom,
    string Sexe,
    string NumeroIdentification,
    string TypeIdentification,
    DateTimeOffset? DateNaissance,
    List<CreateMemberFichier> Fichiers,
    List<CreateMemberAccount> MemberAccounts
    ) : ICommand<Guid>;

/// <summary>
/// Gestionnaire pour créer un nouvel member.
/// </summary>
internal class CreateMemberCommandHandler(
    IMemberRepository memberRepository,
    ICommuneRepository communeRepository,
    IKeycloakService keycloakService,
    IMemberCounter memberCounter,
    ITopicProducer<MemberCreatedEvent> topicProducer,
    IAlfrescoService alfrescoService,
    IRoleRepository roleRepository) : IRequestHandler<CreateMemberCommand, Guid>
{
    /// <summary>
    /// Gère la création d'un nouvel member.
    /// </summary>
    /// <param name="request">La demande de commande.</param>
    /// <param name="cancellationToken">Le jeton d'annulation.</param>
    /// <returns>L'ID de member créé.</returns>
    /// <exception cref="NotFoundException">Lancée lorsque la commune n'est pas trouvée.</exception>
    /// <exception cref="Exception">Lancée lorsqu'il y a une erreur lors de la création de l'utilisateur dans Keycloak.</exception>
    public async Task<Guid> Handle(CreateMemberCommand request, CancellationToken cancellationToken)
    {
        string username = request.Email;

        var aggentsCommunal = Member.CreateNew(
                request.PhoneNumber,
                request.Nom,
                request.Prenom,
                username,
                request.Email,
                request.NumeroIdentification,
                TypeIdentificationMember.From(request.TypeIdentification),
                Sexe.From(request.Sexe),
                request.DateNaissance?.ToUniversalTime(),
                memberCounter);

        string? nodeId = null;
        var uploadedFiles = new List<string>();

        try
        {
            nodeId = await alfrescoService.CreateMemberFolderAsync(aggentsCommunal.NumeroIdentification + DateTimeOffset.UtcNow.Second)
                     ?? throw new Exception("Folder creation failed.");

            aggentsCommunal.SetNodeId(nodeId);

            // Handle file uploads
            if (request.Fichiers != null)
            {
                foreach (var file in request.Fichiers)
                {
                    var responseContent = await alfrescoService.UploadFileAsync(nodeId, file.File);
                    uploadedFiles.Add(responseContent);
                    var memberFichier = MemberFichier.CreateNew(
                        file.File.FileName,
                        responseContent,
                        TypeFichierMember.From(file.TypeFichierPersonnePhysique),
                        aggentsCommunal.Id);
                    aggentsCommunal.AddMemberFichier(memberFichier);
                }
            }

            // Handle member accounts
            if (request.MemberAccounts != null)
            {
                foreach (var item in request.MemberAccounts)
                {
                    var account = MemberAccount.CreateNew(
                        aggentsCommunal.Id,
                        item.PartiePrenantId,
                        item.RoleIds, 
                        item.ObjectIds,
                        item.Email);
                    aggentsCommunal.AddMemberAccount(account);
                }
            }

            await memberRepository.AddAsync(aggentsCommunal, cancellationToken);

            // Collect all communes and roles from MemberAccounts
            var allCommunes = new List<Commune>();
            var locationIds = new HashSet<Guid>();
            var allRoles = new List<Role>();
            var nameOFfields = string.Empty;
            if (request.MemberAccounts != null)
            {
                foreach (var item in request.MemberAccounts)
                {
                    // Collect roles
                    foreach (var roleId in item.RoleIds)
                    {
                        var role = await roleRepository.FindByIdAsync(RoleId.FromValue(roleId), cancellationToken)
                            ?? throw new NotFoundException($"Role with ID {roleId} not found.");

                        allRoles.Add(role);

                        // Handle location scoping based on role type
                        if (role.TypedActeur != TypedActeur.Procasef)
                        {
                            // For other scoped roles (communal, local, etc.) resolve communes
                            if (item.ObjectIds != null)
                            {
                                foreach (var communId in item.ObjectIds)
                                {
                                    var commune = await communeRepository.FindByIdAsync(CommuneId.FromValue(communId), cancellationToken)
                                        ?? throw new NotFoundException($"Commune with ID {communId} not found.");

                                    if (locationIds.Add(commune.Id.Value))
                                    {
                                        allCommunes.Add(commune);
                                    }
                                }
                                nameOFfields = "communeId";
                            }
                        }
                    }
                }
            }


            var communeLibelles = allCommunes.Select(c => c.Libelle).ToArray();
            var communeIds = locationIds.ToArray();
            var roleNames = allRoles.Select(r => r.Code).ToArray();

            var isOperateurFoncier = allRoles.Any(r => r.TypedActeur == TypedActeur.OperateurFoncier);

            var result = await keycloakService.CreateUserWithEmailAsync(
                isOperateurFoncier,
                communeLibelles.Length > 0 ? communeLibelles : null, 
                communeIds.Length > 0 ? communeIds : null, 
                username,
                request.Email,
                roleNames,
                request.Prenom,
                request.Nom,
                "https://sifc-commune-web.recette.kavaa.fr/",
                nameOFfields);

            if (result.Success)
            {
                aggentsCommunal.SetKeycloakAccountId(result.UserId);
            }
            else
            {
                throw new Exception(result.Message);
            }
        }
        catch (Exception ex)
        {
            // Cleanup: Remove uploaded files from Alfresco
            if (nodeId != null)
            {
                foreach (var fileId in uploadedFiles)
                {
                    await alfrescoService.DeleteFolderAsync(fileId);
                }

                await alfrescoService.DeleteFolderAsync(nodeId);
            }

            // Optionally, log the exception
            // logger.LogError(ex, "Error occurred while creating Member");

            throw; // Re-throw the exception to propagate it
        }

        // Publier l'événement
        var listRoles = aggentsCommunal.MemberAccounts
            .SelectMany(ma => ma.RoleIds)
            .Distinct()
            .ToList();
        var rolesNames = new List<string>();

        foreach (var roleId in listRoles)
        {
            var role = await roleRepository.FindByIdAsync(RoleId.FromValue(roleId), cancellationToken);
            if (role != null)
            {
                rolesNames.Add(role.Code);
            }
        }



        var createdEvent = new MemberCreatedEvent(
            aggentsCommunal.Id.Value,
            aggentsCommunal.PhoneNumber,
            aggentsCommunal.Email,
            aggentsCommunal.Username,
            aggentsCommunal.Nom,
            aggentsCommunal.Prenom,
            aggentsCommunal.Sexe.Value,
            aggentsCommunal.NumeroIdentification,
            aggentsCommunal.TypeIdentification.Value,
            aggentsCommunal.DateNaissance,
            rolesNames.ToArray(), // Correction ici : conversion explicite en string[]
            aggentsCommunal.KeycloakAccountId,
            aggentsCommunal.NodeId,
            aggentsCommunal.Status
        );

        await topicProducer.Produce(createdEvent, cancellationToken);
        return aggentsCommunal.Id.Value;
    }
}

/// <summary>
/// Validateur pour CreateMemberCommand.
/// </summary>
public class CreateMemberCommandValidator : AbstractValidator<CreateMemberCommand>
{
    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="CreateMemberCommandValidator"/>.
    /// </summary>
    /// <param name="memberCounter">Le compteur member.</param>
    public CreateMemberCommandValidator(IMemberCounter memberCounter)
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Le numéro de téléphone est requis.")
            .Must(phoneNumber => memberCounter.CountMemberWithPhoneNumber(phoneNumber) == 0)
            .WithMessage("Le numéro de téléphone est déjà utilisé.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("L'email est requis.")
            .EmailAddress().WithMessage("L'email n'est pas valide.")
            .Must(email => memberCounter.CountMemberWithEmail(email) == 0)
            .WithMessage("L'email est déjà utilisé.");

        RuleFor(x => x.Nom)
            .NotEmpty().WithMessage("Le nom est requis.");

        RuleFor(x => x.Prenom)
            .NotEmpty().WithMessage("Le prénom est requis.");
    }
}