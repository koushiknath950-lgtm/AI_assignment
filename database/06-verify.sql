-- ============================================================
-- 06-verify.sql
-- Smoke-test queries — run after all scripts to confirm
-- the database is set up correctly.
-- ============================================================

USE EnterpriseAssistant;
GO

PRINT '--- Table row counts ---';
SELECT 'dbo.Customers'              AS [Table], COUNT(*) AS [Rows] FROM dbo.Customers
UNION ALL
SELECT 'dbo.Orders',                            COUNT(*)           FROM dbo.Orders
UNION ALL
SELECT 'chat.Conversations',                    COUNT(*)           FROM chat.Conversations
UNION ALL
SELECT 'chat.ConversationMessages',             COUNT(*)           FROM chat.ConversationMessages;

PRINT '';
PRINT '--- Customers by country ---';
SELECT Country, COUNT(*) AS CustomerCount
FROM dbo.Customers
GROUP BY Country
ORDER BY CustomerCount DESC;

PRINT '';
PRINT '--- Premium customers (TotalPurchaseAmount > 100000) ---';
SELECT Name, Country, TotalPurchaseAmount, Status
FROM dbo.Customers
WHERE TotalPurchaseAmount > 100000
ORDER BY TotalPurchaseAmount DESC;

PRINT '';
PRINT '--- Customers from India created this year (2026) ---';
SELECT Name, Status, CreatedAt
FROM dbo.Customers
WHERE Country = 'India'
  AND YEAR(CAST(CreatedAt AS DATETIME2)) = 2026
ORDER BY CreatedAt;

PRINT '';
PRINT '--- Orders by status ---';
SELECT
    CASE Status
        WHEN 1 THEN 'Pending'
        WHEN 2 THEN 'Confirmed'
        WHEN 3 THEN 'Shipped'
        WHEN 4 THEN 'Delivered'
        WHEN 5 THEN 'Cancelled'
    END AS StatusName,
    COUNT(*) AS OrderCount,
    SUM(TotalAmount) AS TotalValue
FROM dbo.Orders
GROUP BY Status
ORDER BY Status;

PRINT '';
PRINT '--- Verification complete ---';
GO
