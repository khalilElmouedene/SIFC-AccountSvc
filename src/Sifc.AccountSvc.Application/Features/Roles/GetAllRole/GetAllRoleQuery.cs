using Dapper;
using Sifc.AccountSvc.Application.Common;
using Sifc.AccountSvc.Application.Features.Roles.GetRole;

namespace Sifc.AccountSvc.Application.Features.Roles.GetAllRole;

public record GetAllRoleQuery(string? Intitule, string? Sort,
    int? Take = 10,
    int? Skip = 0,
    string? SearchTerm = null) : IQuery<PaginatedResponseDto<GetRoleDto>>;

internal class GetAllRoleQueryHandler(ISqlConnectionFactory sqlConnectionFactory) : IRequestHandler<GetAllRoleQuery, PaginatedResponseDto<GetRoleDto>>
{
    public async Task<PaginatedResponseDto<GetRoleDto>> Handle(GetAllRoleQuery request, CancellationToken cancellationToken)
    {
        var orderByClause = BuildOrderBySql.BuildOrderBySqlUsingIntepolation("r", request.Sort);
        var whereClause = BuildWhereCondition(request);
        var searchCondition = @"(
            @SearchTerm IS NULL OR 
            LOWER(r.""Intitule"") LIKE LOWER('%' || @SearchTerm || '%')
        )";
        var query = $@"
            -- Get total count
            SELECT COUNT(*) 
            FROM ""Roles"" AS ""r""
            WHERE {searchCondition}
            {whereClause};
            -- Get roles
            SELECT 
                r.""Id"" AS ""Id"",
                r.""Intitule"" AS ""Intitule"",
                r.""Permissions"" AS ""Permissions"",
                r.""CodeTypeActeur"" AS ""CodeTypeActeur"",
                r.""Code"" AS ""Code"",
                r.""Portee"" AS ""Portee"",
                r.""Groupe"" AS ""Groupe"",
                r.""Workflow"" AS ""Workflow"",
                r.""TypedActeur"" AS ""TypedActeur"",
                r.""Created"" AS ""Created"",
                r.""LastModified"" AS ""Modified"",
                r.""IsSystemGenerated"" AS ""IsSystemGenerated""
            FROM ""Roles"" AS ""r""
            WHERE {searchCondition}
            {whereClause}
            {orderByClause}
            OFFSET @Skip LIMIT @Take;";

        using var connection = sqlConnectionFactory.GetOpenConnection();
        var reader = await connection.QueryMultipleAsync(query, new
        {
            request.Skip,
            request.Take,
            request.SearchTerm,
            request.Intitule
        });

        var totalCount = await reader.ReadSingleAsync<int>();
        var roles = (await reader.ReadAsync<GetRoleDto>()).ToList();

        return new PaginatedResponseDto<GetRoleDto>(roles, totalCount);
    }

    private static string BuildWhereCondition(GetAllRoleQuery request)
    {
        var filters = new List<string>();

        if (!string.IsNullOrEmpty(request.Intitule))
        {
            filters.Add(@"LOWER(r.""Intitule"") = LOWER(@Intitule)");
        }

        if (filters.Count > 0)
        {
            return "AND " + string.Join(" AND ", filters);
        }

        return string.Empty;
    }
}