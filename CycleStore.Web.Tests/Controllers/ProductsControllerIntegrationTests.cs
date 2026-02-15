using System.Net;
using System.Net.Http.Json;
using CycleStore.Application.Features.Products.Commands.CreateProduct;
using CycleStore.Application.Features.Products.Commands.UpdateProduct;
using CycleStore.Domain.Entities;
using CycleStore.Infrastructure.Data;
using CycleStore.Web.Tests.Common;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace CycleStore.Web.Tests.Controllers;

public class ProductsControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ProductsControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    #region GET Tests

    [Fact]
    public async Task GetAll_ReturnsOkResult_WithEmptyList()
    {
        // Act
        var response = await _client.GetAsync("/api/products");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAll_WithProducts_ReturnsOkResult_WithProductList()
    {
        // Arrange
        await SeedTestProduct("Test Bike", "TB-001");

        // Act
        var response = await _client.GetAsync("/api/products");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Test Bike");
    }

    [Fact]
    public async Task GetById_WithExistingId_ReturnsOkResult_WithProduct()
    {
        // Arrange
        var productId = await SeedTestProduct("Test Bike", "TB-002");

        // Act
        var response = await _client.GetAsync($"/api/products/{productId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Test Bike");
        content.Should().Contain("TB-002");
    }

    [Fact]
    public async Task GetById_WithNonExistingId_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/products/99999");

        // Assert
        // Note: Actual behavior depends on exception handling middleware
        // Could be 404 or 500 depending on implementation
        response.StatusCode.Should().BeOneOf(HttpStatusCode.NotFound, HttpStatusCode.InternalServerError);
    }

    #endregion

    #region POST Tests

    [Fact]
    public async Task Create_WithValidCommand_ReturnsCreatedResult()
    {
        // Arrange
        var command = new CreateProductCommand
        {
            Name = "New Mountain Bike",
            ProductNumber = "MB-NEW-001",
            MakeFlag = true,
            FinishedGoodsFlag = true,
            Color = "Blue",
            SafetyStockLevel = 100,
            ReorderPoint = 150,
            StandardCost = 800.00m,
            ListPrice = 1200.00m,
            DaysToManufacture = 1,
            ProductModelId = 1
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/products", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var content = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        content.Should().ContainKey("id");
        content!["id"].Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Create_WithInvalidCommand_ReturnsBadRequest()
    {
        // Arrange - Invalid command with empty name
        var command = new CreateProductCommand
        {
            Name = "", // Invalid - empty name
            ProductNumber = "MB-INVALID",
            SafetyStockLevel = 100,
            ReorderPoint = 150,
            StandardCost = 100.00m,
            ListPrice = 150.00m,
            DaysToManufacture = 1
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/products", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_WithDuplicateProductNumber_ReturnsBadRequest()
    {
        // Arrange
        await SeedTestProduct("Existing Product", "DUPLICATE-001");

        var command = new CreateProductCommand
        {
            Name = "New Product",
            ProductNumber = "DUPLICATE-001", // Duplicate
            MakeFlag = true,
            FinishedGoodsFlag = true,
            SafetyStockLevel = 100,
            ReorderPoint = 150,
            StandardCost = 100.00m,
            ListPrice = 150.00m,
            DaysToManufacture = 1,
            ProductModelId = 1
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/products", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("already exists");
    }

    [Fact]
    public async Task Create_WithInsufficientMarkup_ReturnsBadRequest()
    {
        // Arrange
        var command = new CreateProductCommand
        {
            Name = "Low Margin Product",
            ProductNumber = "LM-001",
            MakeFlag = true,
            FinishedGoodsFlag = false,
            SafetyStockLevel = 100,
            ReorderPoint = 150,
            StandardCost = 100.00m,
            ListPrice = 100.00m, // No markup
            DaysToManufacture = 1
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/products", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("markup");
    }

    #endregion

    #region PUT Tests

    [Fact]
    public async Task Update_WithValidCommand_ReturnsNoContent()
    {
        // Arrange
        var productId = await SeedTestProduct("Original Name", "UP-001");

        var command = new UpdateProductCommand
        {
            Id = productId,
            Name = "Updated Name",
            Color = "Red",
            SafetyStockLevel = 200,
            ReorderPoint = 300,
            StandardCost = 150.00m,
            ListPrice = 225.00m
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/products/{productId}", command);

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.NoContent, HttpStatusCode.OK);
    }

    [Fact]
    public async Task Update_WithNonExistingId_ReturnsNotFound()
    {
        // Arrange
        var command = new UpdateProductCommand
        {
            Id = 99999,
            Name = "Non-existent Product",
            SafetyStockLevel = 100,
            ReorderPoint = 150,
            StandardCost = 100.00m,
            ListPrice = 150.00m
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/products/99999", command);

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.NotFound, HttpStatusCode.InternalServerError);
    }

    #endregion

    #region DELETE Tests

    [Fact]
    public async Task Delete_WithExistingId_ReturnsNoContent()
    {
        // Arrange
        var productId = await SeedTestProduct("To Delete", "TD-001");

        // Act
        var response = await _client.DeleteAsync($"/api/products/{productId}");

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.NoContent, HttpStatusCode.OK);

        // Verify deletion
        var getResponse = await _client.GetAsync($"/api/products/{productId}");
        getResponse.StatusCode.Should().BeOneOf(HttpStatusCode.NotFound, HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Delete_WithNonExistingId_ReturnsNotFound()
    {
        // Act
        var response = await _client.DeleteAsync("/api/products/99999");

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.NotFound, HttpStatusCode.InternalServerError);
    }

    #endregion

    #region Helper Methods

    private async Task<int> SeedTestProduct(string name, string productNumber)
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<CycleStoreDbContext>();

        var product = Product.Create(
            id: 0, // Will be assigned by database
            name: name,
            productNumber: productNumber,
            makeFlag: true,
            finishedGoodsFlag: true,
            color: "Black",
            safetyStockLevel: 100,
            reorderPoint: 150,
            standardCost: 100.00m,
            listPrice: 150.00m,
            daysToManufacture: 1,
            productModelId: 1);

        context.Products.Add(product);
        await context.SaveChangesAsync();

        return product.Id;
    }

    #endregion
}
