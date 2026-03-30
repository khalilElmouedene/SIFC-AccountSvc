using Dapper;
using Sifc.AccountSvc.Application.Common;
using System.Text;

namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetAllDemandeCreationAccounts;

/// <summary>
/// Requête pour obtenir une liste paginée de demandes de création de compte.
/// </summary>
/// <param name="Sort">Critère de tri.</param>
/// <param name="Take">Nombre d'éléments à prendre.</param>
/// <param name="Skip">Nombre d'éléments à ignorer.</param>
/// <param name="Status">Statut de la demande de création de compte.</param>
/// <param name="Type">Type de la demande de création de compte.</param>
/// <param name="CreatedBy">Créé par.</param>
/// <param name="Search">Terme de recherche.</param>
public record DemandeCreationAccountsQuery(
    string? Sort,
    int? Take = 10,
    int? Skip = 0,
    string? Status = null,
    int? Type = null,
    string? CreatedBy = null,
    string? KeycloakAccountId = null,
    string? Search = null) : IQuery<PaginatedResponseDto<DemandeCreationAccountDto>>;

/// <summary>
/// Gestionnaire pour traiter la requête DemandeCreationAccountsQuery.
/// </summary>
internal class DemandeCreationAccountsQueryHandler : IRequestHandler<DemandeCreationAccountsQuery, PaginatedResponseDto<DemandeCreationAccountDto>>
{
    private readonly ISqlConnectionFactory _sqlConnectionFactory;

    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="DemandeCreationAccountsQueryHandler"/>.
    /// </summary>
    /// <param name="sqlConnectionFactory">Fabrique de connexion SQL.</param>
    public DemandeCreationAccountsQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    {
        _sqlConnectionFactory = sqlConnectionFactory;
    }

    /// <summary>
    /// Traite la requête pour obtenir une liste paginée de demandes de création de compte.
    /// </summary>
    /// <param name="request">Requête contenant les critères de filtrage et de pagination.</param>
    /// <param name="cancellationToken">Jeton d'annulation.</param>
    /// <returns>Un objet <see cref="PaginatedResponseDto{DemandeCreationAccountDto}"/> représentant la liste paginée des demandes de création de compte.</returns>
    public async Task<PaginatedResponseDto<DemandeCreationAccountDto>> Handle(DemandeCreationAccountsQuery request, CancellationToken cancellationToken)
    {
        string orderByClause = BuildOrderBySql.BuildOrderBySqlUsingIntepolation("DemandeCreationAccount", request.Sort);
        var queryBuilder = new StringBuilder();
        queryBuilder.AppendLine("SELECT COUNT(*) FROM \"DemandeCreationAccounts\" WHERE 1=1");

        if (!string.IsNullOrEmpty(request.Status))
        {
            queryBuilder.AppendLine("AND \"Status\" = @Status");
        }

        if (request.Type.HasValue)
        {
            queryBuilder.AppendLine("AND \"Type\" = @Type");
        }

        if (!string.IsNullOrEmpty(request.CreatedBy))
        {
            queryBuilder.AppendLine("AND \"CreatedBy\" = @CreatedBy");
        }
        
        if (!string.IsNullOrEmpty(request.KeycloakAccountId))
        {
            queryBuilder.AppendLine("AND \"KeycloakAccountId\" = @KeycloakAccountId");
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            queryBuilder.AppendLine("AND ( " +
                "\"LieuNaissance\" ILIKE @Search OR " +
                "\"Email\" ILIKE @Search OR " +
                "\"Nom\" ILIKE @Search OR " +
                "\"Prenom\" ILIKE @Search  OR " +
                "\"Denomination\" ILIKE @Search OR " +
                "\"NumDemandeCreation\" ILIKE @Search OR " +
                "\"NumeroIdentification\" ILIKE @Search )");
        }


        queryBuilder.AppendLine(";");
        queryBuilder.AppendLine("SELECT");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Id\" AS \"" + nameof(DemandeCreationAccountDto.Id) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"KeycloakAccountId\" AS \"" + nameof(DemandeCreationAccountDto.KeycloakAccountId) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Email\" AS \"" + nameof(DemandeCreationAccountDto.Email) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"NodeId\" AS \"" + nameof(DemandeCreationAccountDto.NodeId) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"NumDemandeCreation\" AS \"" + nameof(DemandeCreationAccountDto.NumDemandeCreation) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Status\" AS \"" + nameof(DemandeCreationAccountDto.Status) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Type\" AS \"" + nameof(DemandeCreationAccountDto.Type) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Created\" AS \"" + nameof(DemandeCreationAccountDto.Created) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"CreatedBy\" AS \"" + nameof(DemandeCreationAccountDto.CreatedBy) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Adresse\" AS \"" + nameof(DemandeCreationAccountDto.Adresse) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"LastModified\" AS \"" + nameof(DemandeCreationAccountDto.LastModified) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Etranger\" AS \"" + nameof(DemandeCreationAccountDto.Etranger) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"LastModifiedBy\" AS \"" + nameof(DemandeCreationAccountDto.LastModifiedBy) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Denomination\" AS \"" + nameof(DemandeCreationAccountDto.Denomination) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"PaysId\" AS \"" + nameof(DemandeCreationAccountDto.NationalityId) + "\",");
        queryBuilder.AppendLine("    \"P\".\"Nationalite\" AS \"" + nameof(DemandeCreationAccountDto.NationalityLibelle) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Typepieces\" AS \"" + nameof(DemandeCreationAccountDto.Typepieces) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"NumeroIdentification\" AS \"" + nameof(DemandeCreationAccountDto.NumeroIdentification) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Nom\" AS \"" + nameof(DemandeCreationAccountDto.Nom) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Prenom\" AS \"" + nameof(DemandeCreationAccountDto.Prenom) + "\",");
        queryBuilder.AppendLine("    \"Fichier\".\"Id\" AS \"" + nameof(FichierDto.Id) + "\",");
        queryBuilder.AppendLine("    \"Fichier\".\"FileName\" AS \"" + nameof(FichierDto.FileName) + "\",");
        queryBuilder.AppendLine("    \"Fichier\".\"NodeId\" AS \"" + nameof(FichierDto.NodeId) + "\",");
        queryBuilder.AppendLine("    \"Fichier\".\"DemandeCreationAccountId\" AS \"" + nameof(FichierDto.DemandeCreationAccountId) + "\",");
        queryBuilder.AppendLine("    \"Fichier\".\"Typepieces\" AS \"" + nameof(FichierDto.Typepieces) + "\",");

        queryBuilder.AppendLine("    \"Fichier\".\"Status\" AS \"" + nameof(FichierDto.Status) + "\"");
        queryBuilder.AppendLine("FROM \"DemandeCreationAccounts\" AS \"DemandeCreationAccount\"");
        queryBuilder.AppendLine("LEFT JOIN \"DemandeCreationAccountFichiers\" AS \"Fichier\" ON \"DemandeCreationAccount\".\"Id\" = \"Fichier\".\"DemandeCreationAccountId\"");
        queryBuilder.AppendLine("LEFT JOIN \"Pays\" AS \"P\" ON \"P\".\"Id\" = \"DemandeCreationAccount\".\"PaysId\"");
        queryBuilder.AppendLine("WHERE 1=1");

        if (!string.IsNullOrEmpty(request.Status))
        {
            queryBuilder.AppendLine("AND \"DemandeCreationAccount\".\"Status\" = @Status");
        }

        if (request.Type.HasValue)
        {
            queryBuilder.AppendLine("AND \"DemandeCreationAccount\".\"Type\" = @Type");
        }

        if (!string.IsNullOrEmpty(request.CreatedBy))
        {
            queryBuilder.AppendLine("AND \"DemandeCreationAccount\".\"CreatedBy\" = @CreatedBy");
        } 
        
        if (!string.IsNullOrEmpty(request.KeycloakAccountId))
        {
            queryBuilder.AppendLine("AND \"DemandeCreationAccount\".\"KeycloakAccountId\" = @KeycloakAccountId");
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            queryBuilder.AppendLine("AND ( " +
                "\"LieuNaissance\" ILIKE @Search OR " +
                "\"Email\" ILIKE @Search OR " +
                "\"Nom\" ILIKE @Search OR " +
                "\"Prenom\" ILIKE @Search  OR " +
                "\"Denomination\" ILIKE @Search OR " +
                "\"NumDemandeCreation\" ILIKE @Search OR " +
                "\"NumeroIdentification\" ILIKE @Search )");
        }


        queryBuilder.AppendLine("" +orderByClause + " ");
        queryBuilder.AppendLine("OFFSET @Skip LIMIT @Take;");

        var query = queryBuilder.ToString();

        using var connection = _sqlConnectionFactory.GetOpenConnection();
        var reader = await connection.QueryMultipleAsync(query, new { skip = request.Skip, take = request.Take, request.Status, request.Type, request.CreatedBy , request.KeycloakAccountId, Search = $"%{request.Search}%" });
        int count = await reader.ReadFirstOrDefaultAsync<int>();
        var result = reader.Read<DemandeCreationAccountDto, FichierDto, DemandeCreationAccountDto>(
            (demande, fichier) =>
            {
                demande.Fichiers ??= new List<FichierDto>();
                demande.Fichiers.Add(fichier);
                return demande;
            },
            splitOn: nameof(FichierDto.Id)
        ).GroupBy(d => d.Id).Select(g =>
        {
            var groupedDemande = g.First();
            groupedDemande.Fichiers = g.SelectMany(d => d.Fichiers).ToList();
            return groupedDemande;
        }).ToList();

        return new PaginatedResponseDto<DemandeCreationAccountDto>(result, count);
    }
}
