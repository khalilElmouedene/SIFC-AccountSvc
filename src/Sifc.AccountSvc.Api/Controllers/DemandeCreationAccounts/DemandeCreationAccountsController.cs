using Microsoft.AspNetCore.Authorization;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.AccepterDemande;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.CreateDemandeAccountPersonneMoralCommunal;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.CreateDemandeAccountPersonneMorale;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.CreateDemandeAccountPersonnePhysique;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.CreateDemandeAccountPersonnePhysiqueCommunal;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.DownloadDemandeCreationFile;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.DownloadDemandeCreationFiles;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetAllDemandeCreationAccounts;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetDemandeCeationAccountByEmailOrCniOrNumeroIdentification;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetDemandeCreationAccountById;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetDemandeCreationAccountByKeycloakAccountId;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetDemandeCreationAccountByNumDemande;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetFileDemandeCreation;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.ModifierMotPasseAccount;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.RefuseeDemande;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.UpdateDemandeAccountPersonneMorale;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.UpdateDemandeAccountPersonnePhysique;
using Sifc.Application.Exceptions;

namespace Sifc.AccountSvc.Api.Controllers.DemandeCreationAccounts;

/// <summary>
/// Contrôleur pour gérer les demandes de création de compte.
/// </summary>
/// <remarks>
/// Initialise une nouvelle instance de la classe <see cref="DemandeCreationAccountsController"/>.
/// </remarks>
/// <param name="logger">Instance de <see cref="ILogger{DemandeCreationAccountsController}"/> pour la journalisation.</param>
[Route("api/v1/[controller]")]
[ApiController]
public class DemandeCreationAccountsController(ILogger<DemandeCreationAccountsController> logger) : ApiControllerBase
{
    private const long MaxFileSize = 5 * 1024 * 1024; // 5 Mo

    /// <summary>
    /// Obtient une liste paginée de demandes de création de compte.
    /// </summary>
    /// <param name="request">Requête contenant les critères de filtrage et de pagination.</param>
    /// <returns>Une liste paginée de demandes de création de compte.</returns>
    [HttpGet("")]
    [ProducesResponseType(typeof(PaginatedResponseDto<DemandeCreationAccountDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult<PaginatedResponseDto<DemandeCreationAccountDto>>> GetDemandes([FromQuery] GetDemandeCreationAccountsRequest request)
    {
        var result = await Mediator.Send(new DemandeCreationAccountsQuery(request.Sort, request.Take, request.Skip, request.Status, request.Type, request.CreatedBy, request.KeycloakAccountId, request.SearchTerm));
        return Ok(result);
    }
    
    /// <summary>
    /// Obtient une liste paginée de demandes de création de compte.
    /// </summary>
    /// <param name="request">Requête contenant les critères de filtrage et de pagination.</param>
    /// <returns>Une liste paginée de demandes de création de compte.</returns>
    [HttpGet("GetByEmailOrCniOrNumeroIdentification")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult<PaginatedResponseDto<DemandeCreationAccountDto>>> 
        GetDemandeCeationAccountByEmailOrCniOrNumeroIdentificationCommand([FromQuery] GetDemandeCreationAccountsWithEmailOrCniOrNumRequest request)
    {
        var result = await Mediator.Send(new GetDemandeCeationAccountByEmailOrCniOrNumeroIdentificationCommand(request.Email, request.NumeroIdentification));
        return Ok(result);
    }

    /// <summary>
    /// Obtient une demande de création de compte par son identifiant.
    /// </summary>
    /// <param name="id">Identifiant de la demande de création de compte.</param>
    /// <returns>La demande de création de compte correspondante.</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(DemandeCreationAccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult<DemandeCreationAccountDto>> GetDemandeById(Guid id)
    {
        var result = await Mediator.Send(new GetDemandeCreationAccountByIdQuery(id));
        return Ok(result);
    }

    [HttpGet("GetByCurrentUser")]
    [ProducesResponseType(typeof(DemandeCreationAccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult<DemandeCreationAccountDto>> GetDemandeByKeycloakAccountId()
    {
        var query = new GetDemandeCreationAccountByKeycloakAccountIdQuery();
        var result = await Mediator.Send(query);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }


    /// <summary>
    /// Crée une nouvelle demande de création de compte pour une personne physique.
    /// </summary>
    /// <param name="command">Commande contenant les informations de la demande de création de compte.</param>
    /// <returns>L'identifiant de la demande de création de compte créée.</returns>
    [AllowAnonymous]
    [HttpPost("CreateDemandeAccountPersonnePhysique")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> CreateDemandeAccountPersonnePhysique([FromForm] CreateDemandeAccountPersonnePhysiqueCommande command)
    {
        if (command.Files.Any(file => file.File.Length > MaxFileSize))
        {
            return BadRequest("La taille de chaque fichier ne doit pas dépasser 5 Mo.");
        }
        var result = await Mediator.Send(command);
        return Ok(result);
    }
    
    /// <summary>
    /// Crée une nouvelle demande de création de compte pour une personne physique.
    /// </summary>
    /// <param name="command">Commande contenant les informations de la demande de création de compte.</param>
    /// <returns>L'identifiant de la demande de création de compte créée.</returns>
    [HttpPost("CreateDemandeAccountPersonnePhysiqueCommunal")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> CreateDemandeAccountPersonnePhysiqueCommunalCommand([FromBody] CreateDemandeAccountPersonnePhysiqueCommunalCommand request)
    {
        var result = await Mediator.Send(request);
        return Ok(result);
    }
    
    /// <summary>
    /// Crée une nouvelle demande de création de compte pour une personne physique.
    /// </summary>
    /// <param name="command">Commande contenant les informations de la demande de création de compte.</param>
    /// <returns>L'identifiant de la demande de création de compte créée.</returns>
    [HttpPost("CreateDemandeAccountPersonneMoralCommunal")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> CreateDemandeAccountPersonneMoralCommunal([FromBody] CreateDemandeAccountPersonneMoralCommunalCommand request)
    {
        var result = await Mediator.Send(request);
        return Ok(result);
    }

    /// <summary>
    /// Crée une nouvelle demande de création de compte pour une personne morale.
    /// </summary>
    /// <param name="command">Commande contenant les informations de la demande de création de compte.</param>
    /// <returns>L'identifiant de la demande de création de compte créée.</returns>
    [AllowAnonymous]
    [HttpPost("CreateDemandeAccountPersonneMorale")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> CreateDemandeAccountPersonneMorale([FromForm] CreateDemandeAccountPersonneMoraleCommande command)
    {
        if (command.Files.Any(file => file.File.Length > MaxFileSize))
        {
            return BadRequest("La taille de chaque fichier ne doit pas dépasser 5 Mo.");
        }
        var result = await Mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Accepte une demande de création de compte.
    /// </summary>
    /// <param name="command">Commande contenant l'identifiant de la demande de création de compte.</param>
    /// <returns>L'identifiant de la demande de création de compte acceptée.</returns>
    [HttpPost("AccepterDemande")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> AccepterDemande([FromBody] AccepterDemandeCommande command)
    {
        var result = await Mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Refuse une demande de création de compte.
    /// </summary>
    /// <param name="command">Commande contenant l'identifiant de la demande de création de compte et le motif du refus.</param>
    /// <returns>L'identifiant de la demande de création de compte refusée.</returns>
    [HttpPost("RefuseeDemande")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> RefuseeDemande([FromBody] RefuseeDemandeCommande command)
    {
        var result = await Mediator.Send(command);
        return Ok(result);
    }


    /// <summary>
    /// Obtient une demande de création de compte par son numéro de demande.
    /// </summary>
    /// <param name="numDemandeCreation">Numéro de la demande de création de compte.</param>
    /// <returns>La demande de création de compte correspondante.</returns>
    [AllowAnonymous]
    [HttpGet("GetByNumDemande/{numDemandeCreation}")]
    [ProducesResponseType(typeof(DemandeCreationAccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<ActionResult<DemandeCreationAccountDto>> GetDemandeByNumDemande(string numDemandeCreation)
    {
        var result = await Mediator.Send(new GetDemandeCreationAccountByNumDemandeQuery(numDemandeCreation));
        return Ok(result);
    }

    /// <summary>
    /// Met à jour les informations d'une demande de création de compte pour une personne morale.
    /// </summary>
    /// <param name="command">Commande contenant les informations mises à jour de la demande de création de compte.</param>
    /// <returns>Unité de résultat.</returns>
    [AllowAnonymous]
    [HttpPut("UpdateDemandeAccountPersonneMorale")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> UpdateDemandeAccountPersonneMorale([FromForm] UpdateDemandeAccountPersonneMoraleCommande command)
    {
        if (command.Files.Any(file => file.File.Length > MaxFileSize))
        {
            return BadRequest("La taille de chaque fichier ne doit pas dépasser 5 Mo.");
        }
        await Mediator.Send(command);
        return Ok();
    }

    /// <summary>
    /// Met à jour les informations d'une demande de création de compte pour une personne physique.
    /// </summary>
    /// <param name="command">Commande contenant les informations mises à jour de la demande de création de compte.</param>
    /// <returns>Unité de résultat.</returns>
    [AllowAnonymous]
    [HttpPut("UpdateDemandeAccountPersonnePhysique")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> UpdateDemandeAccountPersonnePhysique([FromForm] UpdateDemandeAccountPersonnePhysiqueCommande command)
    {
        if (command.Files.Any(file => file.File.Length > MaxFileSize))
        {
            return BadRequest("La taille de chaque fichier ne doit pas dépasser 5 Mo.");
        }
        await Mediator.Send(command);
        return Ok();
    }

    /// <summary>
    /// Modifie le mot de passe d'un utilisateur.
    /// </summary>
    /// <param name="command">Commande contenant l'identifiant de la demande, l'identifiant Keycloak de l'utilisateur et le nouveau mot de passe.</param>
    /// <returns>Un booléen indiquant si la modification a réussi.</returns>
    [HttpPost("ModifierMotPasse")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesDefaultResponseType]
    public async Task<IActionResult> ModifierMotPasse([FromBody] ModifierMotPasseAccountCommande command)
    {
        try
        {
            var result = await Mediator.Send(command);
            return Ok(result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }



    /// <summary>
    /// Télécharge tous les fichiers associés à une demande de création de compte.
    /// </summary>
    /// <param name="demandeId">Identifiant de la demande de création de compte.</param>
    /// <returns>Les fichiers associés à la demande de création de compte.</returns>
    [HttpGet("{demandeId}/files")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FileResultDto>> DownloadFiles([FromRoute] Guid demandeId)
    {
        var result = await Mediator.Send(new DownloadDemandeFilesCommand(demandeId));
        return File(result.Content, result.ContentType, result.FileName);
    }


    /// <summary>
    /// Télécharge un fichier spécifique associé à une demande de création de compte.
    /// </summary>
    /// <param name="demandeId">Identifiant de la demande de création de compte.</param>
    /// <param name="fileId">Identifiant du fichier à télécharger.</param>
    /// <returns>Le fichier demandé.</returns>
    [HttpGet("{demandeId}/files/{fileId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DownloadFile(
        [FromRoute] Guid demandeId,
        [FromRoute] string fileId)
    {
        try
        {
            var result = await Mediator.Send(new DownloadDemandeFileCommand(demandeId, fileId));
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
    [HttpGet("{demandeCreationId}/GetFile/{nodeId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FileDto>> GetFileDemande(
       [FromRoute] Guid demandeCreationId,
       [FromRoute] string nodeId)
    {
        var result = await Mediator.Send(new GetFileDemandeQuery(demandeCreationId, nodeId));
        return Ok(result);
    }
}
