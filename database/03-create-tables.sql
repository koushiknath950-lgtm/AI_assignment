-- ============================================================
-- 03-create-tables.sql
-- Creates all tables for:
--   dbo.Customers       — enterprise customer records
--   dbo.Orders          — customer orders
--   chat.Conversations  — AI conversation sessions
--   chat.ConversationMessages — individual message turns
-- ============================================================

USE EnterpriseAssistant;
GO

-- ----------------------------------------------------------------
-- ENUM-EQUIVALENT CHECK CONSTRAINTS (applied inline on each table)
-- CustomerStatus : 1=Active  2=Inactive  3=Suspended
-- OrderStatus    : 1=Pending 2=Confirmed 3=Shipped 4=Delivered 5=Cancelled
-- MessageRole    : 1=User    2=Assistant
-- ----------------------------------------------------------------


-- ============================================================
-- dbo.Customers
-- ============================================================
IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'dbo' AND t.name = 'Customers'
)
BEGIN
    CREATE TABLE dbo.Customers (
        Id                   UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID()
                                CONSTRAINT PK_Customers PRIMARY KEY,
        Name                 NVARCHAR(200)    NOT NULL,
        Country              NVARCHAR(100)    NOT NULL,
        Status               TINYINT          NOT NULL DEFAULT 1
                                CONSTRAINT CK_Customers_Status CHECK (Status IN (1, 2, 3)),
        Email                NVARCHAR(320)    NULL,
        TotalPurchaseAmount  DECIMAL(18,2)    NOT NULL DEFAULT 0.00,
        CreatedAt            DATETIMEOFFSET   NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        UpdatedAt            DATETIMEOFFSET   NOT NULL DEFAULT SYSDATETIMEOFFSET()
    );

    -- Support fast lookups by country (primary AI filter)
    CREATE INDEX IX_Customers_Country     ON dbo.Customers (Country);
    -- Support status filters
    CREATE INDEX IX_Customers_Status      ON dbo.Customers (Status);
    -- Support premium-customer queries (TotalPurchaseAmount > 100000)
    CREATE INDEX IX_Customers_PurchaseAmt ON dbo.Customers (TotalPurchaseAmount);
    -- Support date-range filters
    CREATE INDEX IX_Customers_CreatedAt   ON dbo.Customers (CreatedAt);
    -- Full-text-friendly name search (partial match)
    CREATE INDEX IX_Customers_Name        ON dbo.Customers (Name);

    PRINT 'Table dbo.Customers created.';
END
ELSE
    PRINT 'Table dbo.Customers already exists — skipped.';
GO


-- ============================================================
-- dbo.Orders
-- ============================================================
IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'dbo' AND t.name = 'Orders'
)
BEGIN
    CREATE TABLE dbo.Orders (
        Id             UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID()
                          CONSTRAINT PK_Orders PRIMARY KEY,
        CustomerId     UNIQUEIDENTIFIER NOT NULL
                          CONSTRAINT FK_Orders_Customer REFERENCES dbo.Customers(Id),
        Status         TINYINT          NOT NULL DEFAULT 1
                          CONSTRAINT CK_Orders_Status CHECK (Status IN (1, 2, 3, 4, 5)),
        TotalAmount    DECIMAL(18,2)    NOT NULL DEFAULT 0.00,
        OrderDate      DATETIMEOFFSET   NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        DeliveryDate   DATETIMEOFFSET   NULL,
        CreatedAt      DATETIMEOFFSET   NOT NULL DEFAULT SYSDATETIMEOFFSET()
    );

    CREATE INDEX IX_Orders_CustomerId ON dbo.Orders (CustomerId);
    CREATE INDEX IX_Orders_Status     ON dbo.Orders (Status);
    CREATE INDEX IX_Orders_OrderDate  ON dbo.Orders (OrderDate);
    -- Support min-amount filter
    CREATE INDEX IX_Orders_Amount     ON dbo.Orders (TotalAmount);

    PRINT 'Table dbo.Orders created.';
END
ELSE
    PRINT 'Table dbo.Orders already exists — skipped.';
GO


-- ============================================================
-- chat.Conversations
-- ============================================================
IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'chat' AND t.name = 'Conversations'
)
BEGIN
    CREATE TABLE chat.Conversations (
        Id           UNIQUEIDENTIFIER NOT NULL
                        CONSTRAINT PK_Conversations PRIMARY KEY,
        UserId       NVARCHAR(128)    NOT NULL,
        CreatedAt    DATETIMEOFFSET   NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        LastActiveAt DATETIMEOFFSET   NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        IsExpired    BIT              NOT NULL DEFAULT 0
    );

    CREATE INDEX IX_Conversations_UserId       ON chat.Conversations (UserId);
    -- TTL cleanup queries filter by LastActiveAt
    CREATE INDEX IX_Conversations_LastActiveAt ON chat.Conversations (LastActiveAt);
    CREATE INDEX IX_Conversations_IsExpired    ON chat.Conversations (IsExpired);

    PRINT 'Table chat.Conversations created.';
END
ELSE
    PRINT 'Table chat.Conversations already exists — skipped.';
GO


-- ============================================================
-- chat.ConversationMessages
-- ============================================================
IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'chat' AND t.name = 'ConversationMessages'
)
BEGIN
    CREATE TABLE chat.ConversationMessages (
        Id               UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID()
                            CONSTRAINT PK_ConversationMessages PRIMARY KEY,
        ConversationId   UNIQUEIDENTIFIER NOT NULL
                            CONSTRAINT FK_Messages_Conversation
                            REFERENCES chat.Conversations(Id) ON DELETE CASCADE,
        Role             TINYINT          NOT NULL
                            CONSTRAINT CK_Messages_Role CHECK (Role IN (1, 2)),
        Content          NVARCHAR(MAX)    NOT NULL,   -- JSON content blocks
        SequenceNumber   INT              NOT NULL,
        CreatedAt        DATETIMEOFFSET   NOT NULL DEFAULT SYSDATETIMEOFFSET(),

        CONSTRAINT UQ_Messages_ConvSeq UNIQUE (ConversationId, SequenceNumber)
    );

    -- Primary access pattern: load all messages for a conversation in order
    CREATE INDEX IX_Messages_ConvId_Seq
        ON chat.ConversationMessages (ConversationId, SequenceNumber);

    PRINT 'Table chat.ConversationMessages created.';
END
ELSE
    PRINT 'Table chat.ConversationMessages already exists — skipped.';
GO
