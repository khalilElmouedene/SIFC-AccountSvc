using Dapper;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetAllDemandeCreationAccounts;

namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetDemandeCreationAccountById;

/// <summary>
/// Requête pour obtenir une demande de création de compte par son identifiant.
/// </summary>
/// <param name="Id">Identifiant de la demande de création de compte.</param>
public record GetDemandeCreationAccountByIdQuery(Guid Id) : IQuery<DemandeCreationAccountDto>;

/// <summary>
/// Gestionnaire pour traiter la requête GetDemandeCreationAccountByIdQuery.
/// </summary>
/// <remarks>
/// Initialise une nouvelle instance de la classe <see cref="GetDemandeCreationAccountByIdQueryHandler"/>.
/// </remarks>
/// <param name="sqlConnectionFactory">Fabrique de connexion SQL.</param>
internal class GetDemandeCreationAccountByIdQueryHandler(ISqlConnectionFactory sqlConnectionFactory) : IRequestHandler<GetDemandeCreationAccountByIdQuery, DemandeCreationAccountDto>
{

    /// <summary>
    /// Traite la requête pour obtenir une demande de création de compte par son identifiant.
    /// </summary>
    /// <param name="request">Requête contenant l'identifiant de la demande de création de compte.</param>
    /// <param name="cancellationToken">Jeton d'annulation.</param>
    /// <returns>Un objet <see cref="DemandeCreationAccountDto"/> représentant la demande de création de compte.</returns>
    /// <exception cref="NotFoundException">Lancée si la demande de création de compte n'est pas trouvée.</exception>
    public async Task<DemandeCreationAccountDto> Handle(GetDemandeCreationAccountByIdQuery request, CancellationToken cancellationToken)
    {
        const string sql = $@"
            SELECT 
                dca.""Id"" AS ""{nameof(DemandeCreationAccountDto.Id)}"",
                dca.""KeycloakAccountId"" AS ""{nameof(DemandeCreationAccountDto.KeycloakAccountId)}"",
                dca.""Email"" AS ""{nameof(DemandeCreationAccountDto.Email)}"",
                dca.""PaysId"" AS ""{nameof(DemandeCreationAccountDto.NationalityId)}"",
                P.""Nationalite"" AS ""{nameof(DemandeCreationAccountDto.NationalityLibelle)}"",
                dca.""NodeId"" AS ""{nameof(DemandeCreationAccountDto.NodeId)}"",
                dca.""NumDemandeCreation"" AS ""{nameof(DemandeCreationAccountDto.NumDemandeCreation)}"",
                dca.""Status"" AS ""{nameof(DemandeCreationAccountDto.Status)}"",
                dca.""Sexe"" AS ""{nameof(DemandeCreationAccountDto.Sexe)}"",
                dca.""DateNaissance"" AS ""{nameof(DemandeCreationAccountDto.DateNaissance)}"",
                dca.""LieuNaissance"" AS ""{nameof(DemandeCreationAccountDto.LieuNaissance)}"",
                dca.""Type"" AS ""{nameof(DemandeCreationAccountDto.Type)}"",
                dca.""Created"" AS ""{nameof(DemandeCreationAccountDto.Created)}"",
                dca.""CreatedBy"" AS ""{nameof(DemandeCreationAccountDto.CreatedBy)}"",
                dca.""Adresse"" AS ""{nameof(DemandeCreationAccountDto.Adresse)}"",
                dca.""Etranger"" AS ""{nameof(DemandeCreationAccountDto.Etranger)}"",
                dca.""LastModified"" AS ""{nameof(DemandeCreationAccountDto.LastModified)}"",
                dca.""LastModifiedBy"" AS ""{nameof(DemandeCreationAccountDto.LastModifiedBy)}"",
                dca.""Denomination"" AS ""{nameof(DemandeCreationAccountDto.Denomination)}"",
                dca.""NumeroIdentification"" AS ""{nameof(DemandeCreationAccountDto.NumeroIdentification)}"",
                dca.""Adresse"" AS ""{nameof(DemandeCreationAccountDto.Adresse)}"",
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
            LEFT JOIN ""DemandeCreationAccountFichiers"" f ON dca.""Id"" = f.""DemandeCreationAccountId"" AND f.""Status"" = 1
            LEFT JOIN ""Pays"" P ON P.""Id"" = dca.""PaysId""
            WHERE dca.""Id"" = @Id";

        using var connection = sqlConnectionFactory.GetOpenConnection();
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
            new { Id = request.Id },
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
            throw new NotFoundException($"DemandeCreationAccount with ID {request.Id} not found.");
        }
        var demandeCreationAccountHistoriques = @"
        SELECT 
            h.""Motif"",
            h.""Created""
        FROM ""DemandeCreationAccountHistoriques"" h
        WHERE h.""DemandeCreationAccountId"" = @Id
        ORDER BY h.""Created"" DESC";

        result.Historique = (await connection.QueryAsync<DemandeCreationAccountHistoriqueDto>(demandeCreationAccountHistoriques, new { Id = request.Id })).ToList();
        result.Motif = result.Historique.FirstOrDefault()?.Motif;


        return result;
    }
}
