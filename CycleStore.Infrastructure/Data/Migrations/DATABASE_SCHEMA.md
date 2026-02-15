# CycleStore Database Schema Documentation

## Overview
This document provides a comprehensive overview of the CycleStore database schema, including tables, relationships, indexes, and constraints.

**Database Name:** CYCLE_STORE
**Default Schema:** Production
**Target Framework:** .NET 8.0
**Entity Framework Core Version:** 8.0.0
**Database Provider:** SQL Server

## Database Architecture

### Schema Design
The database follows a normalized relational design with the following principles:
- **Schema Name:** Production (default schema for all business entities)
- **Naming Convention:** PascalCase for tables and columns
- **Primary Keys:** Integer identity columns with `ID` suffix
- **Audit Fields:** `rowguid` (uniqueidentifier) and `ModifiedDate` (datetime) on all tables
- **Foreign Keys:** Named with pattern `FK_<Table>_<ReferencedTable>_<Column>`

---

## Tables

### 1. Production.ProductCategory

**Purpose:** Stores high-level product categories for organizing products.

**Columns:**
| Column Name | Data Type | Nullable | Identity | Default | Description |
|------------|-----------|----------|----------|---------|-------------|
| ProductCategoryID | int | No | Yes | - | Primary key |
| Name | nvarchar(50) | No | - | - | Category name (unique) |
| rowguid | uniqueidentifier | No | - | NEWID() | Global unique identifier |
| ModifiedDate | datetime | No | - | GETDATE() | Last modified timestamp |

**Constraints:**
- **Primary Key:** `PK_ProductCategory` on `ProductCategoryID`
- **Unique Index:** `AK_ProductCategory_Name` on `Name`
- **Unique Index:** `AK_ProductCategory_rowguid` on `rowguid`

**Sample Data:**
- Bikes
- Components
- Clothing
- Accessories

---

### 2. Production.ProductSubcategory

**Purpose:** Stores product subcategories that belong to a parent category.

**Columns:**
| Column Name | Data Type | Nullable | Identity | Default | Description |
|------------|-----------|----------|----------|---------|-------------|
| ProductSubcategoryID | int | No | Yes | - | Primary key |
| ProductCategoryID | int | No | - | - | Foreign key to ProductCategory |
| Name | nvarchar(50) | No | - | - | Subcategory name (unique) |
| rowguid | uniqueidentifier | No | - | NEWID() | Global unique identifier |
| ModifiedDate | datetime | No | - | GETDATE() | Last modified timestamp |

**Constraints:**
- **Primary Key:** `PK_ProductSubcategory` on `ProductSubcategoryID`
- **Foreign Key:** `FK_ProductSubcategory_ProductCategory_ProductCategoryID` references `ProductCategory(ProductCategoryID)` with `RESTRICT` delete behavior
- **Unique Index:** `AK_ProductSubcategory_Name` on `Name`
- **Unique Index:** `AK_ProductSubcategory_rowguid` on `rowguid`
- **Index:** `IX_ProductSubcategory_ProductCategoryID` on `ProductCategoryID`

**Sample Data:**
- Mountain Bikes (Category: Bikes)
- Road Bikes (Category: Bikes)
- Handlebars (Category: Components)
- Helmets (Category: Accessories)

---

### 3. Production.Product

**Purpose:** Stores individual product information including pricing, specifications, and inventory details.

**Columns:**
| Column Name | Data Type | Nullable | Identity | Default | Description |
|------------|-----------|----------|----------|---------|-------------|
| ProductID | int | No | Yes | - | Primary key |
| Name | nvarchar(50) | No | - | - | Product name (unique) |
| ProductNumber | nvarchar(25) | No | - | - | Product SKU/number (unique) |
| MakeFlag | bit | No | - | true | Whether product is manufactured in-house |
| FinishedGoodsFlag | bit | No | - | true | Whether product is a finished good |
| Color | nvarchar(15) | Yes | - | - | Product color |
| SafetyStockLevel | smallint | No | - | - | Minimum inventory quantity |
| ReorderPoint | smallint | No | - | - | Inventory level that triggers reorder |
| StandardCost | money | No | - | - | Cost to manufacture/purchase (precision: 19,4) |
| ListPrice | money | No | - | - | Selling price (precision: 19,4) |
| Size | nvarchar(5) | Yes | - | - | Product size |
| SizeUnitMeasureCode | nvarchar(3) | Yes | - | - | Unit of measure for size (e.g., CM, IN) |
| Weight | decimal(8,2) | Yes | - | - | Product weight |
| WeightUnitMeasureCode | nvarchar(3) | Yes | - | - | Unit of measure for weight (e.g., LB, KG) |
| DaysToManufacture | int | No | - | 0 | Number of days to manufacture |
| ProductLine | nvarchar(2) | Yes | - | - | Product line code (M=Mountain, R=Road, T=Touring, S=Standard) |
| Class | nvarchar(2) | Yes | - | - | Product class (H=High, M=Medium, L=Low) |
| Style | nvarchar(2) | Yes | - | - | Product style (W=Women, M=Men, U=Universal) |
| ProductSubcategoryID | int | Yes | - | - | Foreign key to ProductSubcategory (nullable) |
| ProductModelID | int | Yes | - | - | Foreign key to ProductModel (future expansion) |
| SellStartDate | datetime | No | - | - | Date product is available for sale |
| SellEndDate | datetime | Yes | - | - | Date product is discontinued |
| DiscontinuedDate | datetime | Yes | - | - | Date product was discontinued |
| rowguid | uniqueidentifier | No | - | NEWID() | Global unique identifier |
| ModifiedDate | datetime | No | - | GETDATE() | Last modified timestamp |

**Constraints:**
- **Primary Key:** `PK_Product` on `ProductID`
- **Unique Index:** `AK_Product_Name` on `Name`
- **Unique Index:** `AK_Product_ProductNumber` on `ProductNumber`
- **Unique Index:** `AK_Product_rowguid` on `rowguid`

**Indexes:**
- Performance indexes on frequently queried columns
- Unique constraints to enforce business rules

**Business Rules:**
- `ListPrice` must be greater than or equal to `StandardCost`
- `ReorderPoint` must be less than or equal to `SafetyStockLevel`
- `SellStartDate` must be before `SellEndDate` (if provided)

---

## Entity Relationships

### Relationship Diagram

```
ProductCategory (1) ----< (N) ProductSubcategory (1) ----< (N) Product
```

### Relationship Details

1. **ProductCategory → ProductSubcategory**
   - **Type:** One-to-Many
   - **Relationship:** One category has many subcategories
   - **Foreign Key:** `ProductSubcategory.ProductCategoryID` → `ProductCategory.ProductCategoryID`
   - **Delete Behavior:** RESTRICT (prevents deletion of categories with subcategories)

2. **ProductSubcategory → Product**
   - **Type:** One-to-Many (optional)
   - **Relationship:** One subcategory has many products
   - **Foreign Key:** `Product.ProductSubcategoryID` → `ProductSubcategory.ProductSubcategoryID`
   - **Delete Behavior:** None (nullable foreign key)
   - **Note:** Products can exist without a subcategory

---

## Indexes

### Primary Indexes
All tables have clustered indexes on their primary key columns for optimal lookup performance.

### Unique Indexes
- **ProductCategory.Name** - Ensures category names are unique
- **ProductCategory.rowguid** - Global uniqueness
- **ProductSubcategory.Name** - Ensures subcategory names are unique
- **ProductSubcategory.rowguid** - Global uniqueness
- **Product.Name** - Ensures product names are unique
- **Product.ProductNumber** - Ensures product SKUs are unique
- **Product.rowguid** - Global uniqueness

### Foreign Key Indexes
- **ProductSubcategory.ProductCategoryID** - For join operations with ProductCategory

---

## Data Types and Conventions

### String Types
- **nvarchar(N):** Unicode strings for international character support
- **nchar(N):** Fixed-length Unicode strings for codes

### Numeric Types
- **int:** 4-byte integer for IDs and counters
- **smallint:** 2-byte integer for small numbers (stock levels)
- **decimal(8,2):** Fixed precision for weight measurements
- **money:** SQL Server money type (precision: 19,4) for currency values

### Date/Time Types
- **datetime:** SQL Server datetime for all temporal data

### Other Types
- **bit:** Boolean values (0/1)
- **uniqueidentifier:** GUID for global uniqueness

---

## Audit Fields

All tables include standard audit fields:

| Field | Type | Purpose |
|-------|------|---------|
| rowguid | uniqueidentifier | Global unique identifier for replication and external systems |
| ModifiedDate | datetime | Timestamp of last modification (automatically updated) |

**Note:** The application uses EF Core interceptors (`AuditableEntityInterceptor`) to automatically update `ModifiedDate` on entity changes.

---

## Migration History

### Baseline Migration
- **Migration ID:** `20250101000000_InitialCreate`
- **Purpose:** Baseline migration representing the existing database schema
- **Note:** This migration should NOT be applied to production databases that already have the schema

### Migration Tracking
Entity Framework Core tracks applied migrations in the `__EFMigrationsHistory` table:

| Column | Type | Description |
|--------|------|-------------|
| MigrationId | nvarchar(150) | Unique migration identifier |
| ProductVersion | nvarchar(32) | EF Core version used to create the migration |

---

## Database Size and Performance Considerations

### Expected Data Volume
- **ProductCategory:** ~10-20 rows
- **ProductSubcategory:** ~30-50 rows
- **Product:** ~1,000-100,000 rows (depending on business growth)

### Performance Optimization
1. **Indexes:** Unique and foreign key indexes for fast lookups
2. **Data Types:** Appropriate sizing to minimize storage
3. **Normalization:** Third normal form (3NF) to reduce redundancy
4. **Constraints:** Database-level constraints for data integrity

### Scaling Considerations
- Consider partitioning the Product table if it exceeds 1 million rows
- Implement read replicas for read-heavy workloads
- Use connection pooling for efficient database connections
- Implement caching for frequently accessed data (categories, subcategories)

---

## Security Considerations

### Access Control
- Database access should be restricted to the application service account
- Use integrated security or connection strings with secrets management
- Principle of least privilege for database user permissions

### Data Protection
- Sensitive data should be encrypted at rest and in transit
- Use TLS/SSL for database connections (TrustServerCertificate in development only)
- Regular backups with encryption

### Audit Logging
- Application-level audit logging tracks all data modifications
- Database-level triggers can be added for additional audit requirements

---

## Legacy Database Compatibility

### Original Schema
The database was originally created from the `CYCLE_STORE_Schema_data.sql` script, which includes:
- Schema creation statements
- Table definitions
- Sample data INSERT statements
- Original constraints and indexes

### Migration to Code-First
The application has been migrated to Entity Framework Core code-first approach:
1. **Baseline Migration:** Created to represent existing schema
2. **Future Migrations:** All schema changes will be managed through EF Core migrations
3. **Backward Compatibility:** The code-first model matches the existing database schema exactly

---

## Maintenance and Operations

### Regular Maintenance Tasks
1. **Index Maintenance:** Rebuild/reorganize indexes weekly
2. **Statistics Update:** Update statistics for query optimization
3. **Backup Strategy:** See DEPLOYMENT.md for backup procedures
4. **Monitoring:** Track database size, query performance, and deadlocks

### Health Checks
The application includes database health checks:
- **Liveness:** Basic database connectivity
- **Readiness:** Schema version verification
- **Performance:** Query response time monitoring

---

## Additional Resources

- **Entity Configurations:** See `CycleStore.Infrastructure/Data/Configurations/` directory
- **Migration Scripts:** See `CycleStore.Infrastructure/Data/Migrations/Scripts/` directory
- **Deployment Guide:** See `DEPLOYMENT.md` in the repository root
- **EF Core Documentation:** https://docs.microsoft.com/ef/core/

---

## Change History

| Date | Version | Description | Author |
|------|---------|-------------|--------|
| 2025-01-01 | 1.0 | Initial baseline schema documentation | System |

---

**Last Updated:** 2025-01-01
**Schema Version:** 1.0
**EF Core Migration:** 20250101000000_InitialCreate
