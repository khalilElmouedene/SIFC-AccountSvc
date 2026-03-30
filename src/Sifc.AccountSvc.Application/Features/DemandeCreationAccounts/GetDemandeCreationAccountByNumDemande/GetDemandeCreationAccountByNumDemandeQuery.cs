using Dapper;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetAllDemandeCreationAccounts;

namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetDemandeCreationAccountByNumDemande;

/// <summary>
/// Requête pour obtenir une demande de création de compte par son numéro de demande.
/// </summary>
/// <param name="NumDemandeCreation">Numéro de la demande de création de compte.</param>
public record GetDemandeCreationAccountByNumDemandeQuery(string NumDemandeCreation) : IQuery<DemandeCreationAccountDto>;

/// <summary>
/// Gestionnaire pour traiter la requête GetDemandeCreationAccountByNumDemandeQuery.
/// </summary>
internal class GetDemandeCreationAccountByNumDemandeQueryHandler : IRequestHandler<GetDemandeCreationAccountByNumDemandeQuery, DemandeCreationAccountDto>
{
    private readonly ISqlConnectionFactory _sqlConnectionFactory;

    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="GetDemandeCreationAccountByNumDemandeQueryHandler"/>.
    /// </summary>
    /// <param name="sqlConnectionFactory">Fabrique de connexion SQL.</param>
    public GetDemandeCreationAccountByNumDemandeQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    {
        _sqlConnectionFactory = sqlConnectionFactory;
    }

    /// <summary>
    /// Traite la requête pour obtenir une demande de création de compte par son numéro de demande.
    /// </summary>
    /// <param name="request">Requête contenant le numéro de la demande de création de compte.</param>
    /// <param name="cancellationToken">Jeton d'annulation.</param>
    /// <returns>Un objet <see cref="DemandeCreationAccountDto"/> représentant la demande de création de compte.</returns>
    /// <exception cref="NotFoundException">Lancée si la demande de création de compte n'est pas trouvée.</exception>
    public async Task<DemandeCreationAccountDto> Handle(GetDemandeCreationAccountByNumDemandeQuery request, CancellationToken cancellationToken)
    {
        const string sql = $@"
        SELECT 
            dca.""Id"" AS ""{nameof(DemandeCreationAccountDto.Id)}"",
            dca.""KeycloakAccountId"" AS ""{nameof(DemandeCreationAccountDto.KeycloakAccountId)}"",
            dca.""PaysId"" AS ""{nameof(DemandeCreationAccountDto.NationalityId)}"",
            P.""Nationalite"" AS ""{nameof(DemandeCreationAccountDto.NationalityLibelle)}"",
            dca.""Email"" AS ""{nameof(DemandeCreationAccountDto.Email)}"",
            dca.""DateNaissance"" AS ""{nameof(DemandeCreationAccountDto.DateNaissance)}"",
            dca.""Sexe"" AS ""{nameof(DemandeCreationAccountDto.Sexe)}"",
            dca.""LieuNaissance"" AS ""{nameof(DemandeCreationAccountDto.LieuNaissance)}"",
            dca.""NodeId"" AS ""{nameof(DemandeCreationAccountDto.NodeId)}"",
            dca.""NumDemandeCreation"" AS ""{nameof(DemandeCreationAccountDto.NumDemandeCreation)}"",
            dca.""Status"" AS ""{nameof(DemandeCreationAccountDto.Status)}"",
            dca.""Type"" AS ""{nameof(DemandeCreationAccountDto.Type)}"",
            dca.""Created"" AS ""{nameof(DemandeCreationAccountDto.Created)}"",
            dca.""CreatedBy"" AS ""{nameof(DemandeCreationAccountDto.CreatedBy)}"",
            dca.""LastModified"" AS ""{nameof(DemandeCreationAccountDto.LastModified)}"",
            dca.""LastModifiedBy"" AS ""{nameof(DemandeCreationAccountDto.LastModifiedBy)}"",
            dca.""Etranger"" AS ""{nameof(DemandeCreationAccountDto.Etranger)}"",
            dca.""Denomination"" AS ""{nameof(DemandeCreationAccountDto.Denomination)}"",
            dca.""Adresse"" AS ""{nameof(DemandeCreationAccountDto.Adresse)}"",
            dca.""NumeroIdentification"" AS ""{nameof(DemandeCreationAccountDto.NumeroIdentification)}"",
            dca.""Typepieces"" AS ""{nameof(DemandeCreationAccountDto.Typepieces)}"",
            dca.""Nom"" AS ""{nameof(DemandeCreationAccountDto.Nom)}"",
            dca.""Prenom"" AS ""{nameof(DemandeCreationAccountDto.Prenom)}"",
            f.""Id"" AS ""{nameof(FichierDto.Id)}"",
            f.""FileName"" AS ""{nameof(FichierDto.FileName)}"",
            f.""NodeId"" AS ""{nameof(FichierDto.NodeId)}"",
            f.""Typepieces"" AS ""{nameof(FichierDto.Typepieces)}"",
            f.""DemandeCreationAccountId"" AS ""{nameof(FichierDto.DemandeCreationAccountId)}"",
            f.""Status"" AS ""{nameof(FichierDto.Status)}""
        FROM ""DemandeCreationAccounts"" dca
        LEFT JOIN ""DemandeCreationAccountFichiers"" f ON dca.""Id"" = f.""DemandeCreationAccountId""
        LEFT JOIN ""Pays"" P ON P.""Id"" = dca.""PaysId""
        WHERE dca.""NumDemandeCreation"" = @NumDemandeCreation";
        //AND dca.""Status"" IN ('Refusée', 'Enattente')";

        using var connection = _sqlConnectionFactory.GetOpenConnection();
        var demandeCreationAccount = await connection.QueryAsync<DemandeCreationAccountDto, FichierDto, DemandeCreationAccountDto>(
            sql,
            (demande, fichier) =>
            {
                demande.Fichiers ??= new List<FichierDto>();
                if (fichier != null)
                {
                    demande.Fichiers.Add(fichier);
                }
                return demande;
            },
            new { NumDemandeCreation = request.NumDemandeCreation },
            splitOn: nameof(FichierDto.Id)
        );

        var result = demandeCreationAccount.GroupBy(d => d.Id).Select(g =>
        {
            var groupedDemande = g.First();
            groupedDemande.Fichiers = g.SelectMany(d => d.Fichiers).ToList();
            return groupedDemande;
        }).FirstOrDefault();

        if (result == null)
        {
            throw new NotFoundException($"DemandeCreationAccount with NumDemandeCreation {request.NumDemandeCreation} not found.");
        }

        return result;
    }
}
