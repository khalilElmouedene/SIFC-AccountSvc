using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Sifc.AlfrescoSvc.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Sifc.AlfrescoSvc;

public class AlfrescoService : IAlfrescoService
{
    private readonly HttpClient _httpClient;
    private readonly AlfrescoSettings _alfrescoSettings;
    public AlfrescoService(HttpClient httpClient, IOptions<AlfrescoSettings> alfrescoSettings)
    {
        _httpClient = httpClient;
        _alfrescoSettings = alfrescoSettings.Value;
        ConfigureHttpClient();

    }
    private void ConfigureHttpClient()
    {
        var authToken = Encoding.ASCII.GetBytes($"{_alfrescoSettings.Username}:{_alfrescoSettings.Password}");
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<string> UploadFileAsync(string folderId, Stream fileStream, string fileName, string contentType)
    {
        var multipartContent = new MultipartFormDataContent();
        var fileContent = new StreamContent(fileStream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        multipartContent.Add(fileContent, "filedata", fileName);

        var fileMetadata = new
        {
            name = fileName,
            nodeType = "cm:content"
        };

        var metadataContent = new StringContent(
            JsonSerializer.Serialize(fileMetadata),
            System.Text.Encoding.UTF8,
            "application/json"
        );
        multipartContent.Add(metadataContent, "metadata");

        var response = await _httpClient.PostAsync(
            $"alfresco/api/-default-/public/alfresco/versions/1/nodes/{folderId}/children",
            multipartContent
        );

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AlfrescoNodeResponse>();
        return result?.Entry.Id ?? throw new Exception("Failed to get node ID from Alfresco response");
    }

    public async Task<string> CreateMemberFolderAsync(string folderName)
    {
        return await CreateFolderAsync(folderName, _alfrescoSettings.ParentMemberFolderId);
    }
    public async Task<string> CreateDemandeFolderAsync(string folderName)
    {
        return await CreateFolderAsync(folderName, _alfrescoSettings.ParentFolderId);
    }

    private async Task<string> CreateFolderAsync(string folderName, string parentFolderId)
    {
        var requestContent = new StringContent(
            JsonSerializer.Serialize(new { name = folderName, nodeType = "cm:folder" }),
            Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync($"alfresco/api/-default-/public/alfresco/versions/1/nodes/{parentFolderId}/children", requestContent);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Folder creation failed. Status Code: {response.StatusCode}, Response: {errorContent}");
        }

        var responseContent = await response.Content.ReadAsStringAsync();
        JsonElement jsonResponse;

        try
        {
            jsonResponse = JsonSerializer.Deserialize<JsonElement>(responseContent);
        }
        catch (JsonException ex)
        {
            throw new Exception("Failed to deserialize the response content.", ex);
        }

        if (jsonResponse.TryGetProperty("entry", out JsonElement entryElement) &&
            entryElement.TryGetProperty("id", out JsonElement idElement))
        {
            var folderId = idElement.GetString();
            if (string.IsNullOrEmpty(folderId))
            {
                throw new Exception("Folder ID is null or empty.");
            }
            return folderId;
        }

        throw new Exception("Unexpected response format: 'entry' or 'id' property not found.");
    }

    public async Task<string> DeleteFolderAsync(string folderId)
    {
        var response = await _httpClient.DeleteAsync(
            $"alfresco/api/-default-/public/alfresco/versions/1/nodes/{folderId}"
        );

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Folder deletion failed. Status Code: {response.StatusCode}, Response: {errorContent}");
        }

        return folderId;
    }

    public async Task<string> UploadFileAsync(string folderId, IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("No file uploaded.");

        // Sanitize filename to avoid potential issues
        // Sanitize filename to avoid potential issues
        var sanitizedFileName = SanitizeFileName(DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_") + file.FileName);
        var requestContent = new MultipartFormDataContent();
        var fileContent = new StreamContent(file.OpenReadStream());
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

        // Add additional parameters to handle potential conflicts
        requestContent.Add(fileContent, "filedata", sanitizedFileName);
        requestContent.Add(new StringContent("false"), "overwrite"); // Optional: control overwriting

        try
        {
            var response = await _httpClient.PostAsync(
                $"alfresco/api/-default-/public/alfresco/versions/1/nodes/{folderId}/children",
                requestContent);

            // More detailed error handling
                if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($" Status: {response.StatusCode}. Error: {errorContent}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();

            // Parse response with more robust error handling
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var uploadResponse = JsonSerializer.Deserialize<UploadResponse>(responseContent, options);

            return uploadResponse?.Entry?.Id ?? throw new Exception("Unable to extract node ID");
        }
        catch (HttpRequestException ex)
        {
            throw new HttpRequestException($"Upload error: {ex.Message}");

        }
    }


 
    public async Task<Stream> DownloadFileAsync(string nodeId)
    {
        var response = await _httpClient.GetAsync(
           $"alfresco/api/-default-/public/alfresco/versions/1/nodes/{nodeId}/content?attachment=true"
        );

        if (!response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Failed to download file. Status: {response.StatusCode}, Content: {content}");
        }
        return await response.Content.ReadAsStreamAsync();
    }


    public async Task<string> GetFileAsBase64Async(string nodeId)
    {
        try
        {
            // Download the file content as a stream
            var fileStream = await DownloadFileAsync(nodeId);

            // Convert stream to byte array
            using (var memoryStream = new MemoryStream())
            {
                await fileStream.CopyToAsync(memoryStream);
                var fileBytes = memoryStream.ToArray();

                // Convert byte array to Base64 string
                return Convert.ToBase64String(fileBytes);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to retrieve file as Base64. Node ID: {nodeId}. Error: {ex.Message}", ex);
        }
    }
    private string SanitizeFileName(string fileName)
    {
        var maxLength = 255; // Or whatever the limit is for Alfresco file names
        var sanitizedFileName = new string(fileName
            .Where(x => !Path.GetInvalidFileNameChars().Contains(x))
            .ToArray());

        // Truncate if the name is too long
        if (sanitizedFileName.Length > maxLength)
        {
            sanitizedFileName = sanitizedFileName.Substring(0, maxLength);
        }

        return sanitizedFileName;
    }

    // Response model to match Alfresco API
    public class UploadResponse
    {
        public UploadEntry Entry { get; set; }
    }

    public class UploadEntry
    {
        public string Id { get; set; }
    }
}

