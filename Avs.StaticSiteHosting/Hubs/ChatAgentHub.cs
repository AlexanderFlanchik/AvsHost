using System.Threading.Tasks;
using Avs.StaticSiteHosting.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Avs.StaticSiteHosting.Web.Hubs;

[Authorize]
public class ChatAgentHub : Hub<IChatAgentClient> 
{
}

public interface IChatAgentClient
{
    Task OnMessageReceived(ServiceMessage serviceMessage);
    Task OnUploadCompleted(OnUploadCompleted onUploadCompleted);
}

public record ServiceMessage(
    string MessageId,
    string MessageType,
    string Role,
    string Status,
    string Content,
    string UploadSessionId);
    
public record OnUploadCompleted(
    string MessageId,
    string UploadSessionId,
    GeneratedFile[] Files);