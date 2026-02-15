using CycleStore.Application.Common.Interfaces;
using CycleStore.Application.Features.Products.Commands.CreateProduct;
using CycleStore.Domain.Entities;
using FluentAssertions;
using Moq;

namespace CycleStore.Application.Tests.Features.Products.Commands;

/// <summary>
/// Simplified tests for CreateProductCommandHandler without complex EF Core mocking.
/// These tests focus on the handler logic rather than database interactions.
/// </summary>
public class CreateProductCommandHandlerTests_Simplified
{
    [Fact]
    public async Task Handle_WithValidCommand_CallsSaveChanges()
    {
        // Arrange
        var mockContext = new Mock<ICycleStoreDbContext>();
        var handler = new CreateProductCommandHandler(mockContext.Object);

        var command = new CreateProductCommand
        {
            Name = "Test Bike",
            ProductNumber = "TB-001",
            MakeFlag = true,
            FinishedGoodsFlag = true,
            Color = "Red",
            SafetyStockLevel = 100,
            ReorderPoint = 150,
            StandardCost = 500.00m,
            ListPrice = 750.00m,
            DaysToManufacture = 1,
            ProductModelId = 1
        };

        // Setup SaveChangesAsync to return 1
        mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeGreaterThan(0);
        mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithMinimalData_CallsSaveChanges()
    {
        // Arrange
        var mockContext = new Mock<ICycleStoreDbContext>();
        var handler = new CreateProductCommandHandler(mockContext.Object);

        var command = new CreateProductCommand
        {
            Name = "Simple Product",
            ProductNumber = "SP-001",
            MakeFlag = false,
            FinishedGoodsFlag = false,
            SafetyStockLevel = 1,
            ReorderPoint = 1,
            StandardCost = 1.00m,
            ListPrice = 2.00m,
            DaysToManufacture = 0
        };

        mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeGreaterThan(0);
        mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
