using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Common.Mappings;
using AdventureWorks.Application.Common.Models;
using AdventureWorks.Application.Features.Products.Queries.GetProductById;
using AdventureWorks.Domain.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Application.UnitTests.Features.Products.Queries;

[TestFixture]
public class GetProductByIdQueryTests
{
    private IMapper _mapper;
    private IApplicationDbContext _context;

    [SetUp]
    public void SetUp()
    {
        // Create AutoMapper configuration
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
        _mapper = configuration.CreateMapper();
        
        // Create in-memory database for testing
        var options = new DbContextOptionsBuilder<AdventureWorks.Infrastructure.Data.ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _context = new AdventureWorks.Infrastructure.Data.ApplicationDbContext(options);
    }

    [TearDown]
    public void TearDown()
    {
        if (_context is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }

    [Test]
    public async Task Handle_ValidId_ReturnsProduct()
    {
        // Arrange
        var product = new Product(
            "Test Product",
            "TP-001",
            true,
            true,
            100,
            50,
            10.50m,
            15.99m,
            5,
            DateTime.UtcNow
        );
        
        _context.Products.Add(product);
        await _context.SaveChangesAsync(CancellationToken.None);

        var handler = new GetProductByIdQueryHandler(_context, _mapper);
        var query = new GetProductByIdQuery(product.Id);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(product.Id));
        Assert.That(result.Name, Is.EqualTo(product.Name));
        Assert.That(result.ProductNumber, Is.EqualTo(product.ProductNumber));
    }

    [Test]
    public async Task Handle_InvalidId_ReturnsNull()
    {
        // Arrange
        var handler = new GetProductByIdQueryHandler(_context, _mapper);
        var query = new GetProductByIdQuery(999);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public void Validator_ValidId_PassesValidation()
    {
        // Arrange
        var validator = new GetProductByIdQueryValidator();
        var query = new GetProductByIdQuery(1);

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    public void Validator_InvalidId_FailsValidation()
    {
        // Arrange
        var validator = new GetProductByIdQueryValidator();
        var query = new GetProductByIdQuery(0);

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.False);
        Assert.That(result.Errors, Has.Count.EqualTo(1));
        Assert.That(result.Errors[0].PropertyName, Is.EqualTo("Id"));
    }
}
