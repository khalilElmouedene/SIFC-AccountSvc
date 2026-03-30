using Dapper;
using Sifc.AccountSvc.Application.Features.Communes.GetCommune;

namespace Sifc.AccountSvc.Application.Features.Communes.GetAllCommunes;
public record GetAllCommunesQuery(string? Sort, int? Take = 10, int? Skip = 0) : IQuery<PaginatedResponseDto<CommuneDto>>;

internal class GetAllCommunesQueryHandler(
    ISqlConnectionFactory sqlConnectionFactory) : IRequestHandler<GetAllCommunesQuery, PaginatedResponseDto<CommuneDto>>
{
    public async Task<PaginatedResponseDto<CommuneDto>> Handle(GetAllCommunesQuery request, CancellationToken cancellationToken)
    {
        var query = "SELECT COUNT(*) FROM \"Communes\"; " +
            "SELECT \"Commune\".\"Id\" AS \"" + nameof(CommuneDto.Id) + "\", " +
            "       \"Commune\".\"LastModified\" AS \"" + nameof(CommuneDto.LastModifiedOn) + "\", " +
            "       \"Commune\".\"Libelle\" AS \"" + nameof(CommuneDto.Libelle) + "\", " +
            "       \"Commune\".\"Created\" AS \"" + nameof(CommuneDto.CreatedOn) + "\" " +
            "FROM \"Communes\" AS \"Commune\" " +
            "OFFSET @Skip LIMIT @Take;";

        using var connection = sqlConnectionFactory.GetOpenConnection();
        var reader = await connection.QueryMultipleAsync(query, new { skip = request.Skip, take = request.Take });
        int count = await reader.ReadFirstOrDefaultAsync<int>();
        var list = await reader.ReadAsync<CommuneDto>();
        return new PaginatedResponseDto<CommuneDto>(list.ToList(), count);
    }
}