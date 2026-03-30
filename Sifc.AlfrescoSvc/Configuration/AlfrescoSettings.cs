namespace Sifc.AlfrescoSvc.Configuration;
public class AlfrescoSettings
{
    public required string BaseUrl { get; set; }
    public required string Username { get; set; }
    public required string Password { get; set; }
    public required string ParentFolderId { get; set; }
    public required string ParentMemberFolderId { get; set; }

}
