var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres");

var database = postgres.AddDatabase("vetclinic");
var kafka = builder.AddKafka("kafka");

var api = builder.AddProject<Projects.VetClinic_Api>("api", "http")
    .WithReference(database)
    .WithReference(kafka)
    .WaitFor(database)
    .WaitFor(kafka);

var client = builder.AddProject<Projects.VetClinic_Client>("client", "http")
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints();

api.WithEnvironment("Client__Origin", client.GetEndpoint("http"));

var generationEnabled = !bool.TryParse(
    builder.Configuration["Generation:Enabled"],
    out var configuredGenerationEnabled)
    || configuredGenerationEnabled;

if (generationEnabled)
{
    builder.AddProject<Projects.VetClinic_Generator>("generator")
        .WithReference(kafka)
        .WaitFor(kafka);
}

builder.Build().Run();
