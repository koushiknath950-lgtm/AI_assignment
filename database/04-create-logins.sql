-- ============================================================
-- 04-create-logins.sql
-- Creates two SQL logins / database users:
--
--   db_assistant_reader  — read-only, dbo schema only
--                          Used by EnterpriseReadDbContext
--
--   db_assistant_app     — read/write on chat schema only
--                          Used by ConversationDbContext
--
-- Run as: sa (or sysadmin role)
-- ============================================================

USE master;
GO

-- ----------------------------------------------------------------
-- Login: db_assistant_reader
-- ----------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'db_assistant_reader')
BEGIN
    CREATE LOGIN db_assistant_reader
        WITH PASSWORD = 'R3ad0nly!Asst#2026',
             CHECK_POLICY = OFF;
    PRINT 'Login db_assistant_reader created.';
END
ELSE
    PRINT 'Login db_assistant_reader already exists — skipped.';
GO

-- ----------------------------------------------------------------
-- Login: db_assistant_app
-- ----------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'db_assistant_app')
BEGIN
    CREATE LOGIN db_assistant_app
        WITH PASSWORD = 'App!Asst#2026Rw',
             CHECK_POLICY = OFF;
    PRINT 'Login db_assistant_app created.';
END
ELSE
    PRINT 'Login db_assistant_app already exists — skipped.';
GO


-- ----------------------------------------------------------------
-- Database users and permissions
-- ----------------------------------------------------------------
USE EnterpriseAssistant;
GO

-- --- db_assistant_reader ---
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'db_assistant_reader')
BEGIN
    CREATE USER db_assistant_reader FOR LOGIN db_assistant_reader;
    PRINT 'User db_assistant_reader created in EnterpriseAssistant.';
END
GO

-- Grant SELECT on the dbo schema only
GRANT SELECT ON SCHEMA::dbo TO db_assistant_reader;
-- Deny any mutation — belt-and-suspenders on top of connection-level read-only
DENY INSERT, UPDATE, DELETE ON SCHEMA::dbo TO db_assistant_reader;
-- Deny access to the chat schema entirely
DENY SELECT, INSERT, UPDATE, DELETE ON SCHEMA::chat TO db_assistant_reader;
PRINT 'Permissions set for db_assistant_reader.';
GO


-- --- db_assistant_app ---
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'db_assistant_app')
BEGIN
    CREATE USER db_assistant_app FOR LOGIN db_assistant_app;
    PRINT 'User db_assistant_app created in EnterpriseAssistant.';
END
GO

-- Full DML on chat schema (conversation memory)
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::chat TO db_assistant_app;
-- Read-only on dbo (needed for future cross-schema joins if any)
GRANT SELECT ON SCHEMA::dbo TO db_assistant_app;
DENY INSERT, UPDATE, DELETE ON SCHEMA::dbo TO db_assistant_app;
PRINT 'Permissions set for db_assistant_app.';
GO
