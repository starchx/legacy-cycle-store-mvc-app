using AdventureWorks.Application.Common.Exceptions;
using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Common.Models;
using AdventureWorks.Application.Features.Products.Queries.GetProductById;
using AdventureWorks.Domain.Entities;
using AutoMapper;
using FluentAssertions;
using Moq;
using Moq.EntityFrameworkCore;

namespace AdventureWorks.Application.UnitTests.Products.Queries;

public class GetProductByIdQueryHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly Mock<IMapper> _mapperMock;

    public GetProductByIdQueryHandlerTests()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _mapperMock = new Mock<IMapper>();
    }

    [Fact]
    public async Task Handle_WithValidId_ReturnsProductDto()
    {
        // Arrange
        var product = new Product { Id = 1, Name = "Test Product", ProductNumber = "TEST-001" };
        var productDto = new ProductDto { Id = 1, Name = "Test Product" };

        var products = new List<Product> { product };
        _contextMock.Setup(x => x.Products).ReturnsDbSet(products);
        _mapperMock.Setup(x => x.Map<ProductDto>(product)).Returns(productDto);

        var handler = new GetProductByIdQueryHandler(_contextMock.Object, _mapperMock.Object);
        var query = new GetProductByIdQuery(1);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Name.Should().Be("Test Product");
    }

    [Fact]
    public async Task Handle_WithInvalidId_ThrowsNotFoundException()
    {
        // Arrange
        var products = new List<Product>();
        _contextMock.Setup(x => x.Products).ReturnsDbSet(products);

        var handler = new GetProductByIdQueryHandler(_contextMock.Object, _mapperMock.Object);
        var query = new GetProductByIdQuery(999);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(query, CancellationToken.None));
    }
}
