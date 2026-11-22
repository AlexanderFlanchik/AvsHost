using System.Text;
using System.Text.Json;
using Avs.Messaging.Contracts;
using Avs.Messaging.Core;
using Avs.StaticSiteHosting.ContentAgent.Models;
using Avs.StaticSiteHosting.Shared.AI;
using Avs.StaticSiteHosting.Shared.Contracts;

namespace Avs.StaticSiteHosting.ContentAgent.Services;

public class SiteContentWorker(
    IConfiguration configuration, 
    ICompletionService completionService,
    DashboardClient dashboardClient,
    IMessagePublisher messagePublisher,
    ILogger<SiteContentWorker> logger) : ConsumerBase<ContentGenerationTaskRequested>
{
    protected override async Task Consume(MessageContext<ContentGenerationTaskRequested> messageContext)
    {
        var step = messageContext.Message;
        var stepMessageId = MessageIdHelper.GenerateMessageId();
        
        try
        {
            await messagePublisher.PublishAsync(new ContentGenerationStateChanged(
                step.UserId,
                stepMessageId,
                messageContext.Message.UploadSessionId,
                ContentGenerationState.Started,
                WorkerType.Plan,
                messageContext.Message.RequestId, $"Start processing '{step.JobName}'..."));
            
            var request = CreateRequest(step.JobInstructions, step.TaskDetails);

            var stepResponse = await completionService.RequestCompletionAsync(request);
            if (stepResponse.Choices.Length == 0)
            {
                throw new InvalidOperationException("No LLM response messages received.");
            }

            var resultPayload = stepResponse.Choices.First().Message.Content
                                ?? throw new InvalidOperationException("LLM response payload is empty");

            var result = JsonSerializer.Deserialize<StepResponse>(resultPayload, JsonSettingsHelper.CamelCaseSettings)!;
           
            await UploadFilesAsync(stepMessageId, result, step);
        }
        catch (Exception ex)
        {
            if (ex is JsonException je)
            {
                logger.LogError(je, "Invalid JSON payload for step response");
            }
            else
            {
                logger.LogError(ex, "Error creating content");
            }
            
            await SendErrorAsync(step.UserId, stepMessageId, step.UploadSessionId, step.RequestId);

            throw;
        }
    }

    private OpenAiCompletionRequest CreateRequest(string instructions, string? details)
    {
        var workerModel = configuration.GetValue<string>("Models:siteWorker") 
                          ?? throw new InvalidOperationException("Models:siteWorker cannot be null.");
        var workerPrompt = configuration.GetValue<string>("Prompts:siteWorker")
                           ?? throw new InvalidOperationException("Prompts:siteWorker cannot be null.");
        
        return new OpenAiCompletionRequest()
        {
            Model = workerModel,
            Stream = false,
            Messages = 
            [
                new RequestMessage()
                {
                    Role = "system",
                    Content =  string.IsNullOrEmpty(details) ? workerPrompt : $"{workerPrompt} \r\nDetails: {details}"
                },
                new RequestMessage()
                {
                    Role = "user",
                    Content = instructions
                }
            ]
        };
    }

    private async Task UploadFilesAsync(string stepMessageId, StepResponse result, ContentGenerationTaskRequested step)
    {
        var uploadedFiles = new List<GeneratedFile>();
        if (!string.IsNullOrEmpty(result.Html))
        {
            var uploadResult = await UploadAsyncInternal(result.Html, result.PageName);
            if (!uploadResult.Success)
            {
                return;
            }
            
            uploadedFiles.Add(new GeneratedFile(result.PageName, Encoding.UTF8.GetByteCount(result.Html)));
        }

        string contentFileBase = result.PageName.Substring(result.PageName.LastIndexOf('.') + 1);
        if (!string.IsNullOrEmpty(result.Css))
        {
            var cssFileName = $"{contentFileBase}.css";
            var uploadResult = await UploadAsyncInternal(result.Css, cssFileName);
            
            if (!uploadResult.Success)
            {
                return;
            }
            
            uploadedFiles.Add(new GeneratedFile(cssFileName, Encoding.UTF8.GetByteCount(result.Css)));
        }

        if (!string.IsNullOrEmpty(result.JsContent))
        {
            var jsFileName = $"{contentFileBase}.js";
            var uploadResult = await UploadAsyncInternal(result.JsContent, jsFileName);
            if (!uploadResult.Success)
            {
                return;
            }

            uploadedFiles.Add(new GeneratedFile(jsFileName, Encoding.UTF8.GetByteCount(result.JsContent)));
        }
        
        await messagePublisher.PublishAsync(new ContentGenerationStateChanged(      
                step.UserId,                                                            
                stepMessageId,                                                          
                step.UploadSessionId,                                                   
                ContentGenerationState.Completed,                                       
                WorkerType.Task,                                                        
                step.RequestId,
                "",
                MessageOperation.Delete));                                                                   

        await messagePublisher.PublishAsync(new ContentGenerationTaskCompleted(
                step.UserId,
                stepMessageId,
                step.RequestId, 
                uploadedFiles.ToArray(),
                step.UploadSessionId,
                step.DestinationPath));

        return;

        async Task<FilesUploadResponse> UploadAsyncInternal(string content, string fileName)
        {
            try
            {
                await dashboardClient.CreateSiteContentAsync(content, fileName, step.DestinationPath,
                    step.UploadSessionId);
                
                logger.LogInformation(
                    "Site content worker task completed. Job ID: {jobId}, content file name: '{contentFileName}'",
                    step.RequestId, fileName);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Site content worker task failed. Job ID: {jobId}, content file name: '{contentFileName}'",
                    step.RequestId, fileName);

                await SendErrorAsync(step.UserId, stepMessageId, step.UploadSessionId, step.RequestId, $"Unable to upload file '{fileName}'");
                
                return FilesUploadResponse.Fail($"Failed to upload {fileName}");
            }
            
            return FilesUploadResponse.Ok();
        }
    }

    private Task SendErrorAsync(string userId, string stepMessageId, string uploadSessionId, Guid requestId, string? errorDetails = null)
    {
        return messagePublisher.PublishAsync(
            new ContentGenerationStateChanged(
                userId,
                stepMessageId, uploadSessionId, 
                ContentGenerationState.Failed, 
                WorkerType.Task, 
                requestId, 
                errorDetails));
    }
    
    private record FilesUploadResponse(string? Error = null)
    {
        public bool Success => Error == null;
        public static FilesUploadResponse Ok() => new();
        public static FilesUploadResponse Fail(string error) => new(error);
    }
}