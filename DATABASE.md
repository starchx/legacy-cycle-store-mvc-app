# CycleStore Database Documentation

## Table of Contents

1. [Overview](#overview)
2. [Database Schema](#database-schema)
3. [Entity Relationships](#entity-relationships)
4. [Table Descriptions](#table-descriptions)
5. [Indexes and Performance](#indexes-and-performance)
6. [Migrations](#migrations)
7. [Seeding Data](#seeding-data)
8. [Backup and Restore](#backup-and-restore)

## Overview

The CycleStore application uses **Microsoft SQL Server** as its primary database. The schema follows a normalized relational design optimized for e-commerce operations.

### Database Information

- **Database Name**: `CYCLE_STORE`
- **Default Schema**: `Production`
- **Collation**: `SQL_Latin1_General_CP1_CI_AS`
- **Compatibility Level**: 150 (SQL Server 2019+)

### Connection Information

**Development**:
```
Server=localhost;Database=CYCLE_STORE;Integrated Security=true;TrustServerCertificate=true;MultipleActiveResultSets=true
```

**Production**:
```
Server=prod-server;Database=CYCLE_STORE;User Id=app_user;Password=***;Encrypt=true;TrustServerCertificate=false
```

## Database Schema

### Schema Diagram

```
┌─────────────────────┐
│  ProductCategory    │
│─────────────────────│
│ ProductCategoryID PK│
│ Name                │
│ ModifiedDate        │
└──────────┬──────────┘
           │
           │ 1:N
           │
┌──────────▼──────────────────┐
│  ProductSubcategory         │
│─────────────────────────────│
│ ProductSubcategoryID PK     │
│ ProductCategoryID FK        │
│ Name                        │
│ ModifiedDate                │
└──────────┬──────────────────┘
           │
           │ 1:N
           │
┌──────────▼──────────────────────────────┐
│  Product                                 │
│──────────────────────────────────────────│
│ ProductID PK                             │
│ Name                                     │
│ ProductNumber                            │
│ Color                                    │
│ StandardCost                             │
│ ListPrice                                │
│ Size                                     │
│ Weight                                   │
│ ProductCategoryID FK                     │
│ ProductSubcategoryID FK                  │
│ SellStartDate                            │
│ SellEndDate                              │
│ DiscontinuedDate                         │
│ ModifiedDate                             │
│ rowguid                                  │
└──────────────────────────────────────────┘
```

## Entity Relationships

### One-to-Many Relationships

| Parent Table | Child Table | Relationship | Foreign Key |
|--------------|-------------|--------------|-------------|
| ProductCategory | ProductSubcategory | 1:N | ProductCategoryID |
| ProductCategory | Product | 1:N | ProductCategoryID |
| ProductSubcategory | Product | 1:N | ProductSubcategoryID |

### Cascade Rules

- **ON DELETE**: NO ACTION (prevents accidental deletions)
- **ON UPDATE**: CASCADE (updates propagate to child records)

## Table Descriptions

### Production.Product

Primary entity representing products in the catalog.

**Columns**:

| Column Name | Data Type | Nullable | Description |
|------------|-----------|----------|-------------|
| ProductID | int | NO | Primary key, auto-increment |
| Name | nvarchar(50) | NO | Product display name |
| ProductNumber | nvarchar(25) | NO | SKU/Model number (unique) |
| Color | nvarchar(15) | YES | Product color |
| StandardCost | money | NO | Cost to produce/purchase |
| ListPrice | money | NO | Retail price |
| Size | nvarchar(5) | YES | Product size (S, M, L, etc.) |
| Weight | decimal(8,2) | YES | Weight in pounds |
| ProductCategoryID | int | YES | FK to ProductCategory |
| ProductSubcategoryID | int | YES | FK to ProductSubcategory |
| SellStartDate | datetime | NO | Date product became available |
| SellEndDate | datetime | YES | Date product discontinued |
| DiscontinuedDate | datetime | YES | Date product permanently removed |
| ModifiedDate | datetime | NO | Last modification timestamp |
| rowguid | uniqueidentifier | NO | Global unique identifier |

**Constraints**:
- `PK_Product_ProductID`: Primary Key
- `AK_Product_ProductNumber`: Unique constraint on ProductNumber
- `AK_Product_rowguid`: Unique constraint on rowguid
- `CK_Product_ListPrice`: CHECK (ListPrice >= 0)
- `CK_Product_StandardCost`: CHECK (StandardCost >= 0)

**Indexes**:
```sql
CREATE NONCLUSTERED INDEX IX_Product_Name ON Production.Product (Name);
CREATE NONCLUSTERED INDEX IX_Product_ProductNumber ON Production.Product (ProductNumber);
CREATE NONCLUSTERED INDEX IX_Product_CategoryID ON Production.Product (ProductCategoryID);
CREATE NONCLUSTERED INDEX IX_Product_SubcategoryID ON Production.Product (ProductSubcategoryID);
```

**Sample Data**:
```sql
SELECT TOP 5
    ProductID,
    Name,
    ProductNumber,
    ListPrice,
    StandardCost
FROM Production.Product
ORDER BY ProductID;
```

---

### Production.ProductCategory

Top-level product categorization (e.g., Bikes, Components, Clothing).

**Columns**:

| Column Name | Data Type | Nullable | Description |
|------------|-----------|----------|-------------|
| ProductCategoryID | int | NO | Primary key, auto-increment |
| Name | nvarchar(50) | NO | Category name (unique) |
| rowguid | uniqueidentifier | NO | Global unique identifier |
| ModifiedDate | datetime | NO | Last modification timestamp |

**Constraints**:
- `PK_ProductCategory_ProductCategoryID`: Primary Key
- `AK_ProductCategory_Name`: Unique constraint on Name
- `AK_ProductCategory_rowguid`: Unique constraint on rowguid

**Sample Query**:
```sql
SELECT
    pc.Name AS Category,
    COUNT(p.ProductID) AS ProductCount
FROM Production.ProductCategory pc
LEFT JOIN Production.Product p ON pc.ProductCategoryID = p.ProductCategoryID
GROUP BY pc.Name
ORDER BY ProductCount DESC;
```

---

### Production.ProductSubcategory

Secondary-level categorization (e.g., Mountain Bikes, Road Bikes under Bikes category).

**Columns**:

| Column Name | Data Type | Nullable | Description |
|------------|-----------|----------|-------------|
| ProductSubcategoryID | int | NO | Primary key, auto-increment |
| ProductCategoryID | int | NO | FK to ProductCategory |
| Name | nvarchar(50) | NO | Subcategory name |
| rowguid | uniqueidentifier | NO | Global unique identifier |
| ModifiedDate | datetime | NO | Last modification timestamp |

**Constraints**:
- `PK_ProductSubcategory_ProductSubcategoryID`: Primary Key
- `FK_ProductSubcategory_ProductCategory`: Foreign Key to ProductCategory
- `AK_ProductSubcategory_Name`: Unique constraint on Name within category
- `AK_ProductSubcategory_rowguid`: Unique constraint on rowguid

**Sample Query**:
```sql
SELECT
    pc.Name AS Category,
    ps.Name AS Subcategory,
    COUNT(p.ProductID) AS ProductCount
FROM Production.ProductCategory pc
INNER JOIN Production.ProductSubcategory ps ON pc.ProductCategoryID = ps.ProductCategoryID
LEFT JOIN Production.Product p ON ps.ProductSubcategoryID = p.ProductSubcategoryID
GROUP BY pc.Name, ps.Name
ORDER BY pc.Name, ps.Name;
```

---

## Indexes and Performance

### Primary Indexes

All tables have clustered indexes on their primary keys for optimal row retrieval.

### Secondary Indexes

**Product Table**:
- `IX_Product_Name`: Speeds up name searches
- `IX_Product_ProductNumber`: Optimizes SKU lookups
- `IX_Product_CategoryID`: Accelerates category filtering
- `IX_Product_SubcategoryID`: Improves subcategory queries

### Query Optimization Tips

1. **Use Covering Indexes**: Include commonly selected columns
2. **Avoid SELECT ***: Only select needed columns
3. **Use Pagination**: Implement OFFSET/FETCH for large result sets
4. **Use .AsNoTracking()**: For read-only EF Core queries

**Example Optimized Query**:
```sql
-- BAD: Full table scan
SELECT * FROM Production.Product WHERE Name LIKE '%Bike%';

-- GOOD: Uses index
SELECT ProductID, Name, ListPrice
FROM Production.Product
WHERE Name LIKE 'Mountain%';

-- BEST: Uses covering index
SELECT ProductID, Name, ListPrice
FROM Production.Product WITH (INDEX(IX_Product_Name))
WHERE Name LIKE 'Mountain%';
```

---

## Migrations

### Managing Migrations

**Create New Migration**:
```bash
dotnet ef migrations add MigrationName \
    --project CycleStore.Infrastructure \
    --startup-project CycleStore.Web \
    --output-dir Data/Migrations
```

**Apply Migrations**:
```bash
dotnet ef database update \
    --project CycleStore.Infrastructure \
    --startup-project CycleStore.Web
```

**Rollback Migration**:
```bash
dotnet ef database update PreviousMigrationName \
    --project CycleStore.Infrastructure \
    --startup-project CycleStore.Web
```

**Remove Last Migration** (if not applied):
```bash
dotnet ef migrations remove \
    --project CycleStore.Infrastructure \
    --startup-project CycleStore.Web
```

### Migration History

View applied migrations:
```sql
SELECT * FROM [__EFMigrationsHistory] ORDER BY MigrationId DESC;
```

---

## Seeding Data

### Initial Seed Data

The application seeds the following data on first run:

1. **Product Categories** (e.g., Bikes, Components, Clothing)
2. **Product Subcategories** (e.g., Mountain Bikes, Road Bikes)
3. **Sample Products** (100+ products)

### Seed Data Configuration

Located in: `CycleStore.Infrastructure/Data/SeedData.cs`

**Manual Seeding**:
```csharp
public static void SeedDatabase(CycleStoreDbContext context)
{
    if (!context.ProductCategories.Any())
    {
        context.ProductCategories.AddRange(
            new ProductCategory { Name = "Bikes" },
            new ProductCategory { Name = "Components" },
            new ProductCategory { Name = "Clothing" }
        );
        context.SaveChanges();
    }
}
```

---

## Backup and Restore

### Full Backup

```sql
BACKUP DATABASE [CYCLE_STORE]
TO DISK = 'C:\Backups\CYCLE_STORE_Full.bak'
WITH FORMAT, COMPRESSION, STATS = 10;
```

### Differential Backup

```sql
BACKUP DATABASE [CYCLE_STORE]
TO DISK = 'C:\Backups\CYCLE_STORE_Diff.bak'
WITH DIFFERENTIAL, COMPRESSION, STATS = 10;
```

### Transaction Log Backup

```sql
BACKUP LOG [CYCLE_STORE]
TO DISK = 'C:\Backups\CYCLE_STORE_Log.trn'
WITH COMPRESSION, STATS = 10;
```

### Restore Database

```sql
-- Restore full backup
RESTORE DATABASE [CYCLE_STORE]
FROM DISK = 'C:\Backups\CYCLE_STORE_Full.bak'
WITH REPLACE, STATS = 10;

-- Restore differential backup
RESTORE DATABASE [CYCLE_STORE]
FROM DISK = 'C:\Backups\CYCLE_STORE_Diff.bak'
WITH NORECOVERY, STATS = 10;

-- Restore transaction log
RESTORE LOG [CYCLE_STORE]
FROM DISK = 'C:\Backups\CYCLE_STORE_Log.trn'
WITH RECOVERY, STATS = 10;
```

### Backup Schedule Recommendations

| Backup Type | Frequency | Retention |
|-------------|-----------|-----------|
| Full | Weekly (Sunday 2 AM) | 4 weeks |
| Differential | Daily (2 AM) | 1 week |
| Transaction Log | Every 15 minutes | 24 hours |

---

## Database Maintenance

### Index Maintenance

```sql
-- Rebuild fragmented indexes
ALTER INDEX ALL ON Production.Product REBUILD;

-- Update statistics
UPDATE STATISTICS Production.Product WITH FULLSCAN;
```

### Shrink Database (use sparingly)

```sql
DBCC SHRINKDATABASE (CYCLE_STORE, 10);
```

### Check Database Integrity

```sql
DBCC CHECKDB (CYCLE_STORE) WITH NO_INFOMSGS;
```

---

## Monitoring Queries

### Active Connections

```sql
SELECT
    session_id,
    login_name,
    host_name,
    program_name,
    status,
    cpu_time,
    memory_usage
FROM sys.dm_exec_sessions
WHERE database_id = DB_ID('CYCLE_STORE');
```

### Long Running Queries

```sql
SELECT
    req.session_id,
    req.status,
    req.command,
    req.total_elapsed_time AS elapsed_ms,
    sqltext.TEXT AS query_text
FROM sys.dm_exec_requests req
CROSS APPLY sys.dm_exec_sql_text(req.sql_handle) AS sqltext
WHERE req.database_id = DB_ID('CYCLE_STORE')
  AND req.total_elapsed_time > 5000  -- 5 seconds
ORDER BY req.total_elapsed_time DESC;
```

### Database Size

```sql
SELECT
    DB_NAME(database_id) AS DatabaseName,
    (SUM(size) * 8.0 / 1024) AS SizeMB,
    (SUM(size) * 8.0 / 1024 / 1024) AS SizeGB
FROM sys.master_files
WHERE DB_NAME(database_id) = 'CYCLE_STORE'
GROUP BY database_id;
```

---

**Document Version**: 1.0
**Last Updated**: February 2026
**Database Schema Version**: 1.0
