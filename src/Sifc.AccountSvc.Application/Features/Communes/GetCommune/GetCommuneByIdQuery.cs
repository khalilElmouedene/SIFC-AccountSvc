using Dapper;

namespace Sifc.AccountSvc.Application.Features.Communes.GetCommune;

public record GetCommuneByIdQuery(Guid Id) : IQuery<CommuneDto>;

internal class GetCommuneByIdQueryHandler(ISqlConnectionFactory sqlConnectionFactory) : IRequestHandler<GetCommuneByIdQuery, CommuneDto>
{

    public async Task<CommuneDto> Handle(GetCommuneByIdQuery request, CancellationToken cancellationToken)
    {
        const string sql = @"
            SELECT 
                c.""Id"" AS ""Id"",
                c.""Libelle"" AS ""Libelle"",
                c.""Created"" AS ""CreatedOn"",
                c.""LastModified"" AS ""LastModifiedOn""
            FROM ""Communes"" c
            WHERE c.""Id"" = @Id";

        using var connection = sqlConnectionFactory.GetOpenConnection();
        var communeDto = await connection.QuerySingleOrDefaultAsync<CommuneDto>(
            sql,
            new { Id = request.Id });

        if (communeDto == null)
        {
            throw new NotFoundException($"Commune with ID {request.Id} not found.");
        }

        return communeDto;
    }
}
