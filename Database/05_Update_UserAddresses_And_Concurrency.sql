-- 05_Update_UserAddresses_And_Concurrency.sql

USE UrbanStoreDB;
GO

-- 1. Update UserAddresses Table (Add new columns safely)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Name' AND Object_ID = Object_ID(N'store.UserAddresses'))
BEGIN
    ALTER TABLE store.UserAddresses ADD Name NVARCHAR(100) NOT NULL DEFAULT '';
    PRINT 'Added Name column to UserAddresses';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Phone' AND Object_ID = Object_ID(N'store.UserAddresses'))
BEGIN
    ALTER TABLE store.UserAddresses ADD Phone NVARCHAR(20) NOT NULL DEFAULT '';
    PRINT 'Added Phone column to UserAddresses';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Email' AND Object_ID = Object_ID(N'store.UserAddresses'))
BEGIN
    ALTER TABLE store.UserAddresses ADD Email NVARCHAR(100) NOT NULL DEFAULT '';
    PRINT 'Added Email column to UserAddresses';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'CreatedAt' AND Object_ID = Object_ID(N'store.UserAddresses'))
BEGIN
    ALTER TABLE store.UserAddresses ADD CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME();
    PRINT 'Added CreatedAt column to UserAddresses';
END
GO

-- 2. Concurrency: Add RowVersion to Products
IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'RowVersion' AND Object_ID = Object_ID(N'store.Products'))
BEGIN
    ALTER TABLE store.Products
    ADD RowVersion ROWVERSION;
    PRINT 'Column RowVersion added to store.Products.';
END
GO

-- 3. Performance Indexes
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_Products_IsActive' AND object_id = OBJECT_ID(N'store.Products'))
BEGIN
    CREATE INDEX IX_Products_IsActive ON store.Products(IsActive);
    PRINT 'Added Index IX_Products_IsActive';
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_Categories_IsActive' AND object_id = OBJECT_ID(N'store.Categories'))
BEGIN
    CREATE INDEX IX_Categories_IsActive ON store.Categories(IsActive);
    PRINT 'Added Index IX_Categories_IsActive';
END
GO

PRINT 'Phase 7 Database Updates Complete.';
