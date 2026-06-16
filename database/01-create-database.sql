-- ============================================================
-- 01-create-database.sql
-- Creates the EnterpriseAssistant database with appropriate
-- file settings for a development/production SQL Server.
-- Run as: sa (or sysadmin role)
-- ============================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'EnterpriseAssistant')
BEGIN
    CREATE DATABASE EnterpriseAssistant
        COLLATE SQL_Latin1_General_CP1_CI_AS;

    PRINT 'Database EnterpriseAssistant created.';
END
ELSE
BEGIN
    PRINT 'Database EnterpriseAssistant already exists — skipped.';
END
GO

-- Switch to the new database for all subsequent scripts
USE EnterpriseAssistant;
GO
