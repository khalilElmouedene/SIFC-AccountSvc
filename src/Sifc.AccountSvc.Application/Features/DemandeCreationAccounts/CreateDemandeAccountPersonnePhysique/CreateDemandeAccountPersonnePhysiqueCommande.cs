using Microsoft.AspNetCore.Http;
using Sifc.AccountSvc.Application.Common;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.CreateDemandeAccountPersonneMorale;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Interfaces;
using Sifc.AccountSvc.Domain.PaysAggregate;
using Sifc.AlfrescoSvc;
using Sifc.KeyCloakSvc.Services;

namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.CreateDemandeAccountPersonnePhysique;
public record CreateFiles(
    string TypeIdentification,
    IFormFile File);
/// <summary>
/// Commande pour créer une demande de compte pour une personne physique.
/// </summary>
/// <param name="Nom">Le nom de la personne physique.</param>
/// <param name="Prenom">Le prénom de la personne physique.</param>
/// <param name="DateNaissance">La date de naissance de la personne physique.</param>
/// <param name="Sexe">Le sexe de la personne physique.</param>
/// <param name="Email">L'email de la personne physique.</param>
/// <param name="Files">La liste des fichiers à télécharger.</param>
public record CreateDemandeAccountPersonnePhysiqueCommande(
    string Nom,
    string Prenom,
    string NumeroIdentification,
    string TypeIdentification,
    Guid? Nationality,
    bool Etranger,
    string Email,
    DateTimeOffset DateNaissance,
    string LieuNaissance,
    string Sexe,
    List<CreateFiles> Files) : ICommand<CreateDemandeAccountResultDto>;


internal class CreateDemandeAccountPersonnePhysiqueCommandeValidator : AbstractValidator<CreateDemandeAccountPersonnePhysiqueCommande>
{
    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="CreateDemandeAccountPersonnePhysiqueCommandeValidator"/>.
    /// </summary>
    public CreateDemandeAccountPersonnePhysiqueCommandeValidator()
    {

        RuleFor(c => c.Nom).NotNull().NotEmpty()
            .WithMessage("Le nom ne peut pas être nul ou vide.");
        RuleFor(c => c.Prenom).NotNull().NotEmpty()
            .WithMessage("Le prénom ne peut pas être nul ou vide.");
        RuleFor(c => c.NumeroIdentification).NotNull().NotEmpty()
            .WithMessage("Le numéro d'identification ne peut pas être nul ou vide.");
        RuleFor(c => c.TypeIdentification).NotNull().NotEmpty()
            .WithMessage("Type Identification   ne peut pas être nulle ou vide.");
        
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
/// Gestionnaire pour la commande CreateDemandeAccountPersonnePhysique.
/// </summary>
internal class CreateDemandeAccountPersonnePhysiqueCommandeHandler(IDemandeCreationAccountRepository demandeCreationAccountRepository, IAlfrescoService alfrescoService, IKeycloakService keycloakService, IDemandeCreationAccountCounter demandeCreationAccountCounter, IPaysRepository paysRepository, MailingSvc.Services.IMailService mailService) : IRequestHandler<CreateDemandeAccountPersonnePhysiqueCommande, CreateDemandeAccountResultDto>
{



    /// <summary>
    /// Traite la commande CreateDemandeAccountPersonnePhysique.
    /// </summary>
    /// <param name="request">La commande CreateDemandeAccountPersonnePhysique.</param>
    /// <param name="cancellationToken">Le token d'annulation.</param>
    /// <returns>L'identifiant de la demande de création de compte.</returns>
    public async Task<CreateDemandeAccountResultDto> Handle(CreateDemandeAccountPersonnePhysiqueCommande request, CancellationToken cancellationToken)
    {
        try
        {
            // Vérifier si l'utilisateur existe déjà
            var (exists, type) = await keycloakService.CheckUserExistsAsync(request.NumeroIdentification, request.Email);
            if (exists)
            {
                throw new Exception($"Un utilisateur avec le même {type} existe déjà.");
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
             
                // Generate the unique code
                var code = CodeGenerator.GenerateUniqueCode();
            var demandeCreationAccount = DemandeCreationAccount.CreateNewWithPersonnePhysique(
                request.Nom,
                request.Prenom,
            TypeIdentification.From(request.TypeIdentification),
               request.NumeroIdentification,
               request.Etranger,
             paysId,
               Sexe.From(request.Sexe),
               request.DateNaissance,
               request.LieuNaissance,
                code,
                request.Email,
                StatusDemandeCreationAccount.Enattente,
                demandeCreationAccountCounter);

            var nodeId = await alfrescoService.CreateDemandeFolderAsync(demandeCreationAccount.NumDemandeCreation);
            if (nodeId == null)
            {
                throw new Exception("La création du dossier a échoué.");
            }

            // Upload files to the created folder
            if (request.Files != null && request.Files.Any())
            {
                foreach (var file in request.Files)
                {
                    var uniqueFileName = $"{Guid.NewGuid()}_{file.File.FileName}";
                    var responseContent = await alfrescoService.UploadFileAsync(nodeId, file.File);
                    demandeCreationAccount.AddFichierCin(uniqueFileName,  TypeIdentification.From(file.TypeIdentification), responseContent);
                }
                demandeCreationAccount.SetNode(nodeId);


            }

            try
            {
                await demandeCreationAccountRepository.AddAsync(demandeCreationAccount, cancellationToken);

            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception("Erreur lors de l'ajout de la demande de création de compte au dépôt.", ex);
            }
            // Envoyer un email de notification
            var mailHtml = $@"<!DOCTYPE html PUBLIC ""-//W3C//DTD XHTML 1.0 Transitional//EN"" ""http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"">
<html xmlns=""http://www.w3.org/1999/xhtml"" xmlns:v=""urn:schemas-microsoft-com:vml"" xmlns:o=""urn:schemas-microsoft-com:office:office"">
<head>
    <meta http-equiv=""Content-Type"" content=""text/html; charset=UTF-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <meta name=""x-apple-disable-message-reformatting"" />
    <title>Ouverture de compte en cours de traitement</title>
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
                                    Ouverture de compte en cours de traitement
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
</html>";

            await mailService.SendEmailAsync(demandeCreationAccount.Email, "Ouverture de compte en cours de traitement", mailHtml);
            return new CreateDemandeAccountResultDto
            {
                Id = demandeCreationAccount.Id.Value,
                NumDemandeCreation = demandeCreationAccount.NumDemandeCreation
            };
        }
        catch (Exception ex)
        {
            // Log the exception
            throw new Exception(ex.Message);
        }
    }
}
