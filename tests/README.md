# AdventureWorks Test Suite

This directory contains test projects for the AdventureWorks Clean Architecture application.

## Test Projects Structure

The test suite is organized into five layers, corresponding to the application's architecture:

### 1. AdventureWorks.Domain.UnitTests
Tests for domain entities, value objects, and business logic without any external dependencies.

**Current Status**: ✅ Created with sample tests for Product entity

**Example tests:**
- Product.IsCurrentlyAvailable() business logic
- ValueObject equality comparisons
- Domain event raising

**Frameworks used:**
- NUnit: Test execution framework
- Shouldly: Fluent assertion library

### 2. AdventureWorks.Application.UnitTests (Not Yet Implemented)
Unit tests for application layer commands, queries, and behaviors using mocked dependencies.

**Should test:**
- Command handlers with mocked IApplicationDbContext
- Query handlers with mocked dependencies
- FluentValidation validators
- Pipeline behaviors (ValidationBehaviour, AuthorizationBehaviour, etc.)

**Frameworks to use:**
- NUnit
- Shouldly
- Moq: Mocking framework for dependencies

### 3. AdventureWorks.Application.FunctionalTests (Not Yet Implemented)
Functional tests for complete use case flows including validation and authorization.

**Should test:**
- Complete command/query execution flows
- Pipeline behavior integration
- Exception handling

**Frameworks to use:**
- NUnit
- Shouldly
- Moq

### 4. AdventureWorks.Infrastructure.IntegrationTests (Not Yet Implemented)
Integration tests for infrastructure layer testing actual database operations.

**Should test:**
- Entity Framework Core configurations
- Database operations (CRUD)
- Interceptors (AuditableEntityInterceptor, DispatchDomainEventsInterceptor)
- Database migrations

**Frameworks to use:**
- NUnit
- Shouldly
- Respawn: Database cleanup between tests
- SQLite in-memory database for testing

### 5. AdventureWorks.Web.AcceptanceTests (Not Yet Implemented)
Acceptance tests for Web layer testing complete HTTP request/response flows.

**Should test:**
- Minimal API endpoints
- HTTP status codes and responses
- Request/response serialization
- Global exception handling middleware

**Frameworks to use:**
- NUnit
- Shouldly
- Microsoft.AspNetCore.Mvc.Testing: WebApplicationFactory for in-memory hosting

## Running Tests

### Run All Tests
```bash
dotnet test
```

### Run Specific Test Project
```bash
cd tests/AdventureWorks.Domain.UnitTests
dotnet test
```

### Run Tests with Coverage
```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## Adding New Tests

### Domain Unit Tests Example
```csharp
using AdventureWorks.Domain.Entities;
using Shouldly;

namespace AdventureWorks.Domain.UnitTests.Entities;

[TestFixture]
public class ProductTests
{
    [Test]
    public void ShouldDoSomething_WhenCondition_ExpectedBehavior()
    {
        // Arrange
        var product = new Product { /* properties */ };

        // Act
        var result = product.SomeMethod();

        // Assert
        result.ShouldBe(expectedValue);
    }
}
```

### Application Unit Tests Example (To be implemented)
```csharp
using AdventureWorks.Application.Features.Products.Commands.CreateProduct;
using Moq;
using Shouldly;

namespace AdventureWorks.Application.UnitTests.Features.Products;

[TestFixture]
public class CreateProductCommandTests
{
    [Test]
    public async Task Handle_ValidCommand_CreatesProduct()
    {
        // Arrange
        var mockContext = new Mock<IApplicationDbContext>();
        var handler = new CreateProductCommandHandler(mockContext.Object);
        var command = new CreateProductCommand { /* properties */ };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldBeGreaterThan(0);
        mockContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
```

## Test Naming Conventions

Follow the pattern: `MethodName_StateUnderTest_ExpectedBehavior`

Examples:
- `IsCurrentlyAvailable_WhenSellStartDateIsInFuture_ReturnsFalse`
- `Handle_InvalidCommand_ThrowsValidationException`
- `Create_ValidProduct_ReturnsCreatedResult`

## Test Organization

- Group tests by the class/feature they're testing
- Use nested namespaces to mirror source code structure
- One test class per source class/handler
- Use descriptive test names that explain the scenario

## Next Steps

To complete the test suite implementation:

1. Create AdventureWorks.Application.UnitTests project
   - Add tests for all command/query handlers
   - Add tests for validators
   - Add tests for pipeline behaviors

2. Create AdventureWorks.Application.FunctionalTests project
   - Add end-to-end tests for use cases

3. Create AdventureWorks.Infrastructure.IntegrationTests project
   - Add database integration tests
   - Set up Respawn for database cleanup

4. Create AdventureWorks.Web.AcceptanceTests project
   - Add API endpoint tests using WebApplicationFactory
   - Test exception handling middleware

5. Implement code coverage reporting
   - Target: >80% code coverage for each layer

## Resources

- [NUnit Documentation](https://docs.nunit.org/)
- [Shouldly Documentation](https://docs.shouldly.org/)
- [Moq Documentation](https://github.com/moq/moq4)
- [Testing ASP.NET Core Applications](https://learn.microsoft.com/aspnet/core/test/)
