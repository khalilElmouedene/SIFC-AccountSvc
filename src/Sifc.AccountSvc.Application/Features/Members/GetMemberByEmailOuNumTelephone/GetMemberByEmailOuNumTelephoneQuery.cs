using Dapper;
using System.Text;

namespace Sifc.AccountSvc.Application.Features.Members.GetMemberByEmailOuNumTelephone;
public record GetMemberByEmailOuNumTelephoneQuery(
    string? Email,
    string? Num) : IQuery<int>;

internal class GetMemberByEmailOuNumTelephoneQueryHandler(ISqlConnectionFactory sqlConnectionFactory) : IRequestHandler<GetMemberByEmailOuNumTelephoneQuery, int>
{
    public async Task<int> Handle(GetMemberByEmailOuNumTelephoneQuery request, CancellationToken cancellationToken)
    {
        var queryBuilder = new StringBuilder();
        queryBuilder.AppendLine("SELECT COUNT(*)");
        queryBuilder.AppendLine("FROM \"Members\" AS \"Member\"");
        queryBuilder.AppendLine("WHERE 1=1");

        if (!string.IsNullOrEmpty(request.Email))
        {
            queryBuilder.AppendLine("AND \"Member\".\"Email\" = @Email");
        }

        if (!string.IsNullOrEmpty(request.Num))
        {
            queryBuilder.AppendLine("AND \"Member\".\"PhoneNumber\" = @Num");
        }

        var query = queryBuilder.ToString();

        using var connection = sqlConnectionFactory.GetOpenConnection();
        var count = await connection.ExecuteScalarAsync<int>(
            query,
            new { request.Email, request.Num }
        );

        return count;
    }
}
