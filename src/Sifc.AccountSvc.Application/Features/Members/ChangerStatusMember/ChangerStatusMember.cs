using Sifc.AccountSvc.Domain.MembersAggregate;
using Sifc.KeyCloakSvc.Services;

namespace Sifc.AccountSvc.Application.Features.Members.ChangerStatusMember;
/// <summary>
/// Commande pour changer le statut d'un agent communal.
/// </summary>
/// <param name="Id">Identifiant de l'agent communal.</param>
public record ChangerStatusMember(Guid Id) : ICommand;

/// <summary>
/// Gestionnaire pour la commande <see cref="ChangerStatusMember"/>.
/// </summary>
/// <param name="memberRepository">Le dépôt des agents communaux.</param>
/// <param name="keycloakService">Le service Keycloak pour la gestion des utilisateurs.</param>
internal class ChangerStatusMemberHandler(
    IMemberRepository memberRepository,
    IKeycloakService keycloakService
) : IRequestHandler<ChangerStatusMember>
{
    /// <summary>
    /// Gère la commande pour changer le statut d'un agent communal.
    /// </summary>
    /// <param name="request">La commande de changement de statut.</param>
    /// <param name="cancellationToken">Le token d'annulation.</param>
    /// <returns>Une tâche représentant l'opération asynchrone.</returns>
    /// <exception cref="NotFoundException">Lancé si l'agent communal n'est pas trouvé.</exception>
    public async Task Handle(ChangerStatusMember request, CancellationToken cancellationToken)
    {
        // Trouver l'agent communal par ID
        var member = await memberRepository.FindByIdAsync(MemberId.FromValue(request.Id), cancellationToken)
                             ?? throw new NotFoundException(nameof(Member), request.Id);

        // Changer le statut de l'agent communal
        member.ChangeStatus();

        // Mettre à jour le statut de l'utilisateur dans Keycloak si l'ID de compte Keycloak existe
        await keycloakService.UpdateUserStatusAsync(member.KeycloakAccountId, member.Email, member.Status);

    }
}
