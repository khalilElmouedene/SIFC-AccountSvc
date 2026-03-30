namespace Sifc.AccountSvc.Api.Controllers.Communes;

public record GetAllCommunesRequest(string? Sort, int? Take = 10, int? Skip = 0);
