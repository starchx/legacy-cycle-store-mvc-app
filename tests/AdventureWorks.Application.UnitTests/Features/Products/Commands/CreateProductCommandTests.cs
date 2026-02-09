using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Features.Products.Commands.CreateProduct;
using AdventureWorks.Domain.Entities;
using FluentAssertions;
using Moq;

namespace AdventureWorks.Application.UnitTests.Features.Products.Commands;

public class CreateProductCommandTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;

    public CreateProductCommandTests()
    {
        _mockContext = new Mock<IApplicationDbContext>();
    }

    [Fact]
    public async Task Handle_ShouldCreateProduct_WhenValidCommand()
    {
        // Arrange
        var command = new CreateProductCommand(
            "Test Product",
            "TP-001",
            10.00m,
            20.00m,
            100,
            50,
            DateTime.UtcNow);

        _mockContext.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new CreateProductCommandHandler(_mockContext.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeGreaterThan(0);
        _mockContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void Command_ShouldHaveCorrectProperties()
    {
        // Arrange
        var name = "Test Product";
        var productNumber = "TP-001";
        var standardCost = 10.00m;
        var listPrice = 20.00m;
        short safetyStockLevel = 100;
        short reorderPoint = 50;
        var sellStartDate = DateTime.UtcNow;

        // Act
        var command = new CreateProductCommand(
            name,
            productNumber,
            standardCost,
            listPrice,
            safetyStockLevel,
            reorderPoint,
            sellStartDate);

        // Assert
        command.Name.Should().Be(name);
        command.ProductNumber.Should().Be(productNumber);
        command.StandardCost.Should().Be(standardCost);
        command.ListPrice.Should().Be(listPrice);
        command.SafetyStockLevel.Should().Be(safetyStockLevel);
        command.ReorderPoint.Should().Be(reorderPoint);
        command.SellStartDate.Should().Be(sellStartDate);
    }
}
