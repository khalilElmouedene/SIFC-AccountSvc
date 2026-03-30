using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.CreateDemandeAccountPersonnePhysique;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.AlfrescoSvc;

namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.UpdateDemandeAccountPersonnePhysique;

/// <summary>
/// Commande pour mettre à jour les informations d'une demande de création de compte pour une personne physique.
/// </summary>
/// <param name="Id">Identifiant de la demande.</param>
/// <param name="Nom">Nom de la personne physique.</param>
/// <param name="Prenom">Prénom de la personne physique.</param>
/// <param name="Files">Liste des fichiers à télécharger.</param>
public record UpdateDemandeAccountPersonnePhysiqueCommande(
    Guid Id,
    string Nom,
    string Prenom,
    List<CreateFiles> Files
) : ICommand;

/// <summary>
/// Validateur pour la commande UpdateDemandeAccountPersonnePhysiqueCommande.
/// </summary>
public class UpdateDemandeAccountPersonnePhysiqueCommandeValidator : AbstractValidator<UpdateDemandeAccountPersonnePhysiqueCommande>
{
    public UpdateDemandeAccountPersonnePhysiqueCommandeValidator()
    {
        RuleFor(c => c.Nom).NotEmpty().WithMessage("Nom cannot be null or empty.");
        RuleFor(c => c.Prenom).NotEmpty().WithMessage("Prenom cannot be null or empty.");
    }
}

/// <summary>
/// Gestionnaire pour la commande UpdateDemandeAccountPersonnePhysiqueCommande.
/// </summary>
internal class UpdateDemandeAccountPersonnePhysiqueCommandeHandler : IRequestHandler<UpdateDemandeAccountPersonnePhysiqueCommande>
{
    private readonly IDemandeCreationAccountRepository _repository;
    private readonly IAlfrescoService _alfrescoService;

    public UpdateDemandeAccountPersonnePhysiqueCommandeHandler(IDemandeCreationAccountRepository repository, IAlfrescoService alfrescoService)
    {
        _repository = repository;
        _alfrescoService = alfrescoService;
    }

    public async Task Handle(UpdateDemandeAccountPersonnePhysiqueCommande request, CancellationToken cancellationToken)
    {
        var demande = await _repository.FindByIdAsync(DemandeCreationAccountId.FromValue(request.Id), cancellationToken)
            ?? throw new NotFoundException($"DemandeCreationAccount with ID {request.Id} not found.");

        if (demande.Status != StatusDemandeCreationAccount.Refusée)
        {
            throw new InvalidOperationException("La demande de création de compte est déjà acceptée ou Enattente de validation.");
        }

        if (demande is PersonnePhysique personnePhysique)
        {
            personnePhysique.EditPersonnePhysique(
                request.Nom,
                request.Prenom
                );

            foreach (var fichier in personnePhysique.Fichiers)
            {
                fichier.EditStatus(StatusFichier.Ancien);
            }

            if (request.Files?.Any() == true)
            {
                if (personnePhysique.NodeId == null)
                {
                    throw new InvalidOperationException("NodeId cannot be null when uploading files.");
                }


                foreach (var file in request.Files)
                {
                    var uniqueFileName = $"{Guid.NewGuid()}_{file.File.FileName}";
                    var responseContent = await _alfrescoService.UploadFileAsync(personnePhysique.NodeId, file.File);
                    personnePhysique.AddFichierCin(uniqueFileName, TypeIdentification.From(file.TypeIdentification), responseContent);
                }
            }
        }
        else
        {
            throw new NotFoundException(nameof(DemandeCreationAccount), request.Id);
        }
    }
}
