using System.Threading.Tasks;
using Avs.Messaging.Contracts;
using Avs.Messaging.Core;
using Avs.StaticSiteHosting.Shared.Contracts;
using Avs.StaticSiteHosting.Web.Services.ContentAgent;
using Microsoft.Extensions.Logging;

namespace Avs.StaticSiteHosting.Web.Messaging.ContentAgent;

public class ContentGenerationTaskCompletedConsumer(
        IUiNotificationService uiNotificationService,
        ILogger<ContentGenerationTaskCompletedConsumer> logger
    ) : ConsumerBase<ContentGenerationTaskCompleted>
{
    protected override Task Consume(MessageContext<ContentGenerationTaskCompleted> messageContext)
    {
        var @event = messageContext.Message;
        logger.LogInformation("Request ID: {RequestId}, content step job completed", @event.RequestId);
        foreach (var file in @event.ContentFiles)
        {
            logger.LogInformation("{file} created", file);
        }

        return uiNotificationService.OnUploadCompletedAsync(
            @event.UserId, 
            @event.MessageId, 
            @event.UploadSessionId,
            @event.DestinationPath,
            @event.ContentFiles);
    }
}