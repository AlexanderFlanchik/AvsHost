using System.Threading.Tasks;
using Avs.StaticSiteHosting.Web.DTOs;
using Avs.StaticSiteHosting.Web.Services.ContentAgent;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Avs.StaticSiteHosting.Web.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class ContentAgentController(ILogger<ContentAgentController> logger) : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Publish(CreateContentTask request, IContentTaskPublisher publisher)
    {
        request.UserId = User.FindFirst(AuthSettings.UserIdClaim)?.Value;
        
        var job = await publisher.ScheduleContentTaskAsync(request);
        var jobResponse = new CreateContentTaskResponse() { JobId = job.JobId };
        
        logger.LogInformation($"Publishing content task {jobResponse.JobId} - done.");
        
        return Accepted(jobResponse);
    }
}