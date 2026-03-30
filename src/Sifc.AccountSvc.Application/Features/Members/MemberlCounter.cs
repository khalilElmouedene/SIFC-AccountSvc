using Dapper;
using Sifc.AccountSvc.Domain.MembersAggregate;

namespace Sifc.AccountSvc.Application.Features.Members;
public class MemberlCounter : IMemberCounter
{
    private readonly ISqlConnectionFactory _sqlConnectionFactory;

    public MemberlCounter(ISqlConnectionFactory sqlConnectionFactory)
    {
        _sqlConnectionFactory = sqlConnectionFactory;
    }

    public async Task<int> CountMemberWithCommuneId(Guid communeId)
    {
        using (var connection = _sqlConnectionFactory.GetOpenConnection())
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM ""Members""
                WHERE ""CommuneId"" = @CommuneId
                AND LOWER(""MemberRole"") = LOWER('Role_Maire')
                AND ""Status"" = TRUE";

            return await connection.QuerySingleAsync<int>(sql, new { CommuneId = communeId });
        }
    }

    public int CountMemberWithEmail(string email)
    {
        using (var connection = _sqlConnectionFactory.GetOpenConnection())
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM ""Members""
                WHERE ""Email"" = @Email";

            return connection.QuerySingle<int>(sql, new { Email = email });
        }
    }

    public int CountMemberWithPhoneNumber(string phoneNumber)
    {
        using (var connection = _sqlConnectionFactory.GetOpenConnection())
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM ""Members""
                WHERE ""PhoneNumber"" = @PhoneNumber";

            return connection.QuerySingle<int>(sql, new { PhoneNumber = phoneNumber });
        }
    }

}
