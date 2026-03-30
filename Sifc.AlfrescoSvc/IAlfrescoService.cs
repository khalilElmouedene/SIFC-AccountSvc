using Microsoft.AspNetCore.Http;

namespace Sifc.AlfrescoSvc;


public interface IAlfrescoService
{
    Task<string> CreateMemberFolderAsync(string folderName);
    Task<string> CreateDemandeFolderAsync(string folderName);
    Task<string> UploadFileAsync(string folderId, IFormFile file);

    Task<Stream> DownloadFileAsync(string nodeId);
    Task<string> GetFileAsBase64Async(string nodeId);
    Task<string> DeleteFolderAsync(string folderId);

}
