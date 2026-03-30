// GetMembersWithCommunalRolesQuery.cs
using Dapper;
using Microsoft.Extensions.Logging;
using Sifc.AccountSvc.Application.Common;
using Sifc.AccountSvc.Application.Features.Members.GetMember;
using System.Data;

namespace Sifc.AccountSvc.Application.Features.Members.GetMembersWithCommunalRoles;

public record GetMembersWithCommunalRolesQuery(
    List<Guid>? CommuneId = null,
    bool? Status = true,
    string? Sort = null,
    int Take = 10,
    int Skip = 0,
    string? SearchTerm = null) : IQuery<PaginatedResponseDto<GetMemberDto>>;

internal class GetMembersWithCommunalRolesQueryHandler(
    ISqlConnectionFactory sqlConnectionFactory,
    ILogger<GetMembersWithCommunalRolesQueryHandler> logger)
    : IRequestHandler<GetMembersWithCommunalRolesQuery, PaginatedResponseDto<GetMemberDto>>
{
    public async Task<PaginatedResponseDto<GetMemberDto>> Handle(
        GetMembersWithCommunalRolesQuery request,
        CancellationToken cancellationToken)
    {
        var orderByClause = BuildOrderBySql.BuildOrderBySqlUsingIntepolation("a", request.Sort);

        // Get role IDs from Roles table
        var roleCodesQuery = """
            SELECT "Id" FROM "Roles" 
            WHERE "Code" IN ('ROLE_SECRETAIRE_COMMUNAL', 'ROLE_AGENT_COMMUNAL', 'ROLE_MAIRE')
            """;

        using var connectionRoles = sqlConnectionFactory.GetOpenConnection();
        var roleIds = await connectionRoles.QueryAsync<Guid>(roleCodesQuery);
        var roleIdsList = roleIds.ToList();

        // Build WHERE conditions
        var baseWhereWithJoin = BuildWhereConditionWithJoin(request.CommuneId, roleIdsList, request.Status);

        // Search condition (null or empty handled)
        var searchCondition = "(@SearchTerm IS NULL OR @SearchTerm = '' " +
                             "OR LOWER(a.\"Nom\"::text) LIKE LOWER('%' || @SearchTerm || '%') " +
                             "OR LOWER(a.\"PhoneNumber\"::text) LIKE LOWER('%' || @SearchTerm || '%') " +
                             "OR LOWER(a.\"Prenom\"::text) LIKE LOWER('%' || @SearchTerm || '%') " +
                             "OR LOWER(a.\"Email\"::text) LIKE LOWER('%' || @SearchTerm || '%') " +
                             "OR LOWER(a.\"Username\"::text) LIKE LOWER('%' || @SearchTerm || '%'))";

        // COUNT query
        var countQuery = "SELECT COUNT(*) FROM \"Members\" AS \"a\" " +
                         "LEFT JOIN \"MemberAccounts\" AS \"memberAccount\" ON \"memberAccount\".\"MemberId\" = \"a\".\"Id\" " +
                         "WHERE " + searchCondition + baseWhereWithJoin;

        // SELECT query with role names
        var selectQuery = "SELECT \"a\".\"Id\" AS \"" + nameof(GetMemberDto.Id) + "\", " +
                          "       \"a\".\"Nom\" AS \"" + nameof(GetMemberDto.Nom) + "\", " +
                          "       \"a\".\"PhoneNumber\" AS \"" + nameof(GetMemberDto.PhoneNumber) + "\", " +
                          "       \"a\".\"Prenom\" AS \"" + nameof(GetMemberDto.Prenom) + "\", " +
                          "       \"a\".\"Email\" AS \"" + nameof(GetMemberDto.Email) + "\", " +
                          "       \"a\".\"Status\" AS \"" + nameof(GetMemberDto.Status) + "\", " +
                          "       \"a\".\"Username\" AS \"" + nameof(GetMemberDto.UserName) + "\", " +
                          // Add role names as comma-separated string
                          "       CASE " +
                          "           WHEN \"memberAccount\".\"RoleIds\" IS NOT NULL AND \"memberAccount\".\"RoleIds\" != '' THEN " +
                          "               (SELECT string_agg(r.\"Intitule\", ',') " +
                          "                FROM unnest(string_to_array(\"memberAccount\".\"RoleIds\", ',')::uuid[]) AS role_id " +
                          "                LEFT JOIN \"Roles\" r ON r.\"Id\" = role_id " +
                          "                WHERE r.\"Intitule\" IS NOT NULL) " +
                          "           ELSE NULL " +
                          "       END AS \"" + nameof(GetMemberDto.RoleNames) + "\" " +
                          "FROM \"Members\" AS \"a\" " +
                          "LEFT JOIN \"MemberAccounts\" AS \"memberAccount\" ON \"memberAccount\".\"MemberId\" = \"a\".\"Id\" " +
                          "WHERE " + searchCondition + baseWhereWithJoin +
                          orderByClause + " " +
                          "OFFSET @Skip LIMIT @Take";

        var query = countQuery + "; " + selectQuery + ";";

        // Parameters (Guid[] for uuid[])
        var parameters = new
        {
            Skip = request.Skip,
            Take = request.Take,
            SearchTerm = request.SearchTerm,
            CommuneId = request.CommuneId?.ToArray(),   // Guid[]
            Status = request.Status,
            MemberRole = roleIdsList?.ToArray()         // Guid[]
        };

        using var connection = sqlConnectionFactory.GetOpenConnection();
        var reader = await connection.QueryMultipleAsync(query, parameters);

        int count = await reader.ReadFirstOrDefaultAsync<int>();
        var rawResults = await reader.ReadAsync<GetMemberDtoRaw>();

        // Map raw results to final DTOs, parsing the role names
        var list = rawResults.Select(raw => new GetMemberDto
        {
            Id = raw.Id,
            Nom = raw.Nom,
            PhoneNumber = raw.PhoneNumber,
            Prenom = raw.Prenom,
            Email = raw.Email,
            Status = raw.Status,
            UserName = raw.UserName,
            RoleNames = !string.IsNullOrEmpty(raw.RoleNames)
                ? raw.RoleNames.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                : new List<string>()
        }).ToList();

        logger.LogInformation("Query executed. Count: {Count}, Results: {ResultCount}", count, list.Count());

        return new PaginatedResponseDto<GetMemberDto>(list.ToList(), count);
    }

    private static string BuildWhereConditionWithJoin(List<Guid>? communeId, List<Guid>? memberRole, bool? status)
    {
        var query = "";

        if (communeId != null && communeId.Any())
        {
            query += " AND string_to_array(\"memberAccount\".\"ObjectIds\", ',')::uuid[] && @CommuneId ";
        }
        if (status.HasValue)
        {
            query += " AND \"a\".\"Status\" = @Status ";
        }
        if (memberRole != null && memberRole.Any())
        {
            query += " AND string_to_array(\"memberAccount\".\"RoleIds\", ',')::uuid[] && @MemberRole ";
        }

        return query;
    }
}

// You'll need to add this intermediate DTO for parsing the raw SQL result
public class GetMemberDtoRaw
{
    public Guid Id { get; set; }
    public string? Nom { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Prenom { get; set; }
    public string? Email { get; set; }
    public bool Status { get; set; }
    public string? UserName { get; set; }
    public string? RoleNames { get; set; } 
    public string? CommuneName { get; set; }    
}

// And update your existing GetMemberDto to include RoleNames
