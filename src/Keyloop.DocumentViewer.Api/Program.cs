using System.Text.Json.Serialization;
using Keyloop.DocumentViewer.Application.Interfaces;
using Keyloop.DocumentViewer.Application.Services;
using Keyloop.DocumentViewer.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Structured JSON logging.

builder.Logging.ClearProviders();

builder.Logging.AddJsonConsole(options =>
{
    options.IncludeScopes = true;
    options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
    options.UseUtcTimestamp = true;
});

// Dependency injection validation.

builder.Host.UseDefaultServiceProvider(
    (context, options) =>
    {
        options.ValidateScopes = true;
        options.ValidateOnBuild = true;
    });

// Controllers and JSON configuration.

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

builder.Services.AddOpenApi();

builder.Services.AddProblemDetails();

// Application services.

builder.Services.AddScoped<
    IDocumentAggregationService,
    DocumentAggregationService>();

// Infrastructure services.

builder.Services.AddInfrastructure(
    builder.Configuration,
    builder.Environment.ContentRootPath);

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();

// Include request correlation information.

app.Use(async (context, next) =>
{
    string traceId =
        System.Diagnostics.Activity.Current?
            .TraceId.ToString()
        ?? context.TraceIdentifier;

    context.Response.Headers["X-Trace-Id"] = traceId;

    await next();
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health");

app.MapControllers();

app.Run();

public partial class Program
{
}