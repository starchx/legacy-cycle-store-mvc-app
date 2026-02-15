using CycleStore.Application.Common.Interfaces;
using CycleStore.Application.Features.Products.Commands.CreateProduct;
using CycleStore.Domain.Constants;
using CycleStore.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace CycleStore.Application.Tests.Features.Products.Commands;

public class CreateProductCommandValidatorTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly Mock<DbSet<Product>> _mockProductSet;
    private readonly Mock<DbSet<ProductSubcategory>> _mockSubcategorySet;
    private readonly CreateProductCommandValidator _validator;

    public CreateProductCommandValidatorTests()
    {
        _mockContext = new Mock<IApplicationDbContext>();
        _mockProductSet = new Mock<DbSet<Product>>();
        _mockSubcategorySet = new Mock<DbSet<ProductSubcategory>>();

        _mockContext.Setup(c => c.Products).Returns(_mockProductSet.Object);
        _mockContext.Setup(c => c.ProductSubcategories).Returns(_mockSubcategorySet.Object);

        _validator = new CreateProductCommandValidator(_mockContext.Object);
    }

    [Fact]
    public async Task Validate_WithValidCommand_ShouldPassValidation()
    {
        // Arrange
        var command = CreateValidCommand();
        SetupMocksForValid();

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task Validate_WithEmptyName_ShouldFailValidation(string? name)
    {
        // Arrange
        var command = CreateValidCommand();
        command.Name = name!;
        SetupMocksForValid();

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.Name));
        result.Errors.First(e => e.PropertyName == nameof(command.Name))
            .ErrorMessage.Should().Contain("required");
    }

    [Fact]
    public async Task Validate_WithNameTooLong_ShouldFailValidation()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Name = new string('A', ValidationConstants.Product.MaxNameLength + 1);
        SetupMocksForValid();

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.Name));
    }

    [Fact]
    public async Task Validate_WithDuplicateName_ShouldFailValidation()
    {
        // Arrange
        var command = CreateValidCommand();
        SetupProductNameExists(command.Name, true);
        SetupProductNumberExists(command.ProductNumber, false);
        SetupSubcategoryExists(1, true);

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(command.Name) &&
            e.ErrorMessage.Contains("already exists"));
    }

    [Fact]
    public async Task Validate_WithDuplicateProductNumber_ShouldFailValidation()
    {
        // Arrange
        var command = CreateValidCommand();
        SetupProductNameExists(command.Name, false);
        SetupProductNumberExists(command.ProductNumber, true);
        SetupSubcategoryExists(1, true);

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(command.ProductNumber) &&
            e.ErrorMessage.Contains("already exists"));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public async Task Validate_WithInvalidSafetyStockLevel_ShouldFailValidation(short safetyStock)
    {
        // Arrange
        var command = CreateValidCommand();
        command.SafetyStockLevel = safetyStock;
        SetupMocksForValid();

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.SafetyStockLevel));
    }

    [Fact]
    public async Task Validate_WithReorderPointBelowSafetyStock_ShouldFailValidation()
    {
        // Arrange
        var command = CreateValidCommand();
        command.SafetyStockLevel = 100;
        command.ReorderPoint = 50; // Below safety stock
        SetupMocksForValid();

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(command.ReorderPoint) &&
            e.ErrorMessage.Contains("at least equal to safety stock"));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public async Task Validate_WithNegativeStandardCost_ShouldFailValidation(decimal standardCost)
    {
        // Arrange
        var command = CreateValidCommand();
        command.StandardCost = standardCost;
        SetupMocksForValid();

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.StandardCost));
    }

    [Fact]
    public async Task Validate_WithInsufficientMarkup_ShouldFailValidation()
    {
        // Arrange
        var command = CreateValidCommand();
        command.StandardCost = 100.00m;
        command.ListPrice = 100.00m; // No markup
        SetupMocksForValid();

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("markup"));
    }

    [Fact]
    public async Task Validate_WithSellEndDateBeforeSellStartDate_ShouldFailValidation()
    {
        // Arrange
        var command = CreateValidCommand();
        command.SellStartDate = DateTime.UtcNow.AddDays(10);
        command.SellEndDate = DateTime.UtcNow.AddDays(5); // Before start date
        SetupMocksForValid();

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(command.SellEndDate) &&
            e.ErrorMessage.Contains("after sell start date"));
    }

    [Fact]
    public async Task Validate_WithNonExistentSubcategory_ShouldFailValidation()
    {
        // Arrange
        var command = CreateValidCommand();
        command.ProductSubcategoryId = 999;
        SetupProductNameExists(command.Name, false);
        SetupProductNumberExists(command.ProductNumber, false);
        SetupSubcategoryExists(999, false);

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(command.ProductSubcategoryId) &&
            e.ErrorMessage.Contains("does not exist"));
    }

    [Fact]
    public async Task Validate_FinishedGoodsWithoutProductModel_ShouldFailValidation()
    {
        // Arrange
        var command = CreateValidCommand();
        command.FinishedGoodsFlag = true;
        command.ProductModelId = null;
        SetupMocksForValid();

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(command.ProductModelId) &&
            e.ErrorMessage.Contains("must have a product model"));
    }

    [Fact]
    public async Task Validate_WithColorTooLong_ShouldFailValidation()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Color = new string('A', ValidationConstants.Product.MaxColorLength + 1);
        SetupMocksForValid();

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.Color));
    }

    [Fact]
    public async Task Validate_WithSizeButNoUnitMeasure_ShouldFailValidation()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Size = "Large";
        command.SizeUnitMeasureCode = null; // Missing unit
        SetupMocksForValid();

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(command.SizeUnitMeasureCode) &&
            e.ErrorMessage.Contains("required when size is specified"));
    }

    [Fact]
    public async Task Validate_WithWeightButNoUnitMeasure_ShouldFailValidation()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Weight = 15.5m;
        command.WeightUnitMeasureCode = null; // Missing unit
        SetupMocksForValid();

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == nameof(command.WeightUnitMeasureCode) &&
            e.ErrorMessage.Contains("required when weight is specified"));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public async Task Validate_WithInvalidWeight_ShouldFailValidation(decimal weight)
    {
        // Arrange
        var command = CreateValidCommand();
        command.Weight = weight;
        command.WeightUnitMeasureCode = "LB";
        SetupMocksForValid();

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(command.Weight));
    }

    #region Helper Methods

    private CreateProductCommand CreateValidCommand()
    {
        return new CreateProductCommand
        {
            Name = "Test Product",
            ProductNumber = "TP-001",
            MakeFlag = true,
            FinishedGoodsFlag = true,
            SafetyStockLevel = 100,
            ReorderPoint = 150,
            StandardCost = 100.00m,
            ListPrice = 150.00m,
            DaysToManufacture = 1,
            ProductSubcategoryId = 1,
            ProductModelId = 1
        };
    }

    private void SetupMocksForValid()
    {
        SetupProductNameExists("Test Product", false);
        SetupProductNumberExists("TP-001", false);
        SetupSubcategoryExists(1, true);
    }

    private void SetupProductNameExists(string name, bool exists)
    {
        var products = exists
            ? new List<Product>().AsQueryable()
            : new List<Product>().AsQueryable();

        SetupDbSetAsync(_mockProductSet, products);

        _mockContext.Setup(c => c.Products.AnyAsync(
            It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(exists);
    }

    private void SetupProductNumberExists(string productNumber, bool exists)
    {
        // This is already handled by the generic AnyAsync setup
    }

    private void SetupSubcategoryExists(int subcategoryId, bool exists)
    {
        var subcategories = new List<ProductSubcategory>().AsQueryable();

        SetupDbSetAsync(_mockSubcategorySet, subcategories);

        _mockContext.Setup(c => c.ProductSubcategories.AnyAsync(
            It.IsAny<System.Linq.Expressions.Expression<Func<ProductSubcategory, bool>>>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(exists);
    }

    private void SetupDbSetAsync<T>(Mock<DbSet<T>> mockSet, IQueryable<T> data) where T : class
    {
        mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
    }

    #endregion
}
