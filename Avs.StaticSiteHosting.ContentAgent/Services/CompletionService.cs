using System.Text;
using System.Text.Json;
using Avs.StaticSiteHosting.Shared.AI;

namespace Avs.StaticSiteHosting.ContentAgent.Services;

public interface ICompletionService
{
    /// <summary>
    /// Returns chat completion response
    /// </summary>
    /// <param name="request"><see cref="OpenAiCompletionRequest"/> request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>An async operation that returns a completion response or throws error</returns>
    Task<OpenAiCompletionResponse> RequestCompletionAsync(OpenAiCompletionRequest request, 
        CancellationToken cancellationToken = default);
}

public class CompletionService(HttpClient client) : ICompletionService
{
    public async Task<OpenAiCompletionResponse> RequestCompletionAsync(
        OpenAiCompletionRequest request,
        CancellationToken cancellationToken = default)
    {
        var requestMessage = new HttpRequestMessage(HttpMethod.Post, "/v1/chat/completions");
        using var requestPayload = new StringContent(
            JsonSerializer.Serialize(request, JsonSettingsHelper.CamelCaseSettings),
            Encoding.UTF8, "application/json");
        requestMessage.Content = requestPayload;
            
        using var response = await client.SendAsync(requestMessage, cancellationToken);
        response.EnsureSuccessStatusCode();
            
        await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var responsePayload = await JsonSerializer.DeserializeAsync<OpenAiCompletionResponse>(
            responseStream,
            JsonSettingsHelper.CamelCaseSettings,
            cancellationToken: cancellationToken);
            
        return responsePayload!;
    }
}