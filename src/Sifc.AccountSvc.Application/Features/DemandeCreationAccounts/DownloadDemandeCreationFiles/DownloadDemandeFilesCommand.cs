using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.AlfrescoSvc;
using System.IO.Compression;
namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.DownloadDemandeCreationFiles;
public record DownloadDemandeFilesCommand(Guid Id) : ICommand<FileResultDto>;

internal class DownloadDemandeFilesCommandHandler : IRequestHandler<DownloadDemandeFilesCommand, FileResultDto>
{
    private readonly IDemandeCreationAccountRepository _demandeCreationRepository;
    private readonly IAlfrescoService _alfrescoService;

    public DownloadDemandeFilesCommandHandler(
        IDemandeCreationAccountRepository demandeRepository,
        IAlfrescoService alfrescoService)
    {
        _demandeCreationRepository = demandeRepository;
        _alfrescoService = alfrescoService;
    }

    public async Task<FileResultDto> Handle(DownloadDemandeFilesCommand request, CancellationToken cancellationToken)
    {
        var demande = await _demandeCreationRepository.FindByIdAsync(DemandeCreationAccountId.FromValue(request.Id), cancellationToken);
        if (demande == null)
        {
            throw new Exception($"Demande with ID {request.Id} not found");
        }

        using var memoryStream = new MemoryStream();
        using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
        {
            foreach (var fichier in demande.Fichiers)
            {
                try
                {
                    var fileEntry = archive.CreateEntry(RemoveGuidFromFileName(fichier.FileName));
                    using var entryStream = fileEntry.Open();
                    using var fileStream = await _alfrescoService.DownloadFileAsync(fichier.NodeId);
                    await fileStream.CopyToAsync(entryStream, cancellationToken);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error downloading file {fichier.FileName}", ex);
                }
            }
        }

        // Reset stream position and return result
        memoryStream.Seek(0, SeekOrigin.Begin);
        return new FileResultDto
        {
            Content = memoryStream.ToArray(),
            ContentType = "application/zip",
            FileName = $"Demande_{demande.NumDemandeCreation}_Files.zip"
        };
    }

    private string RemoveGuidFromFileName(string fileName)
    {
        var parts = fileName.Split('_', 2);
        return parts.Length > 1 ? parts[1] : fileName;
    }
}