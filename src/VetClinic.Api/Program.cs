using System.Text.Json.Serialization;
using Microsoft.Extensions.Hosting;
using VetClinic.Api.ExceptionHandling;
using VetClinic.Application;
using VetClinic.Infrastructure.Kafka;
using VetClinic.Infrastructure.Postgres;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

var clientOrigin = builder.Configuration["Client:Origin"];
if (!string.IsNullOrWhiteSpace(clientOrigin))
{
    builder.Services.AddCors(options =>
        options.AddDefaultPolicy(policy =>
            policy.SetIsOriginAllowed(origin =>
                    string.Equals(origin, clientOrigin, StringComparison.OrdinalIgnoreCase)
                    || (Uri.TryCreate(origin, UriKind.Absolute, out var uri) && uri.IsLoopback))
                .AllowAnyHeader()
                .AllowAnyMethod()));
}
builder.Services.AddVetClinicApplication();

builder.AddPostgresClinic("vetclinic");

builder.AddKafkaConsumer("kafka");

var app = builder.Build();

app.UseExceptionHandler();

if (!string.IsNullOrWhiteSpace(clientOrigin))
{
    app.UseCors();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsEnvironment("Testing"))
{
    app.UseHttpsRedirection();
    await app.Services.MigrateClinicDatabaseAsync();
}

app.MapControllers();
app.MapDefaultEndpoints();
app.Run();
