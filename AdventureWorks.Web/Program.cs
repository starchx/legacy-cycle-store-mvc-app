using AdventureWorks.Application;
using AdventureWorks.Infrastructure;
using AdventureWorks.Infrastructure.Data;
using AdventureWorks.Web;
using AdventureWorks.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddWebServices();

var app = builder.Build();

// Initialize database
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();
    await initialiser.MigrateAsync();
    await initialiser.SeedAsync();
}

// Configure the HTTP request pipeline
app.UseExceptionHandler(_ => { });

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();

// Map endpoints
app.MapEndpoints();

// Health check
app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

app.Run();

public partial class Program { }

