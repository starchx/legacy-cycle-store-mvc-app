using AdventureWorks.Application;
using AdventureWorks.Infrastructure;
using AdventureWorks.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddWebServices();

var app = builder.Build();

// Initialize database in development
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var initialiser = scope.ServiceProvider.GetRequiredService<AdventureWorks.Infrastructure.Data.ApplicationDbContextInitialiser>();
    await initialiser.InitialiseAsync();
    await initialiser.SeedAsync();
}

// Configure the HTTP request pipeline
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger(options =>
    {
        options.RouteTemplate = "api/specification/{documentName}/swagger.json";
    });
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/api/specification/v1/swagger.json", "AdventureWorks API V1");
        options.RoutePrefix = "api";
    });
}

app.UseHttpsRedirection();

// Map health checks
app.MapHealthChecks("/health");

// Map endpoints
app.MapEndpoints();

app.Run();

// Make the implicit Program class public for testing
public partial class Program { }
