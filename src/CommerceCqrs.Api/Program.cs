using System.Text.Json.Serialization;
using CommerceCqrs.Api.Endpoints;
using CommerceCqrs.Api.Middleware;
using CommerceCqrs.Application;
using CommerceCqrs.Application.Common.Behaviors;
using CommerceCqrs.Infrastructure;
using CommerceCqrs.Infrastructure.Persistence;
using CommerceCqrs.Infrastructure.Persistence.Seeding;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);

// Source-generated Mediator v3 with explicit pipeline behavior order:
// 1. Logging -> 2. FluentValidation -> 3. Distributed Memory Cache -> 4. Cache Invalidation
builder.Services.AddMediator(options =>
{
    options.Namespace = "CommerceCqrs.Api.Mediator";
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.Assemblies = [typeof(ApplicationAssemblyMarker).Assembly];
    options.PipelineBehaviors =
    [
        typeof(LoggingPipelineBehavior<,>),
        typeof(ValidationPipelineBehavior<,>),
        typeof(CachingPipelineBehavior<,>),
        typeof(CacheInvalidationPipelineBehavior<,>)
    ];
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Ensure SQLite schema exists and seed relational data on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.EnsureCreatedAsync();

    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync();
}

app.MapHealthChecks("/health");
app.MapApiEndpoints();

app.Run();

namespace CommerceCqrs.Api
{
    public partial class Program;
}
