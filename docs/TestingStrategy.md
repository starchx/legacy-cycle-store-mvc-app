# Testing Strategy

## Testing Philosophy

We follow the Testing Pyramid approach with comprehensive tests at each layer:

```
        /\
       /  \  E2E Tests (Acceptance)
      /────\
     /      \ Integration Tests
    /────────\
   /          \ Unit Tests
  /────────────\
```

## Test Project Structure

- **Domain.UnitTests**: Test domain entities, value objects, business rules
- **Application.UnitTests**: Test handlers with mocked dependencies
- **Application.FunctionalTests**: Test complete use case flows
- **Infrastructure.IntegrationTests**: Test database operations with real database
- **Web.AcceptanceTests**: Test HTTP endpoints end-to-end

## Unit Testing

### Domain Unit Tests

Test business logic in isolation without any dependencies:

```csharp
public class ProductTests
{
    [Fact]
    public void Create_ShouldCreateProductWithValidData()
    {
        // Arrange
        var name = "Test Product";
        var productNumber = "TP-001";

        // Act
        var product = Product.Create(name, productNumber, 10m, 20m, 100, 50, DateTime.UtcNow);

        // Assert
        product.Name.Should().Be(name);
        product.DomainEvents.Should().ContainSingle(e => e is ProductCreatedEvent);
    }

    [Fact]
    public void UpdatePrice_ShouldThrowException_WhenPriceIsNegative()
    {
        // Arrange
        var product = Product.Create("Test", "TP-001", 10m, 20m, 100, 50, DateTime.UtcNow);

        // Act & Assert
        var act = () => product.UpdatePrice(-5m);
        act.Should().Throw<ArgumentException>();
    }
}
```

### Application Unit Tests

Test handlers with mocked dependencies:

```csharp
public class GetProductByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnProduct_WhenProductExists()
    {
        // Arrange
        var mockContext = new Mock<IApplicationDbContext>();
        var mockMapper = new Mock<IMapper>();
        
        // Setup mocks...
        
        var handler = new GetProductByIdQueryHandler(mockContext.Object, mockMapper.Object);
        var query = new GetProductByIdQuery(1);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
    }
}
```

## Integration Testing

### Infrastructure Integration Tests

Test actual database operations:

```csharp
public class ApplicationDbContextTests : IAsyncLifetime
{
    private ApplicationDbContext _context;

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
            
        _context = new ApplicationDbContext(options);
        await _context.Database.EnsureCreatedAsync();
    }

    [Fact]
    public async Task SaveChangesAsync_ShouldSetAuditFields()
    {
        // Arrange
        var category = ProductCategory.Create("Test");

        // Act
        _context.ProductCategories.Add(category);
        await _context.SaveChangesAsync();

        // Assert
        category.CreatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    public async Task DisposeAsync()
    {
        await _context.DisposeAsync();
    }
}
```

## Acceptance Testing

### Web Acceptance Tests

Test complete HTTP flows:

```csharp
public class ProductCategoriesEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductCategoriesEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetProductCategories_ShouldReturnOkWithCategories()
    {
        // Act
        var response = await _client.GetAsync("/api/product-categories");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var categories = await response.Content.ReadFromJsonAsync<List<ProductCategoryDto>>();
        categories.Should().NotBeNull();
    }
}
```

### CustomWebApplicationFactory

```csharp
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove real database
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (descriptor != null)
                services.Remove(descriptor);

            // Add in-memory database
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase("TestDatabase");
            });
        });
    }
}
```

## Test Data Builders

Create reusable test data:

```csharp
public class ProductBuilder
{
    private string _name = "Default Product";
    private string _number = "DP-001";
    private decimal _cost = 10m;
    private decimal _price = 20m;

    public ProductBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public ProductBuilder WithPrice(decimal price)
    {
        _price = price;
        return this;
    }

    public Product Build()
    {
        return Product.Create(_name, _number, _cost, _price, 100, 50, DateTime.UtcNow);
    }
}

// Usage
var product = new ProductBuilder()
    .WithName("Custom Product")
    .WithPrice(50m)
    .Build();
```

## Mocking Guidelines

### Mocking IApplicationDbContext

```csharp
var mockContext = new Mock<IApplicationDbContext>();

var products = new List<Product>
{
    Product.Create("Product 1", "P1", 10m, 20m, 100, 50, DateTime.UtcNow),
    Product.Create("Product 2", "P2", 15m, 30m, 100, 50, DateTime.UtcNow)
}.AsQueryable();

mockContext.Setup(c => c.Products).Returns(products);
```

### Mocking IMapper

```csharp
var mockMapper = new Mock<IMapper>();

mockMapper.Setup(m => m.Map<ProductDto>(It.IsAny<Product>()))
    .Returns((Product p) => new ProductDto { Id = p.Id, Name = p.Name });
```

## Running Tests

```bash
# Run all tests
dotnet test

# Run specific test class
dotnet test --filter "FullyQualifiedName~ProductTests"

# Run tests with coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover

# Run tests in parallel
dotnet test --parallel

# Run tests with detailed output
dotnet test --logger "console;verbosity=detailed"
```

## Test Organization

### Naming Conventions

- Test class: `{ClassUnderTest}Tests`
- Test method: `{MethodUnderTest}_Should{ExpectedBehavior}_When{Condition}`

Examples:
- `ProductTests.Create_ShouldCreateProduct_WhenDataIsValid`
- `GetProductByIdQueryHandler_ShouldReturnProduct_WhenProductExists`
- `GetProductByIdQueryHandler_ShouldThrowNotFoundException_WhenProductDoesNotExist`

### Arrange-Act-Assert Pattern

Always structure tests with AAA pattern:

```csharp
[Fact]
public void Method_Should_When()
{
    // Arrange
    var input = "test";
    var expected = "result";

    // Act
    var actual = MethodUnderTest(input);

    // Assert
    actual.Should().Be(expected);
}
```

## Testing Best Practices

1. **Test Behavior, Not Implementation**: Focus on what, not how
2. **One Assert Per Test**: Each test should verify one behavior
3. **Fast Tests**: Unit tests should run in milliseconds
4. **Isolated Tests**: Tests should not depend on each other
5. **Readable Tests**: Test code should be clear and self-documenting
6. **Test Edge Cases**: Don't just test happy path
7. **Use Test Builders**: Create reusable test data builders
8. **Mock External Dependencies**: Don't hit real databases in unit tests

## Code Coverage Goals

- **Domain Layer**: 90%+ coverage (critical business logic)
- **Application Layer**: 80%+ coverage (use case logic)
- **Infrastructure Layer**: 60%+ coverage (tested via integration tests)
- **Web Layer**: 70%+ coverage (API contract tests)

## Continuous Integration

Tests should run in CI/CD pipeline:

```yaml
# Example GitHub Actions
- name: Run Tests
  run: dotnet test --no-build --verbosity normal --logger trx --results-directory TestResults
  
- name: Check Coverage
  run: dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover /p:Threshold=80
```

## Troubleshooting Tests

### Tests Fail Intermittently
- Check for shared state between tests
- Ensure database is reset between tests
- Verify async/await usage

### Slow Tests
- Check for actual database/network calls in unit tests
- Use in-memory databases for integration tests
- Consider parallelization

### Mocking Issues
- Verify setup expressions match actual usage
- Use `Verify()` to confirm mock was called
- Check `It.IsAny<>()` vs specific values

## Resources

- [xUnit Documentation](https://xunit.net/)
- [FluentAssertions](https://fluentassertions.com/)
- [Moq Quick Start](https://github.com/moq/moq4)
