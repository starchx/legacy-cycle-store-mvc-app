using AdventureWorks.Application;
using AdventureWorks.Infrastructure;
using AdventureWorks.Infrastructure.Data;
using AdventureWorks.Web.Endpoints;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// Add API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add exception handling
builder.Services.AddExceptionHandler<AdventureWorks.Web.Infrastructure.ExceptionHandlingMiddleware>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    
    // Initialize database in development
    using var scope = app.Services.CreateScope();
    var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();
    await initialiser.MigrateAsync();
    await initialiser.SeedAsync();
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();

// Serve static files (CSS, JS, images)
app.UseStaticFiles();

// Map root endpoint to serve index.html
app.MapGet("/", async (HttpContext context) =>
{
    context.Response.ContentType = "text/html; charset=utf-8";
    await context.Response.SendFileAsync(Path.Combine(app.Environment.WebRootPath, "index.html"));
})
.WithTags("Home")
.WithOpenApi()
.WithName("Home")
.WithDescription("Unicorn Bike Rentals home page");

// Map health check endpoint
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy" }))
    .WithTags("Health")
    .WithOpenApi();

// Map all endpoint groups
var endpointGroupType = typeof(EndpointGroupBase);
var assembly = Assembly.GetExecutingAssembly();

var endpointGroupTypes = assembly.GetExportedTypes()
    .Where(t => t.IsSubclassOf(endpointGroupType));

foreach (var type in endpointGroupTypes)
{
    if (Activator.CreateInstance(type) is EndpointGroupBase instance)
    {
        instance.Map(app);
    }
}

app.Run();

// Make the implicit Program class public so test projects can access it
public partial class Program { }
