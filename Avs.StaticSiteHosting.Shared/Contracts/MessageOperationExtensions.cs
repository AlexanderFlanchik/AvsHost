namespace Avs.StaticSiteHosting.Shared.Contracts;

public static class MessageOperationExtensions
{
    public static string GetValue(this MessageOperation operation)
    {
        return operation.ToString().ToLowerInvariant();
    }
}