using System.Text.Json;
using Avs.Messaging.Contracts;
using Avs.Messaging.Core;
using Avs.StaticSiteHosting.ContentAgent.Models;
using Avs.StaticSiteHosting.Shared.AI;
using Avs.StaticSiteHosting.Shared.Contracts;

namespace Avs.StaticSiteHosting.ContentAgent.Services;

public class PlanWorker(
    ICompletionService completionService,
    IMessagePublisher messagePublisher,
    ILogger<PlanWorker> logger, 
    IConfiguration configuration) : ConsumerBase<ContentGenerationPlanRequested>
{
    protected override async Task Consume(MessageContext<ContentGenerationPlanRequested> messageContext)
    {
        logger.LogInformation("Plan worker started, JobID: {jobId}", messageContext.Message.RequestId);
        string planMessageId = MessageIdHelper.GenerateMessageId();

        try
        {
            await messagePublisher.PublishAsync(new ContentGenerationStateChanged(
                messageContext.Message.UserId,
                planMessageId,
                messageContext.Message.UploadSessionId,
                ContentGenerationState.Started,
                WorkerType.Plan,
                messageContext.Message.RequestId, $"Thinking, generating a plan..."));

            var jobRequest = messageContext.Message;
            var plannerPrompt = configuration.GetValue<string>("Prompts:planner") ??
                                throw new InvalidOperationException("Prompts:planner cannot be null.");

            var plannerModel = configuration.GetValue<string>("Models:planner") ??
                               throw new InvalidOperationException("Prompts:planner cannot be null.");

            var request = CreateRequest(plannerModel, plannerPrompt, jobRequest.UserInstructions);
            var response = await completionService.RequestCompletionAsync(request);

            if (!response.Choices.Any() || response.Choices.All(m => string.IsNullOrEmpty(m.Message.Content)))
            {
                throw new InvalidOperationException("Empty response from LLM");
            }

            var responseContent = response.Choices[0].Message.Content;
            var steps = JsonSerializer.Deserialize<PlannerStep[]>(responseContent!,
                            JsonSettingsHelper.CamelCaseSettings)
                        ?? throw new InvalidOperationException("Invalid step response returned from LLM");

            if (steps.Length == 0)
            {
                await messagePublisher.PublishAsync(new ContentGenerationStateChanged(
                    messageContext.Message.UserId,
                    planMessageId,
                    messageContext.Message.UploadSessionId,
                    ContentGenerationState.Completed,
                    WorkerType.Plan,
                    messageContext.Message.RequestId,
                    $"Sorry, I cannot create tasks from your request. Please give me more details"));
                
                return;
            }

            foreach (var step in steps)
            {
                logger.LogInformation("[Job #{jobId}] - scheduling step {step}", jobRequest.RequestId,
                    step.ContentName);
                var stepInitiated = new ContentGenerationTaskRequested(
                    messageContext.Message.UserId,
                    jobRequest.RequestId,
                    step.ContentName,
                    step.Instructions,
                    jobRequest.UploadSessionId,
                    step.Details,
                    step.DestinationPath);

                await messagePublisher.PublishAsync(stepInitiated);
            }

            await messagePublisher.PublishAsync(new ContentGenerationStateChanged(
                messageContext.Message.UserId,
                planMessageId,
                messageContext.Message.UploadSessionId,
                ContentGenerationState.Completed,
                WorkerType.Plan,
                messageContext.Message.RequestId,
                $"{steps.Count()} tasks created"));
        }
        catch (Exception ex)
        {
            await messagePublisher.PublishAsync(
                new ContentGenerationStateChanged(
                    messageContext.Message.UserId,
                    MessageIdHelper.GenerateMessageId(),
                    messageContext.Message.UploadSessionId,
                    ContentGenerationState.Failed,
                    WorkerType.Plan,
                    messageContext.Message.RequestId,
                    "Unable to generate content generation tasks"));

            logger.LogError(ex, "Error while processing site content generation plan for JobID: {jobId}", messageContext.Message.RequestId);
            throw;
        }
        finally
        {
            await messagePublisher.PublishAsync(new ContentGenerationStateChanged(
                messageContext.Message.UserId,
                planMessageId,
                messageContext.Message.UploadSessionId,
                ContentGenerationState.Completed,
                WorkerType.Plan,
                messageContext.Message.RequestId,
                null,
                MessageOperation.Delete));
            logger.LogInformation("Plan worker task {jobId} completed", messageContext.Message.RequestId);
        }
    }
    
    private static OpenAiCompletionRequest CreateRequest(string model, string system, string userInstructions)
    {
        return new OpenAiCompletionRequest()
        {
            Model =  model,
            Messages = [
                new RequestMessage()
                {
                    Role = "system",
                    Content = system
                },
                new RequestMessage()
                {
                    Role = "user",
                    Content = userInstructions
                }
            ],
            Stream = false
        };
    }
}