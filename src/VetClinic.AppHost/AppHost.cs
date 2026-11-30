var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume("vetclinic-postgres-data");

var database = postgres.AddDatabase("vetclinic");

builder.AddProject<Projects.VetClinic_Api>("api")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();
