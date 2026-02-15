-- =============================================
-- Script: Verify Database Schema
-- Purpose: Verify that the database schema matches the expected structure
-- Usage: Run before applying the initial migration registration
-- =============================================

USE [CYCLE_STORE];
GO

PRINT '================================================'
PRINT 'Database Schema Verification'
PRINT '================================================'
PRINT ''

-- Check if Production schema exists
IF EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Production')
BEGIN
    PRINT '✓ Production schema exists'
END
ELSE
BEGIN
    PRINT '✗ WARNING: Production schema does not exist'
END

-- Check tables
PRINT ''
PRINT 'Checking tables...'
PRINT ''

-- ProductCategory
IF EXISTS (SELECT 1 FROM sys.tables t
           INNER JOIN sys.schemas s ON t.schema_id = s.schema_id
           WHERE s.name = 'Production' AND t.name = 'ProductCategory')
BEGIN
    PRINT '✓ Production.ProductCategory exists'

    -- Check columns
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.ProductCategory') AND name = 'ProductCategoryID')
        PRINT '  ✓ ProductCategoryID column exists'
    ELSE
        PRINT '  ✗ ProductCategoryID column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.ProductCategory') AND name = 'Name')
        PRINT '  ✓ Name column exists'
    ELSE
        PRINT '  ✗ Name column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.ProductCategory') AND name = 'rowguid')
        PRINT '  ✓ rowguid column exists'
    ELSE
        PRINT '  ✗ rowguid column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.ProductCategory') AND name = 'ModifiedDate')
        PRINT '  ✓ ModifiedDate column exists'
    ELSE
        PRINT '  ✗ ModifiedDate column missing'
END
ELSE
BEGIN
    PRINT '✗ WARNING: Production.ProductCategory does not exist'
END

PRINT ''

-- ProductSubcategory
IF EXISTS (SELECT 1 FROM sys.tables t
           INNER JOIN sys.schemas s ON t.schema_id = s.schema_id
           WHERE s.name = 'Production' AND t.name = 'ProductSubcategory')
BEGIN
    PRINT '✓ Production.ProductSubcategory exists'

    -- Check columns
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.ProductSubcategory') AND name = 'ProductSubcategoryID')
        PRINT '  ✓ ProductSubcategoryID column exists'
    ELSE
        PRINT '  ✗ ProductSubcategoryID column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.ProductSubcategory') AND name = 'Name')
        PRINT '  ✓ Name column exists'
    ELSE
        PRINT '  ✗ Name column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.ProductSubcategory') AND name = 'ProductCategoryID')
        PRINT '  ✓ ProductCategoryID column exists'
    ELSE
        PRINT '  ✗ ProductCategoryID column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.ProductSubcategory') AND name = 'rowguid')
        PRINT '  ✓ rowguid column exists'
    ELSE
        PRINT '  ✗ rowguid column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.ProductSubcategory') AND name = 'ModifiedDate')
        PRINT '  ✓ ModifiedDate column exists'
    ELSE
        PRINT '  ✗ ModifiedDate column missing'
END
ELSE
BEGIN
    PRINT '✗ WARNING: Production.ProductSubcategory does not exist'
END

PRINT ''

-- Product
IF EXISTS (SELECT 1 FROM sys.tables t
           INNER JOIN sys.schemas s ON t.schema_id = s.schema_id
           WHERE s.name = 'Production' AND t.name = 'Product')
BEGIN
    PRINT '✓ Production.Product exists'

    -- Check key columns
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.Product') AND name = 'ProductID')
        PRINT '  ✓ ProductID column exists'
    ELSE
        PRINT '  ✗ ProductID column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.Product') AND name = 'Name')
        PRINT '  ✓ Name column exists'
    ELSE
        PRINT '  ✗ Name column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.Product') AND name = 'ProductNumber')
        PRINT '  ✓ ProductNumber column exists'
    ELSE
        PRINT '  ✗ ProductNumber column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.Product') AND name = 'StandardCost')
        PRINT '  ✓ StandardCost column exists'
    ELSE
        PRINT '  ✗ StandardCost column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.Product') AND name = 'ListPrice')
        PRINT '  ✓ ListPrice column exists'
    ELSE
        PRINT '  ✗ ListPrice column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.Product') AND name = 'SafetyStockLevel')
        PRINT '  ✓ SafetyStockLevel column exists'
    ELSE
        PRINT '  ✗ SafetyStockLevel column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.Product') AND name = 'ReorderPoint')
        PRINT '  ✓ ReorderPoint column exists'
    ELSE
        PRINT '  ✗ ReorderPoint column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.Product') AND name = 'ProductSubcategoryID')
        PRINT '  ✓ ProductSubcategoryID column exists'
    ELSE
        PRINT '  ✗ ProductSubcategoryID column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.Product') AND name = 'rowguid')
        PRINT '  ✓ rowguid column exists'
    ELSE
        PRINT '  ✗ rowguid column missing'

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Production.Product') AND name = 'ModifiedDate')
        PRINT '  ✓ ModifiedDate column exists'
    ELSE
        PRINT '  ✗ ModifiedDate column missing'
END
ELSE
BEGIN
    PRINT '✗ WARNING: Production.Product does not exist'
END

-- Check Foreign Keys
PRINT ''
PRINT 'Checking foreign key constraints...'
PRINT ''

IF EXISTS (SELECT 1 FROM sys.foreign_keys
           WHERE parent_object_id = OBJECT_ID('Production.ProductSubcategory')
           AND referenced_object_id = OBJECT_ID('Production.ProductCategory'))
BEGIN
    PRINT '✓ ProductSubcategory -> ProductCategory foreign key exists'
END
ELSE
BEGIN
    PRINT '✗ WARNING: ProductSubcategory -> ProductCategory foreign key missing'
END

-- Check Indexes
PRINT ''
PRINT 'Checking indexes...'
PRINT ''

IF EXISTS (SELECT 1 FROM sys.indexes
           WHERE object_id = OBJECT_ID('Production.Product')
           AND name = 'AK_Product_Name')
BEGIN
    PRINT '✓ Unique index on Product.Name exists'
END
ELSE
BEGIN
    PRINT '⚠ Unique index on Product.Name missing (recommended)'
END

IF EXISTS (SELECT 1 FROM sys.indexes
           WHERE object_id = OBJECT_ID('Production.Product')
           AND name = 'AK_Product_ProductNumber')
BEGIN
    PRINT '✓ Unique index on Product.ProductNumber exists'
END
ELSE
BEGIN
    PRINT '⚠ Unique index on Product.ProductNumber missing (recommended)'
END

IF EXISTS (SELECT 1 FROM sys.indexes
           WHERE object_id = OBJECT_ID('Production.ProductCategory')
           AND name = 'AK_ProductCategory_Name')
BEGIN
    PRINT '✓ Unique index on ProductCategory.Name exists'
END
ELSE
BEGIN
    PRINT '⚠ Unique index on ProductCategory.Name missing (recommended)'
END

-- Summary
PRINT ''
PRINT '================================================'
PRINT 'Schema Verification Complete'
PRINT '================================================'
PRINT ''
PRINT 'If all required tables and columns exist (marked with ✓),'
PRINT 'you can proceed with registering the initial migration.'
PRINT ''
PRINT 'Run: apply-initial-migration-existing-db.sql'
PRINT '================================================'
GO
