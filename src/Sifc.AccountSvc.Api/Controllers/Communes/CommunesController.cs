using Sifc.AccountSvc.Application.Features.Communes.GetAllCommunes;
using Sifc.AccountSvc.Application.Features.Communes.GetCommune;

namespace Sifc.AccountSvc.Api.Controllers.Communes;
[Route("api/v1/[controller]")]
[ApiController]
public class CommunesController(ILogger<CommunesController> logger) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedResponseDto<CommuneDto>>> GetCommunes([FromQuery] GetAllCommunesRequest request)
    {
        logger.LogInformation("Getting all commnes filter");
        var communes = await Mediator.Send(new GetAllCommunesQuery(request.Sort, request.Take, request.Skip));
        return Ok(communes);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CommuneDto>> GetCommuneDetails(Guid id)
    {
        var communesDetails = await Mediator.Send(new GetCommuneByIdQuery(id));
        return Ok(communesDetails);
    }
}
