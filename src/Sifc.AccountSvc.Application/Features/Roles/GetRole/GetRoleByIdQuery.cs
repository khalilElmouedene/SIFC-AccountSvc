using Dapper;

namespace Sifc.AccountSvc.Application.Features.Roles.GetRole;
public record GetRoleByIdQuery(Guid Id) : IQuery<GetRoleDto>;

internal class GetRoleByIdQueryHandler(ISqlConnectionFactory sqlConnectionFactory) : IRequestHandler<GetRoleByIdQuery, GetRoleDto>
{
    public async Task<GetRoleDto> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var query = @"
            SELECT 
                r.""Id"" AS ""Id"",
                r.""Intitule"" AS ""Intitule"",
                r.""CodeTypeActeur"" AS ""CodeTypeActeur"",
                r.""Permissions"" AS ""Permissions"",
                r.""Code"" AS ""Code"",
                r.""Portee"" AS ""Portee"",
                r.""Groupe"" AS ""Groupe"",
                r.""Workflow"" AS ""Workflow"",
                r.""TypedActeur"" AS ""TypedActeur"",
                r.""Created"" AS ""Created"",
                r.""LastModified"" AS ""Modified"",
                r.""IsSystemGenerated"" AS ""IsSystemGenerated""
            FROM ""Roles"" AS ""r""
            WHERE r.""Id"" = @Id;";

        using var connection = sqlConnectionFactory.GetOpenConnection();
        var role = await connection.QueryFirstOrDefaultAsync<GetRoleDto>(
            query,
            new { request.Id });

        return role;
    }
}
