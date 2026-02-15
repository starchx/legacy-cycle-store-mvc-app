-- =============================================
-- Script: Rollback Migration Template
-- Purpose: Template for rolling back migrations in case of issues
-- Usage: Customize this script for each migration rollback scenario
-- =============================================
--
-- IMPORTANT: This is a TEMPLATE. You must customize it for your specific migration!
--
-- Before running ANY rollback:
-- 1. BACKUP YOUR DATABASE
-- 2. Test the rollback in a staging environment first
-- 3. Understand what data will be lost/affected
-- 4. Have a communication plan for downtime
-- 5. Verify you have the correct migration ID
--
-- =============================================

USE [CYCLE_STORE];
GO

-- =============================================
-- Step 1: Verify Current State
-- =============================================

PRINT '============================================='
PRINT 'Step 1: Verifying Current Database State'
PRINT '============================================='
GO

-- Check current migrations
PRINT 'Current Applied Migrations:'
SELECT [MigrationId], [ProductVersion]
FROM [dbo].[__EFMigrationsHistory]
ORDER BY [MigrationId] DESC;
GO

-- Verify table structure
PRINT ''
PRINT 'Current Database Tables:'
SELECT
    SCHEMA_NAME(schema_id) AS SchemaName,
    name AS TableName,
    create_date AS Created,
    modify_date AS LastModified
FROM sys.tables
WHERE SCHEMA_NAME(schema_id) = 'Production'
ORDER BY name;
GO

-- =============================================
-- Step 2: Create Backup (Recommended)
-- =============================================

PRINT ''
PRINT '============================================='
PRINT 'Step 2: Database Backup Recommendation'
PRINT '============================================='
PRINT 'It is STRONGLY RECOMMENDED to create a backup before proceeding.'
PRINT 'Run the following command in a separate window:'
PRINT ''
PRINT 'BACKUP DATABASE [CYCLE_STORE]'
PRINT 'TO DISK = ''C:\Backups\CYCLE_STORE_PreRollback_' + CONVERT(VARCHAR(8), GETDATE(), 112) + '.bak'''
PRINT 'WITH FORMAT, COMPRESSION, STATS = 10;'
PRINT ''
PRINT 'Press Ctrl+C to cancel if you need to create a backup first.'
PRINT 'Otherwise, continue with the rollback...'
GO

WAITFOR DELAY '00:00:05';
GO

-- =============================================
-- Step 3: Rollback Migration Changes
-- =============================================

PRINT ''
PRINT '============================================='
PRINT 'Step 3: Rolling Back Migration'
PRINT '============================================='
GO

-- BEGIN TRANSACTION for safety
BEGIN TRANSACTION RollbackMigration;
GO

-- Example: If you added a new table, drop it
-- Uncomment and modify as needed for your specific migration

/*
PRINT 'Dropping new tables...'
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'YourNewTableName' AND schema_id = SCHEMA_ID('Production'))
BEGIN
    DROP TABLE [Production].[YourNewTableName];
    PRINT '✓ Dropped table: [Production].[YourNewTableName]'
END
*/

-- Example: If you added columns, drop them
/*
PRINT 'Dropping new columns...'
IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Production.Product') AND name = 'NewColumnName')
BEGIN
    ALTER TABLE [Production].[Product] DROP COLUMN [NewColumnName];
    PRINT '✓ Dropped column: [Production].[Product].[NewColumnName]'
END
*/

-- Example: If you modified columns, revert them
/*
PRINT 'Reverting column modifications...'
ALTER TABLE [Production].[Product]
    ALTER COLUMN [ExistingColumn] nvarchar(50) NOT NULL;
PRINT '✓ Reverted column: [Production].[Product].[ExistingColumn]'
*/

-- Example: If you added indexes, drop them
/*
PRINT 'Dropping new indexes...'
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_YourIndexName' AND object_id = OBJECT_ID('Production.Product'))
BEGIN
    DROP INDEX [IX_YourIndexName] ON [Production].[Product];
    PRINT '✓ Dropped index: [IX_YourIndexName]'
END
*/

-- Example: If you added foreign keys, drop them
/*
PRINT 'Dropping new foreign keys...'
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_YourConstraintName')
BEGIN
    ALTER TABLE [Production].[ChildTable] DROP CONSTRAINT [FK_YourConstraintName];
    PRINT '✓ Dropped foreign key: [FK_YourConstraintName]'
END
*/

-- =============================================
-- Step 4: Remove Migration from History
-- =============================================

PRINT ''
PRINT '============================================='
PRINT 'Step 4: Removing Migration from History'
PRINT '============================================='
GO

-- IMPORTANT: Replace 'YourMigrationId' with the actual migration ID you want to remove
-- Example: '20250102000000_AddNewFeature'

/*
DECLARE @MigrationToRemove NVARCHAR(150) = 'YourMigrationId';

IF EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = @MigrationToRemove)
BEGIN
    DELETE FROM [dbo].[__EFMigrationsHistory]
    WHERE [MigrationId] = @MigrationToRemove;

    PRINT '✓ Removed migration from history: ' + @MigrationToRemove;
END
ELSE
BEGIN
    PRINT '⚠ Warning: Migration not found in history: ' + @MigrationToRemove;
END
GO
*/

-- =============================================
-- Step 5: Verify Rollback
-- =============================================

PRINT ''
PRINT '============================================='
PRINT 'Step 5: Verifying Rollback'
PRINT '============================================='
GO

-- Check migrations after rollback
PRINT 'Remaining Applied Migrations:'
SELECT [MigrationId], [ProductVersion]
FROM [dbo].[__EFMigrationsHistory]
ORDER BY [MigrationId] DESC;
GO

-- Verify table structure
PRINT ''
PRINT 'Database Tables After Rollback:'
SELECT
    SCHEMA_NAME(schema_id) AS SchemaName,
    name AS TableName
FROM sys.tables
WHERE SCHEMA_NAME(schema_id) = 'Production'
ORDER BY name;
GO

-- =============================================
-- Step 6: Commit or Rollback Transaction
-- =============================================

PRINT ''
PRINT '============================================='
PRINT 'Step 6: Finalize Rollback'
PRINT '============================================='
PRINT ''
PRINT 'Review the results above. If everything looks correct:'
PRINT '  Run: COMMIT TRANSACTION RollbackMigration;'
PRINT ''
PRINT 'If there were errors or unexpected results:'
PRINT '  Run: ROLLBACK TRANSACTION RollbackMigration;'
PRINT ''
GO

-- Uncomment ONE of the following after reviewing results:

-- COMMIT TRANSACTION RollbackMigration;
-- PRINT '✓ Rollback committed successfully!'

-- OR

-- ROLLBACK TRANSACTION RollbackMigration;
-- PRINT '✗ Rollback cancelled. Database restored to pre-rollback state.'

-- =============================================
-- Step 7: Post-Rollback Actions
-- =============================================

PRINT ''
PRINT '============================================='
PRINT 'Step 7: Post-Rollback Checklist'
PRINT '============================================='
PRINT ''
PRINT '1. ✓ Verify application connectivity'
PRINT '2. ✓ Test critical application features'
PRINT '3. ✓ Check application logs for errors'
PRINT '4. ✓ Notify team members of rollback'
PRINT '5. ✓ Document what went wrong'
PRINT '6. ✓ Plan for re-deployment (if needed)'
PRINT ''
GO

-- =============================================
-- Additional Notes
-- =============================================

/*
ROLLBACK BEST PRACTICES:

1. ALWAYS test rollback scripts in staging first
2. ALWAYS create a database backup before rollback
3. ALWAYS have a rollback plan before deploying migrations
4. Consider data loss implications
5. Document the rollback procedure
6. Communicate with stakeholders about downtime

COMMON ROLLBACK SCENARIOS:

Scenario 1: Remove the last migration
- Drop objects created by the migration
- Remove migration from __EFMigrationsHistory

Scenario 2: Rollback multiple migrations
- Apply each rollback in reverse order
- Test thoroughly after each step

Scenario 3: Partial rollback (data migration failed)
- May need to manually clean up data
- Coordinate with application team

RECOVERY FROM FAILED ROLLBACK:

If rollback fails:
1. ROLLBACK TRANSACTION (if still open)
2. Restore from backup
3. Review error messages
4. Seek expert assistance if needed

PREVENTION:

- Test migrations in staging environment
- Use migration bundles for consistent deployments
- Implement database versioning checks
- Monitor database health after deployment
- Keep rollback scripts ready before deployment
*/
