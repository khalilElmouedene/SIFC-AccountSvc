using Sifc.AccountSvc.Domain.MembersAggregate;
using Sifc.AlfrescoSvc;

namespace Sifc.AccountSvc.Application.Features.Members.DownloadMemberFile;

public record DownloadMemberFileCommand(Guid Id, string FileId) : ICommand<DownloadMemberFileDto>;

internal class DownloadPersonnePhysiqueFileCommandHandler : IRequestHandler<DownloadMemberFileCommand, DownloadMemberFileDto>
{
    private readonly IMemberRepository _personneRepository;
    private readonly IAlfrescoService _alfrescoService;

    public DownloadPersonnePhysiqueFileCommandHandler(IMemberRepository personnePhysiqueRepository, IAlfrescoService alfrescoService)
    {
        _personneRepository = personnePhysiqueRepository;
        _alfrescoService = alfrescoService;
    }

    public async Task<DownloadMemberFileDto> Handle(DownloadMemberFileCommand request, CancellationToken cancellationToken)
    {
        // Get the demande
        var demande = await _personneRepository.FindByIdAsync(MemberId.FromValue(request.Id), cancellationToken);
        if (demande == null)
        {
            throw new NotFoundException($"PesonnePhysique with ID {request.Id} not found");
        }

        // Find the specific file
        var fichier = demande.MemberFichiers.FirstOrDefault(f => f.NodeId == request.FileId);
        if (fichier == null)
        {
            throw new NotFoundException($"File with ID {request.FileId} not found in demande {request.Id}");
        }


        try
        {
            // Download file from Alfresco
            using var fileStream = await _alfrescoService.DownloadFileAsync(request.FileId);
            using var memoryStream = new MemoryStream();
            await fileStream.CopyToAsync(memoryStream, cancellationToken);

            // Process the filename
            var shortFileName = RemoveGuidFromFileName(fichier.FileName);
            var finalFileName = shortFileName.Contains('_')
                ? shortFileName.Substring(shortFileName.IndexOf('_') + 1)
                : shortFileName;

            // Return the file information
            return new DownloadMemberFileDto
            {
                Content = memoryStream.ToArray(),
                FileName = finalFileName,
                MimeType = DetermineMimeType(finalFileName)
            };
        }
        catch (Exception ex)
        {
            throw new Exception($"Error downloading file {fichier.FileName}", ex);
        }
    }

    private string RemoveGuidFromFileName(string fileName)
    {
        var parts = fileName.Split('_', 2);
        return parts.Length > 1 ? parts[1] : fileName;
    }

    private string DetermineMimeType(string fileName)
    {
        // Add more mime types as needed
        var extension = Path.GetExtension(fileName).ToLower();
        return extension switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".txt" => "text/plain",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            _ => "application/octet-stream"
        };
    }
}

