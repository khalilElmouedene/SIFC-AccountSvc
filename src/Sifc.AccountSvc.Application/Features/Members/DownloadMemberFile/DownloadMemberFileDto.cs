namespace Sifc.AccountSvc.Application.Features.Members.DownloadMemberFile;

public class DownloadMemberFileDto
{
    public byte[] Content { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MimeType { get; set; }
}
