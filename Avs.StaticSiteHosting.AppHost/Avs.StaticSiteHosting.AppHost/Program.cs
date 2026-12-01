var builder = DistributedApplication.CreateBuilder(args);

var databaseName = builder.Configuration["Parameters:database_name"];
if (string.IsNullOrEmpty(databaseName))
{
    throw new InvalidOperationException("Database name is required.");
}

var dbUsername = builder.AddParameter("db-username");
var dbPassword = builder.AddParameter("db-password", secret: true);
var rbUsername = builder.AddParameter("rb-username");
var rbPassword = builder.AddParameter("rb-password", secret: true);

var mongo = builder.AddMongoDB("mongo", 27017, dbUsername, dbPassword)
    .WithImageTag("8.2")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume();

var mongoDb = mongo.AddDatabase(databaseName);
var genaiDb = mongo.AddDatabase("GenAiApi");
var rabbitMq = builder.AddRabbitMQ("AvsBroker", rbUsername, rbPassword, 55720)
    .WithManagementPlugin()
    .WithEndpoint("management", endpoint => endpoint.Port = 15672);
    //.WithLifetime(ContainerLifetime.Persistent);


var redis = builder.AddRedis("avs-redis");

var customRouteApi = builder
    .AddBunApp("custom-route-api", "../../Avs.StaticSiteHosting.CustomRouteApi", "index.ts")
    .WithEnvironment("MONGODB_CONNECTION_STRING", mongoDb)
    .WithEnvironment("RABBITMQ_CONNECTION_STRING", rabbitMq)
    .WithHttpEndpoint(port: 3032, env: "SERVICE_PORT")
    .WaitFor(mongoDb)
    .WaitFor(rabbitMq);

var ollama = builder.AddOllama("ollama", port: 11434)
    .WithDataVolume();

var coderModel = ollama.AddModel("qwen2.5-coder:14b");

var genaiApi = builder.AddDotnetProject("avs-staticsitehosting-genaiapi", "../../Avs.StaticSiteHosting.GenAiApi/Avs.StaticSiteHosting.GenAiApi.csproj")
    .WithReference(genaiDb, connectionName: "mongo")
    .WithReference(redis)
    .WaitFor(genaiDb)
    .WaitFor(redis)
    .WaitFor(coderModel);

builder.AddDotnetProject("avs-staticsitehosting-datamigrator", "../../Avs.StaticSiteHosting.DataMigrator/Avs.StaticSiteHosting.DataMigrator.csproj")
    .WithReference(mongoDb, connectionName: "mongo")
    .WaitFor(mongoDb);

var dashboard = builder.AddDotnetProject("avs-staticsitehosting-web", "../../Avs.StaticSiteHosting/Avs.StaticSiteHosting.Web.csproj")
    .WithReference(mongoDb, connectionName: "mongo")
    .WaitFor(mongoDb)
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq)
    .WithReference(genaiApi);

builder.AddDotnetProject("avs-staticsitehosting-contentagent", "../../Avs.StaticSiteHosting.ContentAgent/Avs.StaticSiteHosting.ContentAgent.csproj")
    .WithReference(genaiApi)
    .WithReference(rabbitMq)
    .WithReference(dashboard)
    .WaitFor(genaiApi)
    .WaitFor(dashboard)
    .WaitFor(rabbitMq);

builder.AddDotnetProject("avs-staticsitehosting-contenthost", "../../Avs.StaticSiteHosting.ContentHost/Avs.StaticSiteHosting.ContentHost.csproj")
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq)
    .WithReference(dashboard)
    .WithEnvironment("CUSTOM_ROUTE_API_URL", customRouteApi.GetEndpoint("http"))
    .WaitFor(dashboard)
    .WaitFor(customRouteApi)
    .WithReference(genaiApi);

builder.Build().Run();
