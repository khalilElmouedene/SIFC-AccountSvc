using MailKit;
using Sifc.AccountSvc.Application.Common;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Interfaces;
using Sifc.KeyCloakSvc.Common;
using Sifc.KeyCloakSvc.Services;

namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.CreateDemandeAccountPersonneMoralCommunal;

/// <summary>
/// Commande pour créer une demande de compte pour une personne morale communale.
/// </summary>
/// <param name="Denomination">La dénomination de la personne morale.</param>
/// <param name="NumeroIdentification">Le numéro d'identification de la personne morale.</param>
/// <param name="Email">L'email de la personne morale.</param>
public record CreateDemandeAccountPersonneMoralCommunalCommand(
    string Denomination,
    string NumeroIdentification,
    string Email,
    string TypeIdentification,
    string? Adresse

) : ICommand<Guid>;

/// <summary>
/// Gestionnaire pour créer une demande de compte pour une personne morale communale.
/// </summary>
internal class CreateDemandeAccountPersonneMoralCommunalCommandHandler(
    IDemandeCreationAccountRepository demandeCreationAccountRepository,
    IKeycloakService keycloakService, IDemandeCreationAccountCounter demandeCreationAccountCounter, MailingSvc.Services.IMailService mailService
) : IRequestHandler<CreateDemandeAccountPersonneMoralCommunalCommand, Guid>
{
    /// <summary>
    /// Gère la création d'une demande de compte pour une personne morale communale.
    /// </summary>
    /// <param name="request">La demande de commande.</param>
    /// <param name="cancellationToken">Le jeton d'annulation.</param>
    /// <returns>L'ID de la demande de compte créée.</returns>
    /// <exception cref="Exception">Lancée lorsqu'il y a une erreur lors de la création du compte.</exception>
    public async Task<Guid> Handle(CreateDemandeAccountPersonneMoralCommunalCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Vérifier si l'utilisateur existe déjà
            var userId = await keycloakService.GetUserIdAsync(request.NumeroIdentification, request.Email);
            if (userId != null)
            {
                return Guid.Parse(userId);
            }

            // Générer le code unique
            var code = CodeGenerator.GenerateUniqueCode();
            var demandeCreationAccount = DemandeCreationAccount.CreateNewWithPersonneMorale(
                 request.Denomination,
                 code,
                 TypeIdentification.From(request.TypeIdentification),
                request.NumeroIdentification,
                 request.Email,
                 request.Adresse,
                 StatusDemandeCreationAccount.Accepter,
                 demandeCreationAccountCounter);

            demandeCreationAccount.SetNode("nodeId");
            var denomination=string.Empty;
            if (demandeCreationAccount is PersonneMorale personneMorale)
            {
                denomination = personneMorale.Denomination;
            }
            var userCreationResult = await CreateKeycloakUserAsync(keycloakService, demandeCreationAccount.NumeroIdentification, demandeCreationAccount.Email, denomination, denomination);

            try
            {
                demandeCreationAccount.AccepterDemande(userCreationResult.UserId);
                await demandeCreationAccountRepository.AddAsync(demandeCreationAccount, cancellationToken);
            }
            catch (Exception dbEx)
            {
                await RollbackKeycloakUserAsync(keycloakService, userCreationResult.UserId);
                throw new Exception("Erreur lors de l'ajout de la demande de création de compte au dépôt.", dbEx);
            }
            // Envoyer un email de notification
            var mailHtml = $@"<!DOCTYPE html PUBLIC ""-//W3C//DTD XHTML 1.0 Transitional//EN"" ""http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"">
<html xmlns=""http://www.w3.org/1999/xhtml"" xmlns:v=""urn:schemas-microsoft-com:vml"" xmlns:o=""urn:schemas-microsoft-com:office:office"">
<head>
    <meta http-equiv=""Content-Type"" content=""text/html; charset=UTF-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <meta name=""x-apple-disable-message-reformatting"" />
    <title>Création de compte en cours de traitement</title>
    <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"" />
    <style type=""text/css"">
        #outlook a {{ padding:0; }}
        body {{ margin:0;padding:0;-webkit-text-size-adjust:100%;-ms-text-size-adjust:100%; }}
        table, td {{ border-collapse:collapse;mso-table-lspace:0pt;mso-table-rspace:0pt; }}
        img {{ border:0;height:auto;line-height:100%;outline:none;text-decoration:none;-ms-interpolation-mode:bicubic; }}
        p {{ display:block;margin:13px 0; }}

        @media only screen and (min-width:480px) {{
            .mj-column-per-100 {{ width:100% !important; max-width: 100%; }}
        }}

        @media only screen and (max-width:480px) {{
            table.full-width-mobile {{ width: 100% !important; }}
            td.full-width-mobile {{ width: auto !important; }}
        }}

        * {{ -webkit-font-smoothing: antialiased; -moz-osx-font-smoothing: grayscale; }}
    </style>
</head>
<body style=""word-spacing:normal;background-color:#F3F3F3;"">
    <div style=""background-color:#F3F3F3;padding:20px 0;"">
        <div style=""background:#ffffff;background-color:#ffffff;margin:0px auto;max-width:600px;border-radius:3px;"">
            <table align=""center"" border=""0"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""width:100%;border:1px solid #EBEBEB;"">
                <tbody>
                    <tr>
                        <td style=""direction:ltr;padding:40px;text-align:left;"">
                            <div style=""border-bottom:1px solid #000000;padding-bottom:10px;text-align:center;margin-bottom:20px;"">
                                <h1 style=""color:#933835;font-family:Arial,sans-serif;font-size:24px;font-weight:700;line-height:28px;margin:0;padding:0;"">
                                    Création de compte en cours de traitement
                                </h1>
                            </div>

                            <div style=""margin-bottom:20px;font-family:Arial,sans-serif;font-size:15px;line-height:24px;color:#141414;"">
                                <p style=""margin:0 0 15px 0;"">Bonjour,</p>
                                <p style=""margin:0 0 15px 0;"">Votre demande de création de compte (Numéro : <strong>{demandeCreationAccount.NumDemandeCreation}</strong>) est en cours de traitement.</p>
                                <p style=""margin:15px 0;"">Vous recevrez une notification par email une fois que votre demande aura été traitée.</p>
                            </div>

                            <div style=""text-align:center;margin:30px 0;"">
                                <a href=""https://sifc-portail-web.recette.kavaa.fr/auth/check-account"" 
                                   style=""background-color:#933835;border-radius:20px;color:#ffffff;display:inline-block;font-family:Arial,sans-serif;font-size:16px;font-weight:700;line-height:40px;text-align:center;text-decoration:none;width:200px;-webkit-text-size-adjust:none;"">
                                    Accéder à l'application
                                </a>
                            </div>

                            <div style=""margin-bottom:20px;font-family:Arial,sans-serif;font-size:15px;line-height:24px;color:#141414;"">
                                <p style=""margin:0 0 15px 0;"">Merci de votre patience.</p>
                            </div>

                            <div style=""border-top:1px solid #EBEBEB;padding-top:20px;margin-top:20px;"">
                                <p style=""margin:0 0 5px 0;font-family:Arial,sans-serif;font-size:15px;line-height:24px;color:#141414;"">
                                    Cordialement,
                                </p>
                                <p style=""margin:0;font-family:Arial,sans-serif;font-size:15px;line-height:24px;color:#933835;font-weight:700;"">
                                    L'équipe de support
                                </p>
                            </div>

                            <div style=""text-align:center;margin-top:30px;"">
                                <p style=""margin:0;font-family:Arial,sans-serif;font-size:22px;color:#933835;font-weight:700;text-decoration:underline;"">
                                    SIFCOM
                                </p>
                            </div>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</body>
</html>
            ";

            await mailService.SendEmailAsync(demandeCreationAccount.Email, "Création de compte en cours de traitement", mailHtml);
            return Guid.Parse(demandeCreationAccount.KeycloakAccountId);
        }
        catch (Exception ex)
        {
            throw new Exception($"Erreur lors de la création du compte: {ex.Message}", ex);
        }
    }

 

    private static async Task<UserCreationResult> CreateKeycloakUserAsync(
         IKeycloakService keycloakService,
         string userName,
         string email,
         string firstName,
         string lastName)
    {
        var result = await keycloakService.CreateUserWithEmailAsync(false, [], [],userName, email, ["Role_Public"],firstName, lastName, "https://sifc-portail-web.recette.kavaa.fr");
        if (!result.Success)
        {
            throw new Exception($"Échec de la création de l'utilisateur dans Keycloak: {result.Message}");
        }
        return result;
    }

    private static async Task RollbackKeycloakUserAsync(IKeycloakService keycloakService, string userId)
    {
        try
        {
            await keycloakService.DeleteUserAsync(userId);
        }
        catch (Exception rollbackEx)
        {
            Console.WriteLine($"Échec de la suppression de l'utilisateur Keycloak lors du rollback: {rollbackEx.Message}");
        }
    }
}

/// <summary>
/// Validateur pour CreateDemandeAccountPersonneMoralCommunalCommand.
/// </summary>
public class CreateDemandeAccountPersonneMoralCommunalCommandValidator : AbstractValidator<CreateDemandeAccountPersonneMoralCommunalCommand>
{
    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="CreateDemandeAccountPersonneMoralCommunalCommandValidator"/>.
    /// </summary>
    public CreateDemandeAccountPersonneMoralCommunalCommandValidator()
    {
     

      

        RuleFor(x => x.Denomination)
            .NotEmpty().WithMessage("La dénomination est requise.");

     

        RuleFor(x => x.NumeroIdentification)
            .NotEmpty().WithMessage("Le numéro d'identification est requis.");

       
     

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("L'email est requis.")
            .EmailAddress().WithMessage("L'email n'est pas valide.");

        RuleFor(x => x.TypeIdentification)
            .NotEmpty().WithMessage("Typ Identification est requis.");

       
    }
}
