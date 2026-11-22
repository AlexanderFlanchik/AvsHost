namespace Avs.StaticSiteHosting.ContentAgent.Models;

public class StepResponse
{
    public string PageName { get; set; } = null!;
    public string? Html { get; set; }
    public string? Css  { get; set; }
    public string? JsContent { get; set; }
}