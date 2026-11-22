using System;

namespace Avs.StaticSiteHosting.Web.DTOs;

public class CreateContentTask
{
    public string UserId { get; set; }
    public string UserInstructions { get; set; } = null!;
    public string UploadSessionId { get; set; }
}

public class CreateContentTaskResponse
{
    public Guid JobId { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}