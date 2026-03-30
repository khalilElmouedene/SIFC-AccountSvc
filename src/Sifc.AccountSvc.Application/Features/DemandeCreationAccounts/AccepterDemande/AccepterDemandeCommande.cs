using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.KeyCloakSvc.Services;

namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.AccepterDemande;

/// <summary>
/// Commande pour accepter une demande de création de compte.
/// </summary>
/// <param name="DemandeCreationAccountId">Identifiant de la demande de création de compte.</param>
public record AccepterDemandeCommande(Guid DemandeCreationAccountId) : ICommand<Guid>;

/// <summary>
/// Validateur pour la commande AccepterDemandeCommande.
/// </summary>
internal class AccepterDemandeCommandeValidator : AbstractValidator<AccepterDemandeCommande>
{
    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="AccepterDemandeCommandeValidator"/>.
    /// </summary>
    public AccepterDemandeCommandeValidator()
    {
        RuleFor(c => c.DemandeCreationAccountId)
            .NotNull()
            .NotEmpty()
            .WithMessage("DemandeCreationAccountId cannot be null or empty.");
    }

}

/// <summary>
/// Gestionnaire pour traiter la commande AccepterDemandeCommande.
/// </summary>
/// <remarks>
/// Initialise une nouvelle instance de la classe <see cref="AccepterDemandeCommandeHandler"/>.
/// </remarks>
/// <param name="demandeCreationAccountRepository">Référentiel de demandes de création de compte.</param>
internal class AccepterDemandeCommandeHandler(IDemandeCreationAccountRepository demandeCreationAccountRepository, IKeycloakService keycloakService) : IRequestHandler<AccepterDemandeCommande, Guid>
{

    /// <summary>
    /// Traite la commande pour accepter une demande de création de compte.
    /// </summary>
    /// <param name="request">Commande contenant l'identifiant de la demande de création de compte.</param>
    /// <param name="cancellationToken">Jeton d'annulation.</param>
    /// <returns>Un <see cref="Guid"/> représentant l'identifiant de la demande de création de compte acceptée.</returns>
    /// <exception cref="NotFoundException">Lancée si la demande de création de compte n'est pas trouvée.</exception>
    /// <exception cref="InvalidOperationException">Lancée si la demande de création de compte est déjà acceptée ou refusée.</exception>
    public async Task<Guid> Handle(AccepterDemandeCommande request, CancellationToken cancellationToken)
    {
        var demandeCreationAccountId = DemandeCreationAccountId.FromValue(request.DemandeCreationAccountId);
        var demandeCreationAccount = await demandeCreationAccountRepository.FindByIdAsync(demandeCreationAccountId, cancellationToken);

        if (demandeCreationAccount == null)
        {
            throw new NotFoundException(nameof(DemandeCreationAccount), request.DemandeCreationAccountId);
        }

        if (demandeCreationAccount.Status != StatusDemandeCreationAccount.Enattente)
        {
            throw new InvalidOperationException("La demande de création de compte est déjà acceptée ou refusée.");
        }


        // Créer l'utilisateur dans Keycloak

        var userName = string.Empty;
        string firstName = string.Empty;
        string lastName = string.Empty;
        if (demandeCreationAccount is PersonneMorale personneMorale)
        {
            userName = personneMorale.NumeroIdentification;
            firstName = personneMorale.Denomination;
        }
        else if (demandeCreationAccount is PersonnePhysique personnePhysique)
        {
            userName = personnePhysique.NumeroIdentification;
            firstName = personnePhysique.Prenom;
            lastName = personnePhysique.Nom;
        }
        else
        {
            throw new InvalidOperationException("Unknown type of DemandeCreationAccount.");
        }
         
        var userCreationResult = await keycloakService.CreateUserWithEmailAsync(
            false,
            [], // Commune libelle is not used in this context
            [],
            userName,
            demandeCreationAccount.Email,
            ["Role_Public"],
            firstName,
            lastName,
            "https://sifc-portail-web.recette.kavaa.fr"
        );


        if (!userCreationResult.Success)
        {
            throw new Exception($"Failed to create user in Keycloak: {userCreationResult.Message}");
        }

        demandeCreationAccount.AccepterDemande(userCreationResult.UserId);

        return demandeCreationAccount.Id.Value;
    }
}
