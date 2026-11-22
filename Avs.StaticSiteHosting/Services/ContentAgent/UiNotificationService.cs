using System.Threading.Tasks;
using Avs.StaticSiteHosting.Shared.Contracts;
using Avs.StaticSiteHosting.Web.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Avs.StaticSiteHosting.Web.Services.ContentAgent;

public interface IUiNotificationService
{
    Task SendNotificationAsync(
        string userId,
        string messageId,
        string uploadSessionId,
        string messageType,
        string content,
        string status);

    Task OnUploadCompletedAsync(
        string userId,
        string messageId,
        string uploadSessionId,
        string destinationPath,
        GeneratedFile[] files);
}

public class UiNotificationService(
    IHubContext<ChatAgentHub, IChatAgentClient> hubContext) : IUiNotificationService
{
    public Task SendNotificationAsync(
        string userId,
        string messageId,
        string uploadSessionId,
        string messageType,
        string content,
        string status)
    {
        return hubContext.Clients.User(userId).OnMessageReceived(
            new ServiceMessage(
                messageId, 
                messageType, 
                "assistant", 
                status, 
                content, 
                uploadSessionId));
    }

    public Task OnUploadCompletedAsync(string userId, string messageId, string uploadSessionId, string destinationPath, GeneratedFile[] files)
    {
        return hubContext.Clients.User(userId).OnUploadCompleted(
            new OnUploadCompleted(messageId, uploadSessionId, files));
    }
}