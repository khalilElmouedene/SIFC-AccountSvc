using Dapper;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetAllDemandeCreationAccounts;
using System.Text;

namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetDemandeCeationAccountByEmailOrCniOrNumeroIdentification;

/// <summary>
/// Requête pour obtenir une liste de demandes de création de compte par email, CNI ou numéro d'identification.
/// </summary>
/// <param name="Email">Email de la demande de création de compte.</param>
/// <param name="NumeroIdentification">Numéro d'identification de la demande de création de compte.</param>
public record GetDemandeCeationAccountByEmailOrCniOrNumeroIdentificationCommand(
    string? Email,
    string? NumeroIdentification
    ) : IQuery<List<DemandeCreationAccountDto>>;

/// <summary>
/// Gestionnaire pour traiter la requête GetDemandeCeationAccountByEmailOrCniOrNumeroIdentificationCommand.
/// </summary>
internal class GetDemandeCeationAccountByEmailOrCniOrNumeroIdentificationCommandHandler : IRequestHandler<GetDemandeCeationAccountByEmailOrCniOrNumeroIdentificationCommand, List<DemandeCreationAccountDto>>
{
    private readonly ISqlConnectionFactory _sqlConnectionFactory;

    /// <summary>
    /// Initialise une nouvelle instance de la classe <see cref="GetDemandeCeationAccountByEmailOrCniOrNumeroIdentificationCommandHandler"/>.
    /// </summary>
    /// <param name="sqlConnectionFactory">Fabrique de connexion SQL.</param>
    public GetDemandeCeationAccountByEmailOrCniOrNumeroIdentificationCommandHandler(ISqlConnectionFactory sqlConnectionFactory)
    {
        _sqlConnectionFactory = sqlConnectionFactory;
    }

    /// <summary>
    /// Traite la requête pour obtenir une liste de demandes de création de compte par email, CNI ou numéro d'identification.
    /// </summary>
    /// <param name="request">Requête contenant les critères de filtrage.</param>
    /// <param name="cancellationToken">Jeton d'annulation.</param>
    /// <returns>Une liste de <see cref="DemandeCreationAccountDto"/> représentant les demandes de création de compte.</returns>
    public async Task<List<DemandeCreationAccountDto>> Handle(GetDemandeCeationAccountByEmailOrCniOrNumeroIdentificationCommand request, CancellationToken cancellationToken)
    {
        var queryBuilder = new StringBuilder();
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
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"LastModified\" AS \"" + nameof(DemandeCreationAccountDto.LastModified) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Etranger\" AS \"" + nameof(DemandeCreationAccountDto.Etranger) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"DateNaissance\" AS \"" + nameof(DemandeCreationAccountDto.DateNaissance) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"LieuNaissance\" AS \"" + nameof(DemandeCreationAccountDto.LieuNaissance) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Sexe\" AS \"" + nameof(DemandeCreationAccountDto.Sexe) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"LastModifiedBy\" AS \"" + nameof(DemandeCreationAccountDto.LastModifiedBy) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Denomination\" AS \"" + nameof(DemandeCreationAccountDto.Denomination) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"NumeroIdentification\" AS \"" + nameof(DemandeCreationAccountDto.NumeroIdentification) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Typepieces\" AS \"" + nameof(DemandeCreationAccountDto.Typepieces) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"PaysId\" AS \"" + nameof(DemandeCreationAccountDto.NationalityId) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Nom\" AS \"" + nameof(DemandeCreationAccountDto.Nom) + "\",");
        queryBuilder.AppendLine("    \"DemandeCreationAccount\".\"Prenom\" AS \"" + nameof(DemandeCreationAccountDto.Prenom) + "\"");
        queryBuilder.AppendLine("FROM \"DemandeCreationAccounts\" AS \"DemandeCreationAccount\"");
        queryBuilder.AppendLine("WHERE 1=1");

        if (!string.IsNullOrEmpty(request.Email))
        {
            queryBuilder.AppendLine("AND UPPER(\"DemandeCreationAccount\".\"Email\") LIKE UPPER(@Email) || '%'");
        }

        if (!string.IsNullOrEmpty(request.NumeroIdentification))
        {
            queryBuilder.AppendLine("AND UPPER(\"DemandeCreationAccount\".\"NumeroIdentification\") LIKE UPPER(@NumeroIdentification) || '%'");
        }

        var query = queryBuilder.ToString();

        using var connection = _sqlConnectionFactory.GetOpenConnection();
        var result = await connection.QueryAsync<DemandeCreationAccountDto>(
            query,
            new { request.Email, request.NumeroIdentification }
        );

        return result.ToList();
    }
}