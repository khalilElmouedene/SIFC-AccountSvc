using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;


namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.RefuseeDemande;

/// <summary>
/// Commande pour refuser une demande de création de compte.
/// </summary>
/// <param name="DemandeCreationAccountId">Identifiant de la demande de création de compte.</param>
/// <param name="Motif">Motif du refus de la demande de création de compte.</param>
public record RefuseeDemandeCommande(Guid DemandeCreationAccountId, string? Motif) : ICommand<Guid>;

/// <summary>
/// Validateur pour la commande RefuseeDemandeCommande.
/// </summary>
internal class RefuseeDemandeCommandeValidator : AbstractValidator<RefuseeDemandeCommande>
{
    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="RefuseeDemandeCommandeValidator"/>.
    /// </summary>
    public RefuseeDemandeCommandeValidator()
    {
        RuleFor(c => c.DemandeCreationAccountId)
            .NotNull()
            .NotEmpty()
            .WithMessage("DemandeCreationAccountId cannot be null or empty.");
    }
}

/// <summary>
/// Gestionnaire pour traiter la commande RefuseeDemandeCommande.
/// </summary>
/// <remarks>
/// Initialise une nouvelle instance de la classe <see cref="RefuseeDemandeCommandeHandler"/>.
/// </remarks>
/// <param name="demandeCreationAccountRepository">Référentiel de demandes de création de compte.</param>
internal class RefuseeDemandeCommandeHandler(IDemandeCreationAccountRepository demandeCreationAccountRepository, MailingSvc.Services.IMailService  mailService) : IRequestHandler<RefuseeDemandeCommande, Guid>
{

    /// <summary>
    /// Traite la commande pour refuser une demande de création de compte.
    /// </summary>
    /// <param name="request">Commande contenant l'identifiant de la demande de création de compte et le motif du refus.</param>
    /// <param name="cancellationToken">Jeton d'annulation.</param>
    /// <returns>Un <see cref="Guid"/> représentant l'identifiant de la demande de création de compte refusée.</returns>
    /// <exception cref="NotFoundException">Lancée si la demande de création de compte n'est pas trouvée.</exception>
    /// <exception cref="InvalidOperationException">Lancée si la demande de création de compte est déjà acceptée ou refusée.</exception>
    public async Task<Guid> Handle(RefuseeDemandeCommande request, CancellationToken cancellationToken)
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

        demandeCreationAccount.RefuseeDemande(request.Motif);

        var mailHtml = $@"<!DOCTYPE html PUBLIC ""-//W3C//DTD XHTML 1.0 Transitional//EN"" ""http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"">
<html xmlns=""http://www.w3.org/1999/xhtml"" xmlns:v=""urn:schemas-microsoft-com:vml"" xmlns:o=""urn:schemas-microsoft-com:office:office"">
<head>
    <!--[if gte mso 9]>
    <xml>
        <o:OfficeDocumentSettings>
            <o:AllowPNG/>
            <o:PixelsPerInch>96</o:PixelsPerInch>
        </o:OfficeDocumentSettings>
    </xml>
    <![endif]-->
    <meta http-equiv=""Content-Type"" content=""text/html; charset=UTF-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <meta name=""x-apple-disable-message-reformatting"" />
    <title>Refus de la demande de création de compte</title>
    <!--[if !mso]><!-->
    <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"" />
    <!--<![endif]-->
    <style type=""text/css"">
        /* Compatibility resets */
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
        <!--[if mso | IE]>
        <table align=""center"" border=""0"" cellpadding=""0"" cellspacing=""0"" class="""" style=""width:600px;"">
        <tr><td style=""line-height:0px;font-size:0px;mso-line-height-rule:exactly;"">
        <![endif]-->
        <div style=""background:#ffffff;background-color:#ffffff;margin:0px auto;max-width:600px;border-radius:3px;"">
            <table align=""center"" border=""0"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""width:100%;border:1px solid #EBEBEB;"">
                <tbody>
                    <tr>
                        <td style=""direction:ltr;padding:40px;text-align:left;"">
                            <!-- Header -->
                            <div style=""border-bottom:1px solid #000000;padding-bottom:10px;text-align:center;margin-bottom:20px;"">
                                <h1 style=""color:#933835;font-family:Arial,sans-serif;font-size:24px;font-weight:700;line-height:28px;margin:0;padding:0;"">
                                    Refus de la demande de création de compte
                                </h1>
                            </div>

                            <!-- Content -->
                            <div style=""margin-bottom:20px;font-family:Arial,sans-serif;font-size:15px;line-height:24px;color:#141414;"">
                                <p style=""margin:0 0 15px 0;"">Bonjour,</p>
                                <p style=""margin:0 0 15px 0;"">Votre demande de création de compte (Numéro : <strong>{demandeCreationAccount.NumDemandeCreation}</strong>) a été refusée pour le motif suivant :</p>
                                <div style=""margin:15px 0;padding:15px;background-color:#f5f5f5;border-left:4px solid #933835;font-style:italic;"">
                                    {request.Motif}
                                </div>
                                <p style=""margin:15px 0;"">Pour modifier vos informations, veuillez vous rendre sur notre plateforme en cliquant sur le bouton ci-dessous :</p>
                            </div>

                            <!-- Button -->
                            <div style=""text-align:center;margin:30px 0;"">
                                <!--[if mso]>
                                <v:roundrect xmlns:v=""urn:schemas-microsoft-com:vml"" xmlns:w=""urn:schemas-microsoft-com:office:word"" style=""height:40px;v-text-anchor:middle;width:200px;"" arcsize=""60%"" strokecolor=""#933835"" fillcolor=""#933835"">
                                <w:anchorlock/>
                                <center>
                                <![endif]-->
                                <a href=""https://sifc-portail-web.recette.kavaa.fr/auth/check-account"" 
                                   style=""background-color:#933835;border-radius:20px;color:#ffffff;display:inline-block;font-family:Arial,sans-serif;font-size:16px;font-weight:700;line-height:40px;text-align:center;text-decoration:none;width:200px;-webkit-text-size-adjust:none;"">
                                    Accéder à l'application
                                </a>
                                <!--[if mso]>
                                </center>
                                </v:roundrect>
                                <![endif]-->
                            </div>

                            <div style=""margin-bottom:20px;font-family:Arial,sans-serif;font-size:15px;line-height:24px;color:#141414;"">
                                <p style=""margin:0 0 15px 0;"">Merci de votre compréhension.</p>
                            </div>

                            <!-- Signature -->
                            <div style=""border-top:1px solid #EBEBEB;padding-top:20px;margin-top:20px;"">
                                <p style=""margin:0 0 5px 0;font-family:Arial,sans-serif;font-size:15px;line-height:24px;color:#141414;"">
                                    Cordialement,
                                </p>
                                <p style=""margin:0;font-family:Arial,sans-serif;font-size:15px;line-height:24px;color:#933835;font-weight:700;"">
                                    L'équipe de support
                                </p>
                            </div>

                            <!-- Logo -->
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
        <!--[if mso | IE]>
        </td></tr></table>
        <![endif]-->
    </div>
</body>
</html>";

        await mailService.SendEmailAsync(demandeCreationAccount.Email, "Refus de la demande de création de compte", mailHtml);
        return demandeCreationAccount.Id.Value;
    }
}
