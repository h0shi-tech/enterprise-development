using System.Text.Json.Serialization;
using Microsoft.Extensions.Hosting;
using VetClinic.Api.ExceptionHandling;
using VetClinic.Application;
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
builder.Services.AddVetClinicApplication();

builder.AddPostgresClinic("vetclinic");

var app = builder.Build();

app.UseExceptionHandler();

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
