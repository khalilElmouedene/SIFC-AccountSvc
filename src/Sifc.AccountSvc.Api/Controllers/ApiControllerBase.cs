using Microsoft.AspNetCore.Authorization;

namespace Sifc.AccountSvc.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
//[Authorize]
public class ApiControllerBase : ControllerBase
{
    private ISender _mediator = null!;

    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();
}
