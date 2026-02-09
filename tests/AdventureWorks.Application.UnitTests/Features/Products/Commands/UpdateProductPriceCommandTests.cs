using AdventureWorks.Application.Common.Exceptions;
using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Features.Products.Commands.UpdateProductPrice;
using AdventureWorks.Domain.Entities;
using FluentAssertions;
using Moq;

namespace AdventureWorks.Application.UnitTests.Features.Products.Commands;

public class UpdateProductPriceCommandTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;

    public UpdateProductPriceCommandTests()
    {
        _mockContext = new Mock<IApplicationDbContext>();
    }

    [Fact]
    public async Task Handle_ShouldUpdatePrice_WhenProductExists()
    {
        // Arrange
        var product = Product.Create("Test", "TP-001", 10.00m, 20.00m, 100, 50, DateTime.UtcNow);
        var command = new UpdateProductPriceCommand(1, 25.00m);

        var products = new List<Product> { product }.AsQueryable();
        _mockContext.Setup(x => x.Products).Returns(products);
        _mockContext.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new UpdateProductPriceCommandHandler(_mockContext.Object);

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        _mockContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenProductDoesNotExist()
    {
        // Arrange
        var command = new UpdateProductPriceCommand(999, 25.00m);

        var products = new List<Product>().AsQueryable();
        _mockContext.Setup(x => x.Products).Returns(products);

        var handler = new UpdateProductPriceCommandHandler(_mockContext.Object);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(command, CancellationToken.None));
    }
}
