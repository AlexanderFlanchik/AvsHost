using System.Text.Json;

namespace Avs.StaticSiteHosting.ContentAgent;

public class JsonSettingsHelper
{
    public static readonly JsonSerializerOptions CamelCaseSettings =
        new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
}