namespace Avs.StaticSiteHosting.ContentAgent.Services;

public static class MessageIdHelper
{
    public static string GenerateMessageId() => Guid.NewGuid().ToString("N");
}