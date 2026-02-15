-- Database initialization script for Docker SQL Server container
-- This script runs automatically when the container starts

USE master;
GO

-- Create database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'CycleStore')
BEGIN
    CREATE DATABASE CycleStore;
    PRINT 'Database CycleStore created successfully';
END
ELSE
BEGIN
    PRINT 'Database CycleStore already exists';
END
GO

-- Use the database
USE CycleStore;
GO

-- Create a table to track initialization
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DbVersion')
BEGIN
    CREATE TABLE DbVersion (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Version NVARCHAR(50) NOT NULL,
        AppliedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        Description NVARCHAR(500)
    );

    INSERT INTO DbVersion (Version, Description)
    VALUES ('1.0.0', 'Initial database creation');

    PRINT 'DbVersion table created and initialized';
END
GO

PRINT 'Database initialization completed successfully';
GO
