using Dapper;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.Extensions.Logging;
using Sifc.AccountSvc.Application.Common;
using Sifc.AccountSvc.Application.Features.Members.GetMember;
using Sifc.AccountSvc.Application.Features.Members.GetMembersWithCommunalRoles;

namespace Sifc.AccountSvc.Application.Features.Members.GetAllMembers;
public record GetAllMembersQuery(
    List<Guid>? CommuneId,
    List<Guid>? MemberRole,
    string? CodeRole,
    bool? Status,
    string? Sort,
    int? Take = 10,
    int? Skip = 0,
    string? SearchTerm = null) : IQuery<PaginatedResponseDto<GetMemberDto>>;

internal class GetAllMembersQueryHandler(ISqlConnectionFactory sqlConnectionFactory, ILogger<GetAllMembersQueryHandler> logger) : IRequestHandler<GetAllMembersQuery, PaginatedResponseDto<GetMemberDto>>
{
    public async Task<PaginatedResponseDto<GetMemberDto>> Handle(GetAllMembersQuery request, CancellationToken cancellationToken)
    {
        var orderByClause = BuildOrderBySql.BuildOrderBySqlUsingIntepolation("a", request.Sort);

        // Resolve role IDs from CodeRole if provided
        List<Guid>? finalMemberRole = request.MemberRole;
        if (!string.IsNullOrWhiteSpace(request.CodeRole))
        {
            var roleCodeQuery = """
                SELECT "Id" FROM "Roles" 
                WHERE "Code" = @CodeRole
                """;

            using var connectionRoles = sqlConnectionFactory.GetOpenConnection();
            var roleId = await connectionRoles.QueryFirstOrDefaultAsync<Guid?>(roleCodeQuery, new { CodeRole = request.CodeRole });

            if (roleId.HasValue)
            {
                // Merge with existing MemberRole list or create new list
                if (finalMemberRole == null)
                {
                    finalMemberRole = new List<Guid> { roleId.Value };
                }
                else if (!finalMemberRole.Contains(roleId.Value))
                {
                    finalMemberRole = finalMemberRole.Concat(new[] { roleId.Value }).ToList();
                }
            }
            else
            {
                logger.LogWarning("Role with code {CodeRole} not found", request.CodeRole);
            }
        }

        // Build separate WHERE clauses for COUNT and SELECT queries
        var baseWhereForMembers = BuildWhereConditionForMembers(request.CommuneId, request.Status);
        var baseWhereWithJoin = BuildWhereConditionWithJoin(request.CommuneId, finalMemberRole, request.Status);

        // Build the search condition separately
        var searchCondition = "(@SearchTerm IS NULL OR LOWER(a.\"Nom\"::text) LIKE LOWER('%' || @SearchTerm || '%') " +
                             "OR LOWER(a.\"PhoneNumber\"::text) LIKE LOWER('%' || @SearchTerm || '%') " +
                             "OR LOWER(a.\"Prenom\"::text) LIKE LOWER('%' || @SearchTerm || '%') " +
                             "OR LOWER(a.\"Email\"::text) LIKE LOWER('%' || @SearchTerm || '%') " +
                             "OR LOWER(a.\"Username\"::text) LIKE LOWER('%' || @SearchTerm || '%'))";

        // COUNT query - only joins when MemberRole filter is needed
        string countQuery;
        countQuery = "SELECT COUNT(*) FROM \"Members\" AS \"a\" " +
                        "LEFT JOIN \"MemberAccounts\" AS \"memberAccount\" ON \"memberAccount\".\"MemberId\" = \"a\".\"Id\" " +
                        "WHERE " + searchCondition + baseWhereWithJoin;

        // SELECT query - always includes the JOIN
        var selectQuery = "SELECT \"a\".\"Id\" AS \"" + nameof(GetMemberDto.Id) + "\", " +
                         "       \"a\".\"Nom\" AS \"" + nameof(GetMemberDto.Nom) + "\", " +
                         "       \"a\".\"PhoneNumber\" AS \"" + nameof(GetMemberDto.PhoneNumber) + "\", " +
                         "       \"a\".\"Prenom\" AS \"" + nameof(GetMemberDto.Prenom) + "\", " +
                         "       \"a\".\"Email\" AS \"" + nameof(GetMemberDto.Email) + "\", " +
                         "       \"a\".\"Status\" AS \"" + nameof(GetMemberDto.Status) + "\", " +
                         "       \"a\".\"Username\" AS \"" + nameof(GetMemberDto.UserName) + "\", " +
                          "       CASE " +
                          "           WHEN \"memberAccount\".\"RoleIds\" IS NOT NULL AND \"memberAccount\".\"RoleIds\" != '' THEN " +
                          "               (SELECT string_agg(r.\"Intitule\", ',') " +
                          "                FROM unnest(string_to_array(\"memberAccount\".\"RoleIds\", ',')::uuid[]) AS role_id " +
                          "                LEFT JOIN \"Roles\" r ON r.\"Id\" = role_id " +
                          "                WHERE r.\"Intitule\" IS NOT NULL) " +
                          "           ELSE NULL " +
                          "     END AS \"" + nameof(GetMemberDto.RoleNames) + "\"," +
                         "      CASE " +
                          "           WHEN \"memberAccount\".\"ObjectIds\" IS NOT NULL AND \"memberAccount\".\"ObjectIds\" != '' THEN " +
                          "               (SELECT string_agg(r.\"Libelle\", ',') " +
                          "                FROM unnest(string_to_array(\"memberAccount\".\"ObjectIds\", ',')::uuid[]) AS commune_id " +
                          "                LEFT JOIN \"Communes\" r ON r.\"Id\" = commune_id " +
                          "                WHERE r.\"Libelle\" IS NOT NULL) " +
                          "           ELSE NULL " +
                          "       END AS \"" + nameof(GetMemberDto.CommuneName) + "\"" +
                         "FROM \"Members\" AS \"a\" " +
                         "LEFT JOIN \"MemberAccounts\" AS \"memberAccount\" ON \"memberAccount\".\"MemberId\" = \"a\".\"Id\" " +
                         "WHERE " + searchCondition + baseWhereWithJoin +
                         orderByClause + " " +
                         "OFFSET @Skip LIMIT @Take";

        var query = countQuery + "; " + selectQuery + ";";

        // DEBUG: Log the complete query

        // Create parameters object
        var parameters = new
        {
            Skip = request.Skip,
            Take = request.Take,
            SearchTerm = request.SearchTerm,
            CommuneId = request.CommuneId?.Select(g => g.ToString()).ToArray(),
            Status = request.Status,
            MemberRole = finalMemberRole?.Select(r => r.ToString()).ToArray()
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
                : new List<string>(),
            CommuneName = !string.IsNullOrEmpty(raw.CommuneName)
            ? raw.CommuneName.Split(',', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? string.Empty
                : string.Empty
        }).ToList();

        // DEBUG: Log the results
        logger.LogInformation("Query executed. Count: {Count}, Results: {ResultCount}", count, list.Count());

        return new PaginatedResponseDto<GetMemberDto>(list.ToList(), count);
    }

    private static string BuildWhereConditionForMembers(List<Guid>? communeId, bool? status)
    {
        var query = "";
        if (communeId != null && communeId.Any())
        {
            query = query + " AND string_to_array(\"memberAccount\".\"ObjectIds\", ',') && @CommuneId ";
        }
        if (status.HasValue)
        {
            query = query + " AND \"a\".\"Status\" = @Status ";
        }
        return query;
    }

    private static string BuildWhereConditionWithJoin(List<Guid>? communeId, List<Guid>? memberRole, bool? status)
    {
        var query = "";
        if (communeId != null && communeId.Any())
        {
            query = query + " AND string_to_array(\"memberAccount\".\"ObjectIds\", ',') && @CommuneId ";
        }
        if (status.HasValue)
        {
            query = query + " AND \"a\".\"Status\" = @Status ";
        }
        if (memberRole != null && memberRole.Any())
        {
            query = query + " AND string_to_array(\"memberAccount\".\"RoleIds\", ',') && @MemberRole ";
        }
        return query;
    }
}

// Raw DTO for parsing SQL results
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