-- ============================================================
-- 02-create-schemas.sql
-- Creates two logical schemas:
--   dbo  — enterprise business data (Customers, Orders)
--   chat — conversation memory (owned by the application)
-- ============================================================

USE EnterpriseAssistant;
GO

-- dbo already exists in every SQL Server database, nothing to do.

IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'chat')
BEGIN
    EXEC('CREATE SCHEMA chat');
    PRINT 'Schema [chat] created.';
END
ELSE
BEGIN
    PRINT 'Schema [chat] already exists — skipped.';
END
GO
