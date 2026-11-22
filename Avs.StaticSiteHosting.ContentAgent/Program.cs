using System.Net.Http.Headers;
using Avs.Messaging;
using Avs.Messaging.RabbitMq;
using Avs.StaticSiteHosting.ContentAgent.Services;
using Avs.StaticSiteHosting.Shared.AI;
using Avs.StaticSiteHosting.Shared.Common;
using Avs.StaticSiteHosting.Shared.Contracts;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddStaticSiteOptions(builder.Configuration);
builder.Services.AddHttpClient<ICompletionService, CompletionService>((_, client) =>
{
    client.BaseAddress = new Uri("https+http://avs-staticsitehosting-genaiapi");
    client.Timeout = TimeSpan.FromSeconds(120);
});

builder.Services.AddHttpClient<DashboardClient>((sp, client) =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var accessToken = configuration.GetValue<string>("DashboardAccessToken") 
                      ?? throw new Exception("Invalid configuration, no 'DashboardAccessToken' found");
    
    client.BaseAddress = new Uri("https+http://avs-staticsitehosting-web");
    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    client.Timeout = TimeSpan.FromSeconds(60);
});

builder.Services.AddMessaging(options =>
{
    options.AddConsumer<PlanWorker>();
    options.AddConsumer<SiteContentWorker>();
    options.UseRabbitMq(cfg =>
    {
        var rabbitMqSettings = builder.Configuration.GetSection("RabbitMQSettings").Get<RabbitMqSettings>()!;
        cfg.Host = rabbitMqSettings.Host;
        cfg.Port = rabbitMqSettings.Port;
        
        cfg.ConfigureExchangeOptions<ContentGenerationPlanRequested>(x => x.IsQueueExclusive = true);
        cfg.ConfigureExchangeOptions<ContentGenerationTaskRequested>(x => x.IsQueueExclusive = true);
        cfg.ConfigureExchangeOptions<ContentGenerationStateChanged>(x => x.IsExchangeDurable = false);
        cfg.ConfigureExchangeOptions<ContentGenerationTaskCompleted>(x => x.IsExchangeDurable = false);
    });
});

var app = builder.Build();

app.MapDefaultEndpoints();

app.MapGet("/", () => "Content Agent Service is running...");
app.MapGet("/test-genai", async (ICompletionService completionService, HttpContext context) =>
{
    var llmRequest = new OpenAiCompletionRequest()
    {
        Model = "ollama/gpt-oss:120b-cloud",
        Messages = new[]
        {
            new RequestMessage()
            {
                Role = "user",
                Content = "Who are you?"
            }
        },
        Stream = false
    };

    var result = await completionService.RequestCompletionAsync(llmRequest);
    return result.Choices.Length == 0 ?
        Results.InternalServerError("No response returned") :
        Results.Ok(result.Choices[0].Message.Content);
});

app.Run();
