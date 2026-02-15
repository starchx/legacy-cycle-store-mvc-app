# Testing Strategy - CycleStore Application

This document outlines the comprehensive testing strategy for the CycleStore application, migrated to Clean Architecture with robust testing practices.

## Table of Contents

- [Overview](#overview)
- [Testing Pyramid](#testing-pyramid)
- [Test Projects](#test-projects)
- [Testing Technologies](#testing-technologies)
- [Running Tests](#running-tests)
- [Code Coverage](#code-coverage)
- [Test Patterns](#test-patterns)
- [Examples](#examples)
- [CI/CD Integration](#cicd-integration)
- [Best Practices](#best-practices)

## Overview

The CycleStore application follows a comprehensive testing strategy with multiple layers:

1. **Unit Tests** - Fast, isolated tests for domain logic and application services
2. **Integration Tests** - Tests for database repositories and infrastructure
3. **API Integration Tests** - End-to-end tests for API endpoints

**Target Code Coverage**: >80%

## Testing Pyramid

```
        /\
       /  \       E2E Tests (Web.Tests)
      /____\      ~ 10%
     /      \
    /________\    Integration Tests (Infrastructure.Tests)
   /          \   ~ 20%
  /____________\  Unit Tests (Domain.Tests, Application.Tests)
                  ~ 70%
```

## Test Projects

### 1. CycleStore.Domain.Tests

**Purpose**: Tests domain entities, value objects, and business logic.

**Technologies**:
- xUnit
- FluentAssertions
- Shouldly

**What's Tested**:
- Domain entities (Product, ProductCategory, ProductSubcategory)
- Value objects (Price, ProductIdentifier, ProductDimensions)
- Business rules and validation
- Domain events

**Example Test Structure**:
```
CycleStore.Domain.Tests/
├── Builders/
│   └── ProductBuilder.cs          # Test data builder
├── Entities/
│   ├── ProductTests.cs
│   ├── ProductCategoryTests.cs
│   └── ProductSubcategoryTests.cs
└── ValueObjects/
    ├── PriceTests.cs
    ├── ProductIdentifierTests.cs
    └── ProductDimensionsTests.cs
```

### 2. CycleStore.Application.Tests

**Purpose**: Tests CQRS handlers and validators with mocked dependencies.

**Technologies**:
- xUnit
- Moq
- FluentAssertions

**What's Tested**:
- MediatR command handlers
- MediatR query handlers
- FluentValidation validators
- Application service logic

**Example Test Structure**:
```
CycleStore.Application.Tests/
└── Features/
    └── Products/
        ├── Commands/
        │   ├── CreateProductCommandHandlerTests.cs
        │   ├── CreateProductCommandValidatorTests.cs
        │   ├── UpdateProductCommandHandlerTests.cs
        │   └── DeleteProductCommandHandlerTests.cs
        └── Queries/
            ├── GetProductsListQueryHandlerTests.cs
            └── GetProductByIdQueryHandlerTests.cs
```

### 3. CycleStore.Infrastructure.Tests

**Purpose**: Integration tests for data access using in-memory database.

**Technologies**:
- xUnit
- EF Core InMemory
- FluentAssertions

**What's Tested**:
- Repository implementations
- Database queries
- Entity configurations
- Data persistence

**Example Test Structure**:
```
CycleStore.Infrastructure.Tests/
└── Data/
    └── Repositories/
        ├── ProductRepositoryTests.cs
        └── CategoryRepositoryTests.cs
```

### 4. CycleStore.Web.Tests

**Purpose**: End-to-end API integration tests.

**Technologies**:
- xUnit
- WebApplicationFactory
- EF Core InMemory
- FluentAssertions

**What's Tested**:
- API endpoints
- Request/response flows
- Authentication/authorization
- Error handling
- Full request pipeline

**Example Test Structure**:
```
CycleStore.Web.Tests/
├── Common/
│   └── CustomWebApplicationFactory.cs  # Test server setup
└── Controllers/
    ├── ProductsControllerIntegrationTests.cs
    └── CategoriesControllerIntegrationTests.cs
```

## Testing Technologies

### Core Testing Frameworks

#### xUnit
Primary testing framework for all test projects.

```csharp
[Fact]
public void TestMethod_Scenario_ExpectedOutcome()
{
    // Arrange
    // Act
    // Assert
}

[Theory]
[InlineData(1, 2, 3)]
[InlineData(2, 3, 5)]
public void Add_Numbers_ReturnsSum(int a, int b, int expected)
{
    // Test with multiple data sets
}
```

#### FluentAssertions
Provides readable assertion syntax.

```csharp
result.Should().NotBeNull();
result.Should().Be(expectedValue);
result.Should().BeOfType<Product>();
result.Should().HaveCount(3);
collection.Should().Contain(x => x.Name == "Test");
```

#### Shouldly
Alternative assertion library with natural language syntax.

```csharp
result.ShouldNotBeNull();
result.ShouldBe(expectedValue);
result.ShouldBeOfType<Product>();
```

### Mocking with Moq

Mock dependencies in unit tests:

```csharp
var mockRepository = new Mock<IProductRepository>();
mockRepository.Setup(r => r.GetByIdAsync(1, default))
    .ReturnsAsync(new Product(...));

// Use the mock
var handler = new GetProductByIdQueryHandler(mockRepository.Object);
```

### In-Memory Database

For integration tests:

```csharp
var options = new DbContextOptionsBuilder<CycleStoreDbContext>()
    .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
    .Options;

var context = new CycleStoreDbContext(options);
```

## Running Tests

### Run All Tests

```bash
# Using the provided script
./run-tests.sh

# Or manually
dotnet test CycleStore.sln
```

### Run Specific Test Project

```bash
dotnet test CycleStore.Domain.Tests/CycleStore.Domain.Tests.csproj
dotnet test CycleStore.Application.Tests/CycleStore.Application.Tests.csproj
dotnet test CycleStore.Infrastructure.Tests/CycleStore.Infrastructure.Tests.csproj
dotnet test CycleStore.Web.Tests/CycleStore.Web.Tests.csproj
```

### Run Tests with Filter

```bash
# Run tests matching a name pattern
dotnet test --filter "FullyQualifiedName~Product"

# Run tests in a specific namespace
dotnet test --filter "FullyQualifiedName~CycleStore.Domain.Tests.Entities"

# Run tests by category
dotnet test --filter "Category=Integration"
```

### Run Tests with Detailed Output

```bash
dotnet test --verbosity detailed
dotnet test --logger "console;verbosity=detailed"
```

## Code Coverage

### Generate Coverage Reports

```bash
# Run tests with coverage collection
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura

# Or use the run-tests.sh script which includes coverage
./run-tests.sh
```

### Install Report Generator

```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
```

### Generate HTML Coverage Report

```bash
reportgenerator \
  -reports:**/coverage.cobertura.xml \
  -targetdir:./coverage \
  -reporttypes:Html
```

### View Coverage Report

Open `./coverage/index.html` in your browser.

### Coverage Metrics

The project targets the following coverage metrics:

- **Overall Coverage**: >80%
- **Domain Layer**: >90% (critical business logic)
- **Application Layer**: >85%
- **Infrastructure Layer**: >70%
- **Web Layer**: >60% (integration tests)

## Test Patterns

### 1. Test Data Builders

Use the builder pattern for creating test data:

```csharp
// ProductBuilder provides fluent API
var product = ProductBuilder.Default()
    .WithName("Mountain Bike")
    .WithProductNumber("MB-001")
    .WithPricing(800m, 1200m)
    .Build();

// Pre-configured builders for common scenarios
var bike = ProductBuilder.Bike().Build();
var component = ProductBuilder.Component().Build();
```

### 2. Arrange-Act-Assert (AAA)

All tests follow the AAA pattern:

```csharp
[Fact]
public void Create_WithValidData_ShouldSucceed()
{
    // Arrange - Setup test data and dependencies
    var name = "Test Product";
    var productNumber = "TP-001";

    // Act - Execute the operation
    var product = Product.Create(
        id: 1,
        name: name,
        productNumber: productNumber,
        // ... other parameters
    );

    // Assert - Verify the outcome
    product.Should().NotBeNull();
    product.Name.Should().Be(name);
}
```

### 3. Testing Domain Events

```csharp
[Fact]
public void Discontinue_ShouldRaiseProductDiscontinuedEvent()
{
    // Arrange
    var product = ProductBuilder.Default().Build();
    product.ClearDomainEvents(); // Clear creation event

    // Act
    product.Discontinue();

    // Assert
    product.DomainEvents.Should().HaveCount(1);
    product.DomainEvents.First()
        .Should().BeOfType<ProductDiscontinuedEvent>();
}
```

### 4. Testing Validators

```csharp
[Fact]
public async Task Validate_WithEmptyName_ShouldFailValidation()
{
    // Arrange
    var command = new CreateProductCommand { Name = "" };
    var validator = new CreateProductCommandValidator(mockContext.Object);

    // Act
    var result = await validator.ValidateAsync(command);

    // Assert
    result.IsValid.Should().BeFalse();
    result.Errors.Should().Contain(e =>
        e.PropertyName == nameof(command.Name) &&
        e.ErrorMessage.Contains("required"));
}
```

### 5. Integration Tests with In-Memory Database

```csharp
[Fact]
public async Task AddAsync_WithValidProduct_ShouldPersistToDatabase()
{
    // Arrange
    var options = new DbContextOptionsBuilder<CycleStoreDbContext>()
        .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
        .Options;

    using var context = new CycleStoreDbContext(options);
    var repository = new ProductRepository(context);
    var product = CreateTestProduct();

    // Act
    await repository.AddAsync(product);

    // Assert
    var saved = await repository.GetByIdAsync(product.Id);
    saved.Should().NotBeNull();
    saved!.Name.Should().Be(product.Name);
}
```

### 6. API Integration Tests

```csharp
[Fact]
public async Task Create_WithValidCommand_ReturnsCreatedResult()
{
    // Arrange
    var command = new CreateProductCommand { /* ... */ };

    // Act
    var response = await _client.PostAsJsonAsync("/api/products", command);

    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.Created);
    response.Headers.Location.Should().NotBeNull();
}
```

## Examples

### Example 1: Testing Value Object Equality

```csharp
[Fact]
public void Equals_WithSamePrices_ShouldReturnTrue()
{
    // Arrange
    var price1 = Price.Create(100m, 150m);
    var price2 = Price.Create(100m, 150m);

    // Act & Assert
    (price1 == price2).Should().BeTrue();
    price1.GetHashCode().Should().Be(price2.GetHashCode());
}
```

### Example 2: Testing Business Rules

```csharp
[Fact]
public void Create_WithInsufficientMarkup_ShouldThrowException()
{
    // Act & Assert
    var exception = Assert.Throws<ArgumentException>(() =>
        Price.Create(standardCost: 100m, listPrice: 100m));

    exception.Message.Should().Contain("markup");
}
```

### Example 3: Testing Repository Queries

```csharp
[Fact]
public async Task GetActiveProductsAsync_ShouldReturnOnlyActiveProducts()
{
    // Arrange
    await _repository.AddAsync(CreateActiveProduct());
    await _repository.AddAsync(CreateDiscontinuedProduct());

    // Act
    var results = await _repository.GetActiveProductsAsync();

    // Assert
    results.Should().HaveCount(1);
    results.All(p => p.IsActive).Should().BeTrue();
}
```

## CI/CD Integration

### GitHub Actions Example

```yaml
name: Test Suite

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest

    steps:
    - uses: actions/checkout@v3

    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'

    - name: Restore dependencies
      run: dotnet restore

    - name: Build
      run: dotnet build --no-restore

    - name: Run tests with coverage
      run: ./run-tests.sh

    - name: Upload coverage reports
      uses: codecov/codecov-action@v3
      with:
        files: ./TestResults/**/coverage.cobertura.xml
        fail_ci_if_error: true
```

### Azure DevOps Example

```yaml
trigger:
  - main
  - develop

pool:
  vmImage: 'ubuntu-latest'

steps:
- task: UseDotNet@2
  inputs:
    packageType: 'sdk'
    version: '8.0.x'

- script: dotnet restore
  displayName: 'Restore packages'

- script: dotnet build --configuration Release
  displayName: 'Build solution'

- script: ./run-tests.sh
  displayName: 'Run tests with coverage'

- task: PublishTestResults@2
  inputs:
    testResultsFormat: 'VSTest'
    testResultsFiles: '**/*.trx'
    failTaskOnFailedTests: true

- task: PublishCodeCoverageResults@1
  inputs:
    codeCoverageTool: 'Cobertura'
    summaryFileLocation: '$(System.DefaultWorkingDirectory)/**/coverage.cobertura.xml'
```

## Best Practices

### 1. Test Naming

Use descriptive test names that follow the pattern:
```
MethodName_Scenario_ExpectedBehavior
```

Examples:
- `Create_WithValidData_ShouldSucceed`
- `UpdatePrice_WithSamePrice_ShouldNotRaiseEvent`
- `GetById_WithNonExistentId_ShouldReturnNull`

### 2. One Assert Per Test (When Possible)

Focus each test on a single behavior:

```csharp
// Good
[Fact]
public void Create_WithValidData_ShouldSetName()
{
    var product = Product.Create(...);
    product.Name.Should().Be("Expected Name");
}

[Fact]
public void Create_WithValidData_ShouldRaiseCreatedEvent()
{
    var product = Product.Create(...);
    product.DomainEvents.Should().ContainSingle();
}
```

### 3. Avoid Test Interdependence

Each test should be independent and able to run in any order.

### 4. Use Meaningful Test Data

Avoid magic numbers and strings:

```csharp
// Bad
var product = Product.Create(1, "ABC", "XYZ", ...);

// Good
var productId = 1;
var productName = "Mountain Bike Elite";
var productNumber = "MB-001";
var product = Product.Create(productId, productName, productNumber, ...);
```

### 5. Test Edge Cases

Don't just test the happy path:
- Null/empty inputs
- Boundary values
- Invalid states
- Concurrency scenarios

### 6. Keep Tests Fast

- Unit tests should run in milliseconds
- Integration tests should complete in seconds
- Use in-memory databases for tests
- Mock external dependencies

### 7. Maintain Test Code Quality

- Apply the same quality standards as production code
- Refactor test code regularly
- Use test helpers and builders
- Document complex test scenarios

### 8. Test Public API Only

Don't test private methods directly. Test them through the public API.

### 9. Use IDisposable for Cleanup

```csharp
public class ProductRepositoryTests : IDisposable
{
    private readonly CycleStoreDbContext _context;

    public ProductRepositoryTests()
    {
        // Setup
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
```

### 10. Document Complex Scenarios

Add comments for non-obvious test logic:

```csharp
[Fact]
public async Task ComplexScenario()
{
    // This test verifies that when a product is discontinued,
    // the sell end date is automatically set to the discontinued date
    // if it wasn't previously set or was set to a future date.

    // ... test code
}
```

## Continuous Improvement

- Review test coverage reports regularly
- Add tests when bugs are found
- Refactor tests as the codebase evolves
- Share testing knowledge with the team
- Update this documentation as practices evolve

## Resources

- [xUnit Documentation](https://xunit.net/)
- [FluentAssertions Documentation](https://fluentassertions.com/)
- [Moq Documentation](https://github.com/moq/moq4)
- [EF Core Testing](https://docs.microsoft.com/en-us/ef/core/testing/)
- [ASP.NET Core Integration Tests](https://docs.microsoft.com/en-us/aspnet/core/test/integration-tests)

---

**Last Updated**: Step 12 Implementation
**Target Framework**: .NET 8.0
**Maintained By**: Development Team
