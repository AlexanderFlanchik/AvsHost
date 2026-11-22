using System.Text;

namespace Avs.StaticSiteHosting.ContentAgent.Services;

public class DashboardClient(HttpClient client)
{
    public async Task CreateSiteContentAsync(
        string content,
        string fileName,
        string? destinationPath,
        string uploadSessionId,
        CancellationToken cancellationToken = default)
    {
        string uploadUrl = $"api/contentupload?uploadSessionId={uploadSessionId}";
        if (!string.IsNullOrEmpty(destinationPath))
        {
            uploadUrl = $"{uploadUrl}&destinationPath={destinationPath}";    
        }
        
        using var request = new HttpRequestMessage(HttpMethod.Post, uploadUrl);
        using var requestBody = new MultipartFormDataContent();
        
        var contentBuffer = Encoding.UTF8.GetBytes(content);
        requestBody.Add(new ByteArrayContent(contentBuffer, 0, contentBuffer.Length), "ContentFile", fileName);
        request.Content = requestBody;
        
        var response = await client.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException(error);
        }
    }
}