-- ============================================================
-- 05-seed-data.sql
-- Inserts realistic sample data for development and testing.
--
-- Customers: 20 records across India, USA, UK, Germany, Australia
-- Orders   : 40 records with varied statuses and dates
--
-- Run after 03-create-tables.sql
-- ============================================================

USE EnterpriseAssistant;
GO

-- Guard: only seed if the table is empty
IF EXISTS (SELECT 1 FROM dbo.Customers)
BEGIN
    PRINT 'Seed data already present — skipping.';
    RETURN;
END
GO

-- ----------------------------------------------------------------
-- Customers
-- Status: 1=Active  2=Inactive  3=Suspended
-- TotalPurchaseAmount > 100000 → premium customer
-- ----------------------------------------------------------------
DECLARE @c1  UNIQUEIDENTIFIER = NEWID();
DECLARE @c2  UNIQUEIDENTIFIER = NEWID();
DECLARE @c3  UNIQUEIDENTIFIER = NEWID();
DECLARE @c4  UNIQUEIDENTIFIER = NEWID();
DECLARE @c5  UNIQUEIDENTIFIER = NEWID();
DECLARE @c6  UNIQUEIDENTIFIER = NEWID();
DECLARE @c7  UNIQUEIDENTIFIER = NEWID();
DECLARE @c8  UNIQUEIDENTIFIER = NEWID();
DECLARE @c9  UNIQUEIDENTIFIER = NEWID();
DECLARE @c10 UNIQUEIDENTIFIER = NEWID();
DECLARE @c11 UNIQUEIDENTIFIER = NEWID();
DECLARE @c12 UNIQUEIDENTIFIER = NEWID();
DECLARE @c13 UNIQUEIDENTIFIER = NEWID();
DECLARE @c14 UNIQUEIDENTIFIER = NEWID();
DECLARE @c15 UNIQUEIDENTIFIER = NEWID();
DECLARE @c16 UNIQUEIDENTIFIER = NEWID();
DECLARE @c17 UNIQUEIDENTIFIER = NEWID();
DECLARE @c18 UNIQUEIDENTIFIER = NEWID();
DECLARE @c19 UNIQUEIDENTIFIER = NEWID();
DECLARE @c20 UNIQUEIDENTIFIER = NEWID();

INSERT INTO dbo.Customers
    (Id, Name, Country, Status, Email, TotalPurchaseAmount, CreatedAt, UpdatedAt)
VALUES
-- India — mix of premium/standard/inactive
(@c1,  'Tata Consultancy Services', 'India',     1, 'procurement@tcs.co.in',      245000.00, '2023-03-15 08:00:00 +05:30', '2026-05-01 10:00:00 +05:30'),
(@c2,  'Infosys Limited',           'India',     1, 'vendor@infosys.com',          185000.00, '2023-06-20 09:30:00 +05:30', '2026-04-10 14:00:00 +05:30'),
(@c3,  'Wipro Technologies',        'India',     1, 'supply@wipro.com',             72000.00, '2024-01-05 11:00:00 +05:30', '2026-03-22 09:00:00 +05:30'),
(@c4,  'HCL Technologies',          'India',     2, 'orders@hcl.com',               48000.00, '2022-11-10 07:45:00 +05:30', '2025-12-01 16:00:00 +05:30'),
(@c5,  'Reliance Retail',           'India',     1, 'b2b@relianceretail.com',      320000.00, '2022-04-01 06:00:00 +05:30', '2026-06-01 08:30:00 +05:30'),

-- USA
(@c6,  'Acme Corporation',          'USA',       1, 'purchasing@acme.com',         150000.00, '2023-07-19 14:00:00 -05:00', '2026-05-15 11:00:00 -05:00'),
(@c7,  'Globex Industries',         'USA',       1, 'orders@globex.com',            63000.00, '2024-02-28 09:00:00 -05:00', '2026-04-30 13:00:00 -05:00'),
(@c8,  'Initech Solutions',         'USA',       3, 'supply@initech.com',           12000.00, '2021-09-14 10:00:00 -05:00', '2023-06-01 09:00:00 -05:00'),
(@c9,  'Umbrella Corp',             'USA',       1, 'vendor@umbrella.com',         410000.00, '2020-12-01 08:00:00 -05:00', '2026-06-10 12:00:00 -05:00'),
(@c10, 'Soylent Corp',              'USA',       2, 'b2b@soylent.com',              28000.00, '2022-08-07 15:30:00 -05:00', '2025-11-20 10:00:00 -05:00'),

-- UK
(@c11, 'Dunder Mifflin UK',         'UK',        1, 'paper@dundermifflin.co.uk',    95000.00, '2023-09-01 09:00:00 +01:00', '2026-05-20 16:00:00 +01:00'),
(@c12, 'Pied Piper Europe',         'UK',        1, 'orders@piedpiper.co.uk',      210000.00, '2024-03-11 10:00:00 +00:00', '2026-06-01 09:00:00 +00:00'),

-- Germany
(@c13, 'Hooli GmbH',                'Germany',   1, 'einkauf@hooli.de',            175000.00, '2023-01-22 08:00:00 +01:00', '2026-04-15 14:30:00 +01:00'),
(@c14, 'Vandelay Industries GmbH',  'Germany',   2, 'bestellung@vandelay.de',       31000.00, '2022-05-30 07:00:00 +01:00', '2024-10-01 09:00:00 +01:00'),

-- Australia
(@c15, 'Bluestone Mining',          'Australia', 1, 'supply@bluestone.com.au',     500000.00, '2021-07-04 06:00:00 +10:00', '2026-06-11 11:00:00 +10:00'),
(@c16, 'Koala Digital',             'Australia', 1, 'vendor@koaladigital.com.au',   55000.00, '2024-05-18 08:30:00 +10:00', '2026-06-05 10:00:00 +10:00'),

-- Japan
(@c17, 'Kaisen Systems',            'Japan',     1, 'orders@kaisen.co.jp',         130000.00, '2023-04-01 09:00:00 +09:00', '2026-05-10 13:00:00 +09:00'),

-- Brazil
(@c18, 'Empresa Global',            'Brazil',    1, 'compras@empresaglobal.com.br',  82000.00, '2024-01-15 08:00:00 -03:00', '2026-04-20 10:00:00 -03:00'),

-- India (this year — to test date filter "created this year")
(@c19, 'Neon Technologies',         'India',     1, 'purchase@neontech.in',         15000.00, '2026-02-10 10:00:00 +05:30', '2026-06-01 09:00:00 +05:30'),
(@c20, 'Quantum Soft India',        'India',     1, 'orders@quantumsoft.in',       125000.00, '2026-04-22 11:00:00 +05:30', '2026-06-10 14:00:00 +05:30');

PRINT '20 customer records inserted.';
GO


-- ----------------------------------------------------------------
-- Orders
-- Status: 1=Pending 2=Confirmed 3=Shipped 4=Delivered 5=Cancelled
-- ----------------------------------------------------------------
-- Re-select customer IDs by name so this block is idempotent
INSERT INTO dbo.Orders (Id, CustomerId, Status, TotalAmount, OrderDate, DeliveryDate, CreatedAt)
SELECT
    NEWID(),
    c.Id,
    o.Status,
    o.TotalAmount,
    o.OrderDate,
    o.DeliveryDate,
    o.OrderDate
FROM (VALUES
    -- TCS orders
    ('Tata Consultancy Services', 4, 45000.00,  '2026-01-10 08:00:00 +05:30', '2026-01-25 08:00:00 +05:30'),
    ('Tata Consultancy Services', 4, 80000.00,  '2026-03-05 08:00:00 +05:30', '2026-03-20 08:00:00 +05:30'),
    ('Tata Consultancy Services', 2,120000.00,  '2026-05-01 08:00:00 +05:30', NULL),

    -- Infosys orders
    ('Infosys Limited',           4, 30000.00,  '2025-11-15 09:00:00 +05:30', '2025-12-01 09:00:00 +05:30'),
    ('Infosys Limited',           3, 55000.00,  '2026-04-10 09:00:00 +05:30', NULL),
    ('Infosys Limited',           1, 100000.00, '2026-06-01 09:00:00 +05:30', NULL),

    -- Wipro orders
    ('Wipro Technologies',        4, 22000.00,  '2025-12-20 11:00:00 +05:30', '2026-01-05 11:00:00 +05:30'),
    ('Wipro Technologies',        2, 50000.00,  '2026-05-15 11:00:00 +05:30', NULL),

    -- Reliance Retail orders
    ('Reliance Retail',           4,200000.00,  '2025-10-01 06:00:00 +05:30', '2025-10-20 06:00:00 +05:30'),
    ('Reliance Retail',           4,120000.00,  '2026-01-20 06:00:00 +05:30', '2026-02-10 06:00:00 +05:30'),
    ('Reliance Retail',           3, 80000.00,  '2026-05-25 06:00:00 +05:30', NULL),

    -- Acme Corporation orders
    ('Acme Corporation',          4, 75000.00,  '2026-02-14 14:00:00 -05:00', '2026-03-01 14:00:00 -05:00'),
    ('Acme Corporation',          2, 75000.00,  '2026-05-20 14:00:00 -05:00', NULL),

    -- Umbrella Corp orders
    ('Umbrella Corp',             4,300000.00,  '2025-09-01 08:00:00 -05:00', '2025-09-30 08:00:00 -05:00'),
    ('Umbrella Corp',             4,110000.00,  '2026-02-01 08:00:00 -05:00', '2026-02-28 08:00:00 -05:00'),
    ('Umbrella Corp',             1,  5000.00,  '2026-06-10 08:00:00 -05:00', NULL),

    -- Pied Piper Europe orders
    ('Pied Piper Europe',         4,105000.00,  '2025-12-01 10:00:00 +00:00', '2025-12-20 10:00:00 +00:00'),
    ('Pied Piper Europe',         3,105000.00,  '2026-04-15 10:00:00 +00:00', NULL),

    -- Hooli GmbH orders
    ('Hooli GmbH',                4, 90000.00,  '2026-01-08 08:00:00 +01:00', '2026-01-30 08:00:00 +01:00'),
    ('Hooli GmbH',                2, 85000.00,  '2026-05-01 08:00:00 +01:00', NULL),

    -- Bluestone Mining orders
    ('Bluestone Mining',          4,250000.00,  '2026-01-03 06:00:00 +10:00', '2026-01-28 06:00:00 +10:00'),
    ('Bluestone Mining',          4,150000.00,  '2026-03-10 06:00:00 +10:00', '2026-04-01 06:00:00 +10:00'),
    ('Bluestone Mining',          3,100000.00,  '2026-05-20 06:00:00 +10:00', NULL),

    -- Kaisen Systems orders
    ('Kaisen Systems',            4, 65000.00,  '2026-02-20 09:00:00 +09:00', '2026-03-10 09:00:00 +09:00'),
    ('Kaisen Systems',            2, 65000.00,  '2026-05-10 09:00:00 +09:00', NULL),

    -- Globex Industries orders
    ('Globex Industries',         5, 20000.00,  '2024-06-01 09:00:00 -05:00', NULL),
    ('Globex Industries',         4, 43000.00,  '2026-03-15 09:00:00 -05:00', '2026-04-01 09:00:00 -05:00'),

    -- Neon Technologies (this year, India)
    ('Neon Technologies',         1,  8000.00,  '2026-03-01 10:00:00 +05:30', NULL),
    ('Neon Technologies',         2,  7000.00,  '2026-05-28 10:00:00 +05:30', NULL),

    -- Quantum Soft India (this year, India, premium)
    ('Quantum Soft India',        2, 60000.00,  '2026-05-01 11:00:00 +05:30', NULL),
    ('Quantum Soft India',        1, 65000.00,  '2026-06-10 11:00:00 +05:30', NULL),

    -- Dunder Mifflin UK orders
    ('Dunder Mifflin UK',         4, 45000.00,  '2025-08-15 09:00:00 +01:00', '2025-09-05 09:00:00 +01:00'),
    ('Dunder Mifflin UK',         3, 50000.00,  '2026-04-01 09:00:00 +01:00', NULL),

    -- Empresa Global orders
    ('Empresa Global',            4, 40000.00,  '2026-01-25 08:00:00 -03:00', '2026-02-15 08:00:00 -03:00'),
    ('Empresa Global',            2, 42000.00,  '2026-05-05 08:00:00 -03:00', NULL),

    -- Koala Digital orders
    ('Koala Digital',             2, 30000.00,  '2026-04-20 08:30:00 +10:00', NULL),
    ('Koala Digital',             1, 25000.00,  '2026-06-08 08:30:00 +10:00', NULL),

    -- HCL Technologies (inactive customer, has old orders)
    ('HCL Technologies',          4, 48000.00,  '2024-03-01 07:45:00 +05:30', '2024-04-01 07:45:00 +05:30'),

    -- Initech Solutions (suspended customer, has old orders)
    ('Initech Solutions',         5, 12000.00,  '2022-06-01 10:00:00 -05:00', NULL)

) AS o(CustomerName, Status, TotalAmount, OrderDate, DeliveryDate)
JOIN dbo.Customers c ON c.Name = o.CustomerName;

PRINT '40 order records inserted.';
GO

-- Sanity check
SELECT
    'Customers' AS [Table], COUNT(*) AS [RowCount] FROM dbo.Customers
UNION ALL
SELECT
    'Orders',               COUNT(*) FROM dbo.Orders;
GO
