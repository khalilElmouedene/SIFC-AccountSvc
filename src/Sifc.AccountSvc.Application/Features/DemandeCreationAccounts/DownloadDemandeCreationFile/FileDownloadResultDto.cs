namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.DownloadDemandeCreationFile;
public class FileDownloadResultDto
{
    public byte[] Content { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MimeType { get; set; }
}

