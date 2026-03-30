using Dapper;

namespace Sifc.AccountSvc.Application.Features.Members.GetMembrebyCurrentUser;
public class GetMemberByCurrentUserQuery() : IQuery<MembereCommuneDto>;

internal class GetMemberByCurrentUserQueryHandler(
    ISqlConnectionFactory sqlConnectionFactory,
    ICurrentUserService currentUserService) : IRequestHandler<GetMemberByCurrentUserQuery, MembereCommuneDto?>
{
    public async Task<MembereCommuneDto?> Handle(GetMemberByCurrentUserQuery request, CancellationToken cancellationToken)
    {
        const string sql = @"
            SELECT 
                a.""CommuneId"" AS ""CommuneId"",
                c.""Libelle"" AS ""CommuneName""
            FROM ""Members"" a
            LEFT JOIN ""Communes"" c ON c.""Id"" = a.""CommuneId""
            WHERE a.""KeycloakAccountId"" = @UserId";


        using var connection = sqlConnectionFactory.GetOpenConnection();
        var membereCommuneDto = await connection.QuerySingleOrDefaultAsync<MembereCommuneDto>(
            sql,
            new { currentUserService.UserId });

        return membereCommuneDto;
    }
}

