using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.CreateDemandeAccountPersonnePhysique;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.AlfrescoSvc;

namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.UpdateDemandeAccountPersonneMorale;

/// <summary>
/// Commande pour mettre à jour les informations d'une demande de création de compte pour une personne morale.
/// </summary>
/// <param name="Id">Identifiant de la demande.</param>
/// <param name="Denomination">Dénomination de la personne morale.</param>
/// <param name="Files">Liste des fichiers à télécharger.</param>
public record UpdateDemandeAccountPersonneMoraleCommande(
    Guid Id,
    string? Adresse,
    List<CreateFiles> Files) : ICommand;

/// <summary>
/// Validateur pour la commande UpdateDemandeAccountPersonneMoraleCommande.
/// </summary>
public class UpdateDemandeAccountPersonneMoraleCommandeValidator : AbstractValidator<UpdateDemandeAccountPersonneMoraleCommande>
{
    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="UpdateDemandeAccountPersonneMoraleCommandeValidator"/>.
    /// </summary>
    public UpdateDemandeAccountPersonneMoraleCommandeValidator()
    {
       
      
    }
}

/// <summary>
/// Gestionnaire pour la commande UpdateDemandeAccountPersonneMoraleCommande.
/// </summary>
internal class UpdateDemandeAccountPersonneMoraleCommandeHandler : IRequestHandler<UpdateDemandeAccountPersonneMoraleCommande>
{
    private readonly IDemandeCreationAccountRepository _repository;
    private readonly IAlfrescoService _alfrescoService;

    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="UpdateDemandeAccountPersonneMoraleCommandeHandler"/>.
    /// </summary>
    /// <param name="repository">Le dépôt de demande de création de compte.</param>
    /// <param name="alfrescoService">Le service Alfresco pour la gestion des fichiers.</param>
    public UpdateDemandeAccountPersonneMoraleCommandeHandler(IDemandeCreationAccountRepository repository, IAlfrescoService alfrescoService)
    {
        _repository = repository;
        _alfrescoService = alfrescoService;
    }

    /// <summary>
    /// Gère la commande pour mettre à jour les informations d'une demande de création de compte pour une personne morale.
    /// </summary>
    /// <param name="request">La commande de mise à jour.</param>
    /// <param name="cancellationToken">Le jeton d'annulation.</param>
    /// <returns>Unité de résultat.</returns>
    /// <exception cref="NotFoundException">Lancée si la demande n'est pas trouvée.</exception>
    public async Task Handle(UpdateDemandeAccountPersonneMoraleCommande request, CancellationToken cancellationToken)
    {
        var demande = await _repository.FindByIdAsync(DemandeCreationAccountId.FromValue(request.Id), cancellationToken)
            ?? throw new NotFoundException($"DemandeCreationAccount with ID {request.Id} not found.");

        if (demande.Status != StatusDemandeCreationAccount.Refusée)
        {
            throw new InvalidOperationException("La demande de création de compte est déjà acceptée ou Enattente de validation.");
        }
        if (demande is PersonneMorale personneMorale)
        {
            personneMorale.EditPersonneMorale(
                request.Adresse
            );

            foreach (var fichier in personneMorale.Fichiers)
            {
                fichier.EditStatus(StatusFichier.Ancien);
            }

            if (request.Files?.Any() == true)
            {
                if (personneMorale.NodeId == null)
                {
                    throw new InvalidOperationException("NodeId cannot be null when uploading files.");
                }

             
                foreach (var file in request.Files)
                {
                    var uniqueFileName = $"{Guid.NewGuid()}_{file.File.FileName}";
                    var responseContent = await _alfrescoService.UploadFileAsync(personneMorale.NodeId, file.File);
                    personneMorale.AddFichierCin(uniqueFileName, TypeIdentification.From(file.TypeIdentification), responseContent);
                }
            }
        }
        else
        {
            throw new NotFoundException(nameof(DemandeCreationAccount), request.Id);
        }
    }
}

