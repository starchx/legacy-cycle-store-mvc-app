-- =============================================
-- Script: Mark Initial Migration as Applied (Existing Database)
-- Purpose: Register the initial baseline migration without executing it
-- Usage: For existing databases that already have the schema in place
-- =============================================
--
-- This script tells Entity Framework Core that the InitialCreate migration
-- has already been applied to the database, preventing EF from trying to
-- create tables that already exist.
--
-- IMPORTANT: Only run this script on existing databases with the correct schema.
-- For new databases, use the migration directly via 'dotnet ef database update'
--
-- =============================================

USE [CYCLE_STORE];
GO

-- Ensure migration history table exists
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[__EFMigrationsHistory]') AND type in (N'U'))
BEGIN
    PRINT 'Creating EF Core migration history table...'

    CREATE TABLE [dbo].[__EFMigrationsHistory] (
        [MigrationId] NVARCHAR(150) NOT NULL,
        [ProductVersion] NVARCHAR(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );

    PRINT 'Migration history table created successfully.'
END
ELSE
BEGIN
    PRINT 'Migration history table already exists.'
END
GO

-- Check if the initial migration has already been registered
IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20250101000000_InitialCreate')
BEGIN
    PRINT 'Registering InitialCreate migration as applied...'

    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250101000000_InitialCreate', N'8.0.0');

    PRINT 'InitialCreate migration registered successfully.'
    PRINT 'The database is now ready for code-first migrations.'
END
ELSE
BEGIN
    PRINT 'InitialCreate migration is already registered.'
END
GO

-- Verify the migration was registered
SELECT [MigrationId], [ProductVersion]
FROM [dbo].[__EFMigrationsHistory]
ORDER BY [MigrationId];
GO

PRINT ''
PRINT '================================================'
PRINT 'Migration registration complete!'
PRINT 'The database is now using EF Core Code-First.'
PRINT 'Future schema changes can be managed through migrations.'
PRINT '================================================'
GO
