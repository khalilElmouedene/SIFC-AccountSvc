using Sifc.AccountSvc.Api.Controllers.AggentsCommunals;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetAllDemandeCreationAccounts;
using Sifc.AccountSvc.Application.Features.Members.ChangerStatusMember;
using Sifc.AccountSvc.Application.Features.Members.CreateMember;
using Sifc.AccountSvc.Application.Features.Members.DeleteMember;
using Sifc.AccountSvc.Application.Features.Members.DownloadMemberFile;
using Sifc.AccountSvc.Application.Features.Members.GetAllMembers;
using Sifc.AccountSvc.Application.Features.Members.GetMember;
using Sifc.AccountSvc.Application.Features.Members.GetMemberByEmailOuNumTelephone;
using Sifc.AccountSvc.Application.Features.Members.GetMemberByKeycloakId;
using Sifc.AccountSvc.Application.Features.Members.GetMembersWithCommunalRoles;
using Sifc.AccountSvc.Application.Features.Members.GetMembrebyCurrentUser;
using Sifc.AccountSvc.Application.Features.Members.GetMembreByCodeRole;
using Sifc.AccountSvc.Application.Features.Members.UpdateMember;
using Sifc.Application.Exceptions;

namespace Sifc.AccountSvc.Api.Controllers.Members;
[Route("api/v1/[controller]")]
[ApiController]
public class MembersController(ILogger<MembersController> logger) : ApiControllerBase
{
    #region start

    /// <summary>
    /// Gets all Members with optional filters.
    /// </summary>
    /// <param name="request">The request containing filter parameters.</param>
    /// <returns>A paginated list of Members.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedResponseDto<GetMemberDto>>> GetAggentsCommunals(
        [FromQuery] GetAllMembersQuery request)
    {
        logger.LogInformation("Getting all members filter");
        var member = await Mediator.Send(request);
        return Ok(member);
    }

    /// <summary>
    /// Gets the details of a specific Member by ID.
    /// </summary>
    /// <param name="id">The ID of the Member.</param>
    /// <returns>The details of the specified Member.</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetMemberDto>> GetMemberDetails(Guid id)
    {
        var memberDto = await Mediator.Send(new GetMemberByIdQuery(id));
        return Ok(memberDto);
    } 
    
    /// <summary>
    /// Gets the details of a specific Member by CurrentUser.
    /// </summary>
    /// <returns>The details of the specified Member.</returns>
    [HttpGet("GetByCurrentUser")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MembereCommuneDto>> GetMemberByCurrentUser()
    {
        var memberDto = await Mediator.Send(new GetMemberByCurrentUserQuery());
        return Ok(memberDto);
    }


    [HttpGet("GetMemberByEmailOuNumTelephone")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult<PaginatedResponseDto<DemandeCreationAccountDto>>>
        GetMemberByEmailOuNumTelephone([FromQuery] GetMemberWithEmailOrNumRequest request)
    {
        var result = await Mediator.Send(new GetMemberByEmailOuNumTelephoneQuery(request.Email, request.Num));
        return Ok(result);
    }

    /// <summary>
    /// Creates a new Member.
    /// </summary>
    /// <param name="request">The request containing the details of the Member to create.</param>
    /// <returns>The ID of the created Member.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult<Guid>> CreateMember([FromForm] CreateMemberCommand request)
    {
        var aggentsCommunalId = await Mediator.Send(request);
        return Ok(aggentsCommunalId);
    }

    /// <summary>
    /// Updates an existing Member.
    /// </summary>
    /// <param name="request">The request containing the updated details of the Member.</param>
    /// <returns>No content.</returns>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult> UpdateMember([FromBody] UpdateMemberCommand request)
    {
        await Mediator.Send(request);
        return NoContent();
    }

    /// <summary>
    /// Deletes an existing Member by ID.
    /// </summary>
    /// <param name="id">The ID of the Member to delete.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult> DeleteMember(Guid id)
    {
        await Mediator.Send(new DeleteMemberCommand(id));
        return NoContent();
    }


    [HttpPut("ChangeStatus/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult> ChangeStatus(Guid id)
    {
        await Mediator.Send(new ChangerStatusMember(id));
        return NoContent();
    }


    [HttpGet("communal-roles")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedResponseDto<GetMemberDto>>> GetMembersWithCommunalRoles(
    [FromQuery] GetMembersWithCommunalRolesQuery request)
    {
        logger.LogInformation("Getting members with communal roles (SECRETAIRE_COMMUNAL, AGENT_COMMUNAL, MAIRE)");
        var members = await Mediator.Send(request);
        return Ok(members);
    }


    [HttpGet("{id}/files/{fileId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DownloadFile(
        [FromRoute] Guid id,
        [FromRoute] string fileId)
    {
        try
        {
            var result = await Mediator.Send(new DownloadMemberFileCommand(id, fileId));
            return File(
                result.Content,
                result.MimeType,
                result.FileName);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("by-keycloak/{keycloakId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetMemberDto>> GetMemberByKeycloakId(string keycloakId)
    {
        var memberDto = await Mediator.Send(new GetMemberByKeycloakIdQuery(keycloakId));
        return Ok(memberDto);
    }
    #endregion
}
