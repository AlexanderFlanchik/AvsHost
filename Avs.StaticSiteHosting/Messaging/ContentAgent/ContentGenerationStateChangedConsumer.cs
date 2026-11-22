using System.Text.Json;
using System.Threading.Tasks;
using Avs.Messaging.Contracts;
using Avs.Messaging.Core;
using Avs.StaticSiteHosting.Shared.Contracts;
using Avs.StaticSiteHosting.Web.Services.ContentAgent;
using Microsoft.Extensions.Logging;

namespace Avs.StaticSiteHosting.Web.Messaging.ContentAgent;

public class ContentGenerationStateChangedConsumer(IUiNotificationService notificationService, ILogger<ContentGenerationStateChangedConsumer> logger)
    : ConsumerBase<ContentGenerationStateChanged>
{
    protected override Task Consume(MessageContext<ContentGenerationStateChanged> messageContext)
    {
        var @event = messageContext.Message;
        logger.LogInformation("ContentGenerationStateChanged event received {eventJson}",
            JsonSerializer.Serialize(@event));
        
        return notificationService.SendNotificationAsync(
                @event.UserId,
                @event.MessageId,
                @event.UploadSessionId,
                @event.Operation.GetValue(),
                @event.Details,
                @event.State.ToString()
            );
    }
}