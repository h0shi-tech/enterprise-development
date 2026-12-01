var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres");

var database = postgres.AddDatabase("vetclinic");

builder.AddProject<Projects.VetClinic_Api>("api", "http")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();
