using System.Net;
using System.Net.Http.Json;
using AdventureWorks.Application.Features.Products.Commands.CreateProduct;
using AdventureWorks.Web.AcceptanceTests.Common;
using FluentAssertions;

namespace AdventureWorks.Web.AcceptanceTests.Endpoints;

public class ProductsEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductsEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetProducts_ShouldReturnOk_WhenProductsExist()
    {
        // Arrange - First create a product
        var createCommand = new CreateProductCommand
        {
            Name = "Test Product for GET",
            ProductNumber = "TP-GET-001",
            Color = "Red",
            StandardCost = 100.00m,
            ListPrice = 150.00m,
            Size = "M",
            ProductSubcategoryId = 1,
            SafetyStockLevel = 10,
            ReorderPoint = 5
        };

        var createResponse = await _client.PostAsJsonAsync("/api/products", createCommand);
        createResponse.EnsureSuccessStatusCode();

        // Act - Get all products
        var response = await _client.GetAsync("/api/products");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CreateProduct_ShouldReturnCreated_WhenValidProductProvided()
    {
        // Arrange
        var command = new CreateProductCommand
        {
            Name = "New Test Product",
            ProductNumber = "NTP-001",
            Color = "Blue",
            StandardCost = 120.00m,
            ListPrice = 180.00m,
            Size = "L",
            ProductSubcategoryId = 1,
            SafetyStockLevel = 15,
            ReorderPoint = 8
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/products", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CreateProduct_ShouldReturnBadRequest_WhenInvalidProductProvided()
    {
        // Arrange - Invalid product with empty name
        var command = new CreateProductCommand
        {
            Name = "", // Invalid - empty name
            ProductNumber = "INV-001",
            StandardCost = 100.00m,
            ListPrice = 150.00m,
            SafetyStockLevel = 10,
            ReorderPoint = 5
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/products", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetProductById_ShouldReturnNotFound_WhenProductDoesNotExist()
    {
        // Act
        var response = await _client.GetAsync("/api/products/99999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteProduct_ShouldReturnNoContent_WhenProductExists()
    {
        // Arrange - Create a product first
        var createCommand = new CreateProductCommand
        {
            Name = "Product to Delete",
            ProductNumber = "PTD-001",
            StandardCost = 100.00m,
            ListPrice = 150.00m,
            SafetyStockLevel = 10,
            ReorderPoint = 5
        };

        var createResponse = await _client.PostAsJsonAsync("/api/products", createCommand);
        createResponse.EnsureSuccessStatusCode();
        
        var createdId = await createResponse.Content.ReadFromJsonAsync<int>();

        // Act - Delete the product
        var deleteResponse = await _client.DeleteAsync($"/api/products/{createdId}");

        // Assert
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify product is deleted
        var getResponse = await _client.GetAsync($"/api/products/{createdId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
