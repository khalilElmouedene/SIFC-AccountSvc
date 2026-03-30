using Dapper;
using System.Text.Json;

namespace Sifc.AccountSvc.Application.Features.Members.GetMember;

public record GetMemberByIdQuery(Guid Id) : IQuery<GetMemberSingleDto>;

internal class GetMemberByIdQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IRequestHandler<GetMemberByIdQuery, GetMemberSingleDto?>
{
    public async Task<GetMemberSingleDto?> Handle(GetMemberByIdQuery request, CancellationToken cancellationToken)
    {
        const string sql = @"
        SELECT
            m.""Id"",
            m.""Nom"",
            m.""Prenom"",
            m.""Email"",
            m.""KeycloakAccountId"",
            m.""DateNaissance"",
            m.""NodeId"",
            m.""PhoneNumber"",
            m.""Username"",
            m.""NumeroIdentification"",
            m.""Status"",
            m.""Sexe"",
            m.""TypeIdentification"",
            COALESCE(
                (
                    SELECT json_agg(row_to_json(f))
                    FROM (
                        SELECT
                            mf.""Id"",
                            mf.""NodeId"",
                            mf.""FileName"",
                            mf.""TypeFichier""
                        FROM ""MemberFichiers"" mf
                        WHERE mf.""MemberId"" = m.""Id""
                    ) f
                ), '[]'
            ) AS ""MemberFichiers"",
            COALESCE(
                (
                    SELECT json_agg(row_to_json(a))
                    FROM (
                        SELECT
                            ma.""Id"",
                            ma.""PartiePrenantId"",
                            ma.""Email"",
                            ma.""RoleIds"",
                            ma.""ObjectIds"",
                            -- Get role names as comma-separated string
                            CASE 
                                WHEN ma.""RoleIds"" IS NOT NULL AND ma.""RoleIds"" != '' THEN
                                    (
                                        SELECT string_agg(r.""Intitule"", ',')
                                        FROM unnest(string_to_array(ma.""RoleIds"", ',')::uuid[]) AS role_id
                                        LEFT JOIN ""Roles"" r ON r.""Id"" = role_id
                                        WHERE r.""Intitule"" IS NOT NULL
                                    )
                                ELSE NULL
                            END AS ""RoleNames"",
                            -- Get commune names as comma-separated string
                            CASE 
                                WHEN ma.""ObjectIds"" IS NOT NULL AND ma.""ObjectIds"" != '' THEN
                                    (
                                        SELECT string_agg(c.""Libelle"", ',')
                                        FROM unnest(string_to_array(ma.""ObjectIds"", ',')::uuid[]) AS object_id
                                        LEFT JOIN ""Communes"" c ON c.""Id"" = object_id
                                        WHERE c.""Libelle"" IS NOT NULL
                                    )
                                ELSE NULL
                            END AS ""CommuneNames""
                        FROM ""MemberAccounts"" ma
                        WHERE ma.""MemberId"" = m.""Id""
                    ) a
                ), '[]'
            ) AS ""MemberAccounts""
        FROM ""Members"" m
        WHERE m.""Id"" = @Id
";
        using var connection = sqlConnectionFactory.GetOpenConnection();

        var result = await connection.QuerySingleOrDefaultAsync<GetMemberSingleDtoRaw>(sql, new { request.Id });

        if (result == null) return null;

        // Deserialize MemberFichiers
        var memberFichiers = !string.IsNullOrEmpty(result.MemberFichiers)
            ? JsonSerializer.Deserialize<List<MemberFichierDto>>(result.MemberFichiers)
            : new List<MemberFichierDto>();

        // Deserialize MemberAccounts as raw then map
        var rawAccounts = !string.IsNullOrEmpty(result.MemberAccounts)
            ? JsonSerializer.Deserialize<List<MemberAccountDtoRaw>>(result.MemberAccounts)
            : new List<MemberAccountDtoRaw>();

        var memberAccounts = rawAccounts.Select(account => new MemberAccountDto
        {
            Id = account.Id,
            PartiePrenantId = account.PartiePrenantId,
            Email = account.Email,
            RoleIds = !string.IsNullOrEmpty(account.RoleIds)
                ? account.RoleIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(Guid.Parse).ToList()
                : new List<Guid>(),
            ObjectIds = !string.IsNullOrEmpty(account.ObjectIds)
                ? account.ObjectIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(Guid.Parse).ToList()
                : new List<Guid>(),
            // Add the new properties for names
            RoleNames = !string.IsNullOrEmpty(account.RoleNames)
                ? account.RoleNames.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                : new List<string>(),
            CommuneNames = !string.IsNullOrEmpty(account.CommuneNames)
                ? account.CommuneNames.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                : new List<string>()
        }).ToList();

        var member = new GetMemberSingleDto
        {
            Id = result.Id,
            Nom = result.Nom,
            Prenom = result.Prenom,
            KeycloakAccountId = result.KeycloakAccountId,
            DateNaissance = result.DateNaissance,
            Email = result.Email,
            NodeId = result.NodeId,
            PhoneNumber = result.PhoneNumber,
            Username = result.Username,
            NumeroIdentification = result.NumeroIdentification,
            Status = result.Status,
            Sexe = result.Sexe,
            TypeIdentification = result.TypeIdentification,
            MemberFichiers = memberFichiers,
            MemberAccounts = memberAccounts
        };

        return member;
    }
}