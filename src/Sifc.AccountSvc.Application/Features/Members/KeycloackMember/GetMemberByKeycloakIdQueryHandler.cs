using Dapper;
using Sifc.AccountSvc.Application.Features.Members.KeycloackMember;

namespace Sifc.AccountSvc.Application.Features.Members.GetMemberByKeycloakId;

internal class GetMemberByKeycloakIdQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IRequestHandler<GetMemberByKeycloakIdQuery, GetMemberKeycloackDto?>
{
    public async Task<GetMemberKeycloackDto?> Handle(GetMemberByKeycloakIdQuery request, CancellationToken cancellationToken)
    {
        const string sql = @"
            SELECT 
                ""Id"",
                ""PhoneNumber"",
                ""Email"",
                ""Nom"",
                ""Status"",
                ""Prenom"",
                ""Username"" AS ""UserName"",
                ""KeycloakAccountId""
            FROM ""Members""
            WHERE ""KeycloakAccountId"" = @KeycloakId";

        using var connection = sqlConnectionFactory.GetOpenConnection();
        var memberDto = await connection.QuerySingleOrDefaultAsync<GetMemberKeycloackDto>(
            sql,
            new { KeycloakId = request.KeycloakId });

        return memberDto;
    }
}