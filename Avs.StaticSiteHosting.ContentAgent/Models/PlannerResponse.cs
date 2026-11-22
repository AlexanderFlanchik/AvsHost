namespace Avs.StaticSiteHosting.ContentAgent.Models;

public class PlannerStep
{
    public string ContentName { get; set; } = null!;
    public string? DestinationPath { get; set; }
    public string Instructions { get; set; } = null!;
    public string? Details { get; set; }
}