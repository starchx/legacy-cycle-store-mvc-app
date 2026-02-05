using AdventureWorks.Application;
using AdventureWorks.Infrastructure;
using AdventureWorks.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddWebServices();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "AdventureWorks API v1");
        options.RoutePrefix = "api";
    });
}

app.UseHttpsRedirection();

app.MapHealthChecks("/health");

// Map all endpoints
app.MapEndpoints();

app.Run();

// Make the Program class accessible for testing
public partial class Program { }
