using System;
using System.Threading.Tasks;
using Avs.Messaging.Contracts;
using Avs.StaticSiteHosting.Shared.Contracts;
using Avs.StaticSiteHosting.Web.DTOs;

namespace Avs.StaticSiteHosting.Web.Services.ContentAgent;

public interface IContentTaskPublisher
{
    Task<CreateContentTaskResponse> ScheduleContentTaskAsync(CreateContentTask job);
}

public class ContentTaskPublisher(IMessagePublisher publisher) : IContentTaskPublisher
{
    public async Task<CreateContentTaskResponse> ScheduleContentTaskAsync(CreateContentTask job)
    {
        var taskId = Guid.NewGuid();
        var @event = new ContentGenerationPlanRequested(
            job.UserId,
            taskId,
            job.UserInstructions,
            job.UploadSessionId);
        
        await publisher.PublishAsync(@event);
        
        return new CreateContentTaskResponse() { JobId = taskId };
    }
}