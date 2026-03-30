using Sifc.AccountSvc.Application.Common;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Interfaces;
using Sifc.AccountSvc.Domain.PaysAggregate;
using Sifc.KeyCloakSvc.Services;

namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.CreateDemandeAccountPersonnePhysiqueCommunal;
/// <summary>
/// Commande pour créer une demande de compte pour une personne physique communale.
/// </summary>
/// <param name="Nom">Le nom de la personne.</param>
/// <param name="Prenom">Le prénom de la personne.</param>
/// <param name="Email">L'email de la personne.</param>
/// /// <param name="DateNaissance">La date de naissance de la personne physique.</param>
/// <param name="Sexe">Le sexe de la personne physique.</param>
public record CreateDemandeAccountPersonnePhysiqueCommunalCommand(
    string Nom,
    string Prenom,
    string NumeroIdentification,
    string TypeIdentification,
    bool Etranger,
    Guid? Nationality,
    string Email,
    DateTimeOffset DateNaissance,
    string LieuNaissance,
    string Sexe) : ICommand<Guid>;


/// <summary>
/// Validateur pour CreateDemandeAccountPersonnePhysiqueCommunalCommand.
/// </summary>
internal class CreateDemandeAccountPersonnePhysiqueCommunalCommandeValidator : AbstractValidator<CreateDemandeAccountPersonnePhysiqueCommunalCommand>
{
    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="CreateDemandeAccountPersonnePhysiqueCommunalCommandeValidator"/>.
    /// </summary>
    public CreateDemandeAccountPersonnePhysiqueCommunalCommandeValidator()
    {
        RuleFor(c => c.Nom).NotNull().NotEmpty()
            .WithMessage("Le nom ne peut pas être nul ou vide.");
        RuleFor(c => c.Prenom).NotNull().NotEmpty()
            .WithMessage("Le prénom ne peut pas être nul ou vide.");
       
        RuleFor(c => c.TypeIdentification).NotNull().NotEmpty()
            .WithMessage("Type Identification  Id ne peut pas être nulle ou vide.");
          
        RuleFor(c => c.NumeroIdentification).NotNull().NotEmpty()
            .WithMessage("Le numéro de Identification ne peut pas être nul ou vide.");
        RuleFor(c => c.Email).NotNull().NotEmpty()
            .WithMessage("L'email ne peut pas être nul ou vide.");
        RuleFor(c => c.DateNaissance).NotNull().NotEmpty()
            .WithMessage("La date de naissance ne peut pas être nulle ou vide.");
        RuleFor(c => c.LieuNaissance).NotNull().NotEmpty()
            .WithMessage("La LieuNaissance ne peut pas être nulle ou vide.");
        RuleFor(c => c.Sexe).NotNull().NotEmpty()
            .WithMessage("Le sexe ne peut pas être nul ou vide.");
    }
}

/// <summary>
/// Gestionnaire pour créer une demande de compte pour une personne physique communale.
/// </summary>
internal class CreateDemandeAccountPersonnePhysiqueCommunalCommandHandler(
    IDemandeCreationAccountRepository demandeCreationAccountRepository,
    IKeycloakService keycloakService, IDemandeCreationAccountCounter demandeCreationAccountCounter, IPaysRepository paysRepository) :
    IRequestHandler<CreateDemandeAccountPersonnePhysiqueCommunalCommand, Guid>
{
    /// <summary>
    /// Gère la création d'une demande de compte pour une personne physique communale.
    /// </summary>
    /// <param name="request">La demande de commande.</param>
    /// <param name="cancellationToken">Le jeton d'annulation.</param>
    /// <returns>L'ID de la demande de compte créée.</returns>
    /// <exception cref="Exception">Lancée lorsqu'il y a une erreur lors de la création du compte.</exception>
    public async Task<Guid> Handle(CreateDemandeAccountPersonnePhysiqueCommunalCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var dateNaissanceUtc = request.DateNaissance.ToUniversalTime();
            // Vérifier si l'utilisateur existe déjà
            var userId = await keycloakService.GetUserIdAsync(request.NumeroIdentification, request.Email);
            if (userId != null)
            {
                return Guid.Parse(userId);
            }
            PaysId? paysId = request.Nationality.HasValue ? PaysId.FromValue(request.Nationality.Value) : null;
            //if (paysId != null)
            //{
            //    var pays = await paysRepository.FindByIdAsync(paysId, cancellationToken);
            //    if (pays is null)
            //    {
            //        throw new NotFoundException("Nationality non trouvé");
            //    }
            //}

            // Générer le code unique
            var code = CodeGenerator.GenerateUniqueCode();
            var demandeCreationAccount = DemandeCreationAccount.CreateNewWithPersonnePhysique(
                request.Nom,
                request.Prenom,
                TypeIdentification.From(request.TypeIdentification),
                request.NumeroIdentification,
                request.Etranger,
                paysId,
                Sexe.From(request.Sexe),
                dateNaissanceUtc,
                request.LieuNaissance,
                code,
                request.Email,
                StatusDemandeCreationAccount.Accepter,
                demandeCreationAccountCounter);

            demandeCreationAccount.SetNode("nodeId");
            try
            {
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
                    [],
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

                await demandeCreationAccountRepository.AddAsync(demandeCreationAccount, cancellationToken);
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception("Erreur lors de l'ajout de la demande de création de compte au dépôt.", ex);
            }

            return Guid.Parse(demandeCreationAccount.KeycloakAccountId);
        }
        catch (Exception ex)
        {
            // Log the exception
            throw new Exception(ex.Message);
        }
    }
}
