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
    .AddBunApp("custom-route-api", "../../avs.staticsitehosting.customrouteapi")
    .WithEnvironment("MONGODB_CONNECTION_STRING", mongoDb)
    .WithEnvironment("RABBITMQ_CONNECTION_STRING", rabbitMq)
    .WithHttpEndpoint(port: 3032, env: "SERVICE_PORT")
    .WaitFor(mongoDb)
    .WaitFor(rabbitMq);

var ollama = builder.AddOllama("ollama", port: 11434)
    .WithDataVolume();

var coderModel = ollama.AddModel("qwen2.5-coder:14b");

var genaiApi = builder.AddProject<Projects.Avs_StaticSiteHosting_GenAiApi>("avs-staticsitehosting-genaiapi")
    .WithReference(genaiDb)
    .WithReference(redis)
    .WaitFor(genaiDb)
    .WaitFor(redis)
    .WaitFor(coderModel);

builder.AddProject<Projects.Avs_StaticSiteHosting_DataMigrator>("avs-staticsitehosting-datamigrator")
    .WithReference(mongoDb)
    .WaitFor(mongoDb);

var dashboard = builder.AddProject<Projects.Avs_StaticSiteHosting_Web>("avs-staticsitehosting-web")
    .WithReference(mongoDb)
    .WaitFor(mongoDb)
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq)
    .WithReference(genaiApi);

builder.AddProject<Projects.Avs_StaticSiteHosting_ContentAgent>("avs-staticsitehosting-contentagent")
    .WithReference(genaiApi)
    .WithReference(rabbitMq)
    .WithReference(dashboard)
    .WaitFor(genaiApi)
    .WaitFor(dashboard)
    .WaitFor(rabbitMq);

builder.AddProject<Projects.Avs_StaticSiteHosting_ContentHost>("avs-staticsitehosting-contenthost")
    .WithReference(rabbitMq)
    .WaitFor(rabbitMq)
    .WithReference(dashboard)
    .WithEnvironment("CUSTOM_ROUTE_API_URL", customRouteApi.GetEndpoint("http"))
    .WaitFor(dashboard)
    .WaitFor(customRouteApi)
    .WithReference(genaiApi);

builder.Build().Run();
