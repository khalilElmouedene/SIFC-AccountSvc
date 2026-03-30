using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.Domain;
using Sifc.KeyCloakSvc.Services;

namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.ModifierMotPasseAccount;

/// <summary>
/// Commande pour modifier le mot de passe d'un utilisateur.
/// </summary>
/// <param name="UserId">Identifiant Keycloak de l'utilisateur.</param>
/// <param name="NewPassword">Nouveau mot de passe.</param>
public record ModifierMotPasseAccountCommande(Guid Id,string UserId, string NewPassword) : ICommand<bool>;

/// <summary>
/// Validateur pour la commande ModifierMotPasseAccountCommande.
/// </summary>
internal class ModifierMotPasseAccountCommandeValidator : AbstractValidator<ModifierMotPasseAccountCommande>
{
    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="ModifierMotPasseAccountCommandeValidator"/>.
    /// </summary>
    public ModifierMotPasseAccountCommandeValidator()
    {
        RuleFor(c => c.UserId)
            .NotNull()
            .NotEmpty()
            .WithMessage("UserId ne peut pas être nul ou vide.");

        RuleFor(c => c.NewPassword)
            .NotNull()
            .NotEmpty()
            .MinimumLength(8)
            .WithMessage("Le mot de passe doit contenir au moins 8 caractères.");
    }
}

/// <summary>
/// Gestionnaire pour traiter la commande ModifierMotPasseAccountCommande.
/// </summary>
/// <remarks>
/// Initialise une nouvelle instance de la classe <see cref="ModifierMotPasseAccountCommandeHandler"/>.
/// </remarks>
/// <param name="keycloakService">Service Keycloak pour gérer les utilisateurs.</param>
internal class ModifierMotPasseAccountCommandeHandler(IKeycloakService keycloakService, IDemandeCreationAccountRepository demandeCreationAccountRepository) : IRequestHandler<ModifierMotPasseAccountCommande, bool>
{

   

    /// <summary>
    /// Traite la commande pour modifier le mot de passe d'un utilisateur.
    /// </summary>
    /// <param name="request">Commande contenant l'identifiant de l'utilisateur et le nouveau mot de passe.</param>
    /// <param name="cancellationToken">Jeton d'annulation.</param>
    /// <returns>Un booléen indiquant si la modification a réussi.</returns>
    /// <exception cref="Exception">Lancée si la modification du mot de passe échoue.</exception>
    public async Task<bool> Handle(ModifierMotPasseAccountCommande request, CancellationToken cancellationToken)
    {

        var demande = await demandeCreationAccountRepository.FindByIdAsync(DemandeCreationAccountId.FromValue(request.Id), cancellationToken)
           ?? throw new NotFoundException($"DemandeCreationAccount with ID {request.Id} not found.");

      if(demande.KeycloakAccountId != request.UserId)
        {
            throw new InvalidOperationException("L'identifiant Keycloak de la demande ne correspond pas à l'utilisateur spécifié.");
        }

        var (success, message) = await keycloakService.UpdateUserPasswordAsync(request.UserId, request.NewPassword);

        if (!success)
        {
            throw new Exception($"Échec de la modification du mot de passe : {message}");
        }

        return true;
    }
}
