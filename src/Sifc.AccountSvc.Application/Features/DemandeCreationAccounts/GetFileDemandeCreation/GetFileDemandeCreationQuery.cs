using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.AlfrescoSvc;
namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetFileDemandeCreation;
public record GetFileDemandeQuery(Guid DemandeId, string NodeId) : IQuery<FileDto>;


internal class GetFileDemandeQueryHandler : IRequestHandler<GetFileDemandeQuery, FileDto>
{
    private readonly IMapper _mapper;
    private readonly IDemandeCreationAccountRepository _repository;
    private readonly IAlfrescoService _alfrescoService;

    public GetFileDemandeQueryHandler(IMapper mapper, IDemandeCreationAccountRepository repository, IAlfrescoService alfrescoService)
    {
        _mapper = mapper;
        _repository = repository;
        _alfrescoService = alfrescoService;

    }

    public async Task<FileDto> Handle(GetFileDemandeQuery request, CancellationToken cancellationToken)
    {
        var demandeId = new DemandeCreationAccountId(request.DemandeId);

        var entity = await _repository.FindByIdAsync(demandeId, cancellationToken);

        if (entity == null)
        {
            throw new NotFoundException(nameof(DemandeCreationAccountId), demandeId);
        }

        // Find the specific file
        var fichier = entity.Fichiers.FirstOrDefault(f => f.NodeId == request.NodeId);
        if (fichier == null)
        {
            throw new NotFoundException($"File with ID {request.NodeId} not found in demande {request.DemandeId}");
        }

        try
        {
            // Download file from Alfresco
            var fileStream = await _alfrescoService.GetFileAsBase64Async(fichier.NodeId);



            return new FileDto
            {
                DemandeCreationId = request.DemandeId,
                FileAsBase64 = fileStream
            };
        }
        catch (Exception ex)
        {
            throw new Exception($"Error downloading file {fichier.FileName}", ex);
        }
    }
}
