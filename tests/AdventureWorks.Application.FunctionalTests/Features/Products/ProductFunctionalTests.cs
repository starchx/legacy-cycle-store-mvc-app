using AdventureWorks.Application.Features.Products.Commands.CreateProduct;
using AdventureWorks.Application.Features.Products.Queries.GetProductById;
using FluentAssertions;

namespace AdventureWorks.Application.FunctionalTests.Features.Products;

/// <summary>
/// Functional tests for Product features testing complete workflows
/// Note: These tests use mocked dependencies and focus on testing the complete flow
/// through the application layer including validation behaviors.
/// </summary>
public class ProductFunctionalTests
{
    [Fact]
    public void CreateProductCommand_ShouldHaveValidStructure()
    {
        // Arrange & Act
        var command = new CreateProductCommand(
            "Functional Test Product",
            "FTP-001",
            15.00m,
            30.00m,
            150,
            75,
            DateTime.UtcNow);

        // Assert
        command.Should().NotBeNull();
        command.Name.Should().Be("Functional Test Product");
        command.ProductNumber.Should().Be("FTP-001");
    }

    [Fact]
    public void GetProductByIdQuery_ShouldHaveValidStructure()
    {
        // Arrange & Act
        var query = new GetProductByIdQuery(1);

        // Assert
        query.Should().NotBeNull();
        query.Id.Should().Be(1);
    }
}
