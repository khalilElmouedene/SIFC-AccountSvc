using Sifc.AccountSvc.Application.IntegrationEvents.Events.Members;
using Sifc.AccountSvc.Domain.CommuneAggregate;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.AccountSvc.Domain.MembersAggregate;
using Sifc.AccountSvc.Domain.RoleAggregate;
using Sifc.KeyCloakSvc.Services;

namespace Sifc.AccountSvc.Application.Features.Members.UpdateMember;

public record UpdateMemberAccount(
    Guid PartiePrenantId,
    HashSet<Guid> RoleIds,
    HashSet<Guid>? ObjectIds,
    string Email);

/// <summary>
/// Commande pour mettre à jour un member existant.
/// </summary>
/// <param name="Id">L'ID du member à mettre à jour.</param>
/// <param name="PhoneNumber">Le numéro de téléphone de l'member.</param>
/// <param name="Email">L'email de l'member.</param>
/// <param name="Nom">Le nom de l'member.</param>
/// <param name="Prenom">Le prénom de l'member.</param>
/// <param name="Sexe">Le sexe de l'member.</param>
/// <param name="NumeroIdentification">Le numéro d'identification de l'member.</param>
/// <param name="TypeIdentification">Le type d'identification de l'member.</param>
/// <param name="DateNaissance">La date de naissance de l'member.</param>
/// <param name="MemberAccounts">Les comptes membres associés.</param>
public record UpdateMemberCommand(
    Guid Id,
    string PhoneNumber,
    string Email,
    string Nom,
    string Prenom,
    string Sexe,
    string NumeroIdentification,
    string TypeIdentification,
    DateTimeOffset? DateNaissance,
    List<UpdateMemberAccount> MemberAccounts
    ) : ICommand;

/// <summary>
/// Gestionnaire pour mettre à jour un member existant.
/// </summary>
internal class UpdateMemberCommandHandler(
    IMemberRepository memberRepository,
    ICommuneRepository communeRepository,
    IKeycloakService keycloakService,
    IRoleRepository roleRepository,
       ITopicProducer<MemberUpdatedEvent> topicProducer) : IRequestHandler<UpdateMemberCommand>
{
    /// <summary>
    /// Gère la mise à jour d'un member existant.
    /// </summary>
    /// <param name="request">La demande de commande.</param>
    /// <param name="cancellationToken">Le jeton d'annulation.</param>
    /// <exception cref="NotFoundException">Lancée lorsque le member n'est pas trouvé.</exception>
    /// <exception cref="Exception">Lancée lorsqu'il y a une erreur lors de la mise à jour de l'utilisateur dans Keycloak.</exception>
    public async Task Handle(UpdateMemberCommand request, CancellationToken cancellationToken)
    {
        // Find the existing member
        var aggentsCommunal = await memberRepository.FindByIdAsync(MemberId.FromValue(request.Id), cancellationToken)
            ?? throw new NotFoundException(nameof(Member), request.Id);

        // Update member basic information
        aggentsCommunal.Edit(
            request.Nom,
            request.Prenom,
            request.Email, // Using email as username
            request.NumeroIdentification,
            TypeIdentificationMember.From(request.TypeIdentification),
            Sexe.From(request.Sexe),
            request.DateNaissance?.ToUniversalTime());

        // Remove all existing member accounts before adding new ones
        var existingAccounts = aggentsCommunal.MemberAccounts.ToList();
        foreach (var existingAccount in existingAccounts)
        {
            aggentsCommunal.RemoveMemberAccount(existingAccount);
        }

        // Handle new member accounts
        if (request.MemberAccounts != null)
        {
            foreach (var item in request.MemberAccounts)
            {
                var account = MemberAccount.CreateNew(aggentsCommunal.Id, item.PartiePrenantId, item.RoleIds, item.ObjectIds, item.Email);
                aggentsCommunal.AddMemberAccount(account);
            }
        }

        // Collect all communes and roles from new MemberAccounts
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

                    if (role.TypedActeur != TypedActeur.Procasef)
                    {
                        // For other scoped roles (communal, local, etc.) resolve communes
                        if (item.ObjectIds != null)
                        {
                            foreach (var communId in item.ObjectIds)
                            {
                                var commune = await communeRepository.FindByIdAsync(CommuneId.FromValue(communId))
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

        // Update user in Keycloak
        if (!string.IsNullOrWhiteSpace(aggentsCommunal.KeycloakAccountId))
        {
            var result = await keycloakService.UpdateUserWithEmailAsync(
                aggentsCommunal.KeycloakAccountId,
                communeLibelles.Length > 0 ? communeLibelles : null,
                communeIds.Length > 0 ? communeIds : null,
                request.Email, // username
                request.Email,
                roleNames,
                request.Prenom,
                request.Nom,
                string.IsNullOrWhiteSpace(nameOFfields) ? "communeId" : nameOFfields);

            if (!result.success)
            {
                throw new Exception(result.message);
            }
        }

        // Save the updated member
        var addedEvent = new MemberUpdatedEvent(aggentsCommunal.Id.Value,
            aggentsCommunal.PhoneNumber,
            aggentsCommunal.Email,
            aggentsCommunal.Nom,
            aggentsCommunal.Prenom,
            aggentsCommunal.Sexe.Value,
            aggentsCommunal.NumeroIdentification,
            aggentsCommunal.TypeIdentification.Value,
            aggentsCommunal.DateNaissance,
            allRoles.Select(r => r.Code).ToArray(),
            aggentsCommunal.KeycloakAccountId,
            aggentsCommunal.NodeId,
            aggentsCommunal.Status
            );
        await topicProducer.Produce(addedEvent, cancellationToken);
    }
}

/// <summary>
/// Validateur pour UpdateMemberCommand.
/// </summary>
public class UpdateMemberCommandValidator : AbstractValidator<UpdateMemberCommand>
{
    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="UpdateMemberCommandValidator"/>.
    /// </summary>
    /// <param name="memberRepository">Le repository member.</param>
    public UpdateMemberCommandValidator(IMemberRepository memberRepository)
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("L'ID du member est requis.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Le numéro de téléphone est requis.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("L'email est requis.")
            .EmailAddress().WithMessage("L'email n'est pas valide.");

        RuleFor(x => x.Nom)
            .NotEmpty().WithMessage("Le nom est requis.");

        RuleFor(x => x.Prenom)
            .NotEmpty().WithMessage("Le prénom est requis.");

        // Optional: Add validation to ensure the member exists
        RuleFor(x => x.Id)
            .MustAsync(async (id, cancellationToken) =>
            {
                var member = await memberRepository.FindByIdAsync(MemberId.FromValue(id), cancellationToken);
                return member != null;
            })
            .WithMessage("Le member spécifié n'existe pas.");
    }
}