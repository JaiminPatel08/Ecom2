-- 04_Final_Schema_Hardening.sql
-- Run this script to apply final hardening rules and concurrency features

USE UrbanStoreDB;
GO

-- 1. Foreign Key: Products -> Categories
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'store.FK_Products_Categories') AND parent_object_id = OBJECT_ID(N'store.Products'))
BEGIN
    ALTER TABLE store.Products
    ADD CONSTRAINT FK_Products_Categories
    FOREIGN KEY (CategoryId)
    REFERENCES store.Categories(CategoryId);
    PRINT 'Foreign Key FK_Products_Categories added.';
END
ELSE
BEGIN
    PRINT 'Foreign Key FK_Products_Categories already exists.';
END
GO

-- 2. Index: Products(CategoryId) for faster joins
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_Products_CategoryId' AND object_id = OBJECT_ID(N'store.Products'))
BEGIN
    CREATE INDEX IX_Products_CategoryId
    ON store.Products(CategoryId);
    PRINT 'Index IX_Products_CategoryId created.';
END
ELSE
BEGIN
    PRINT 'Index IX_Products_CategoryId already exists.';
END
GO

-- 3. Check Constraint: Stock must be >= 0
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = OBJECT_ID(N'store.CK_Products_Stock_NonNegative'))
BEGIN
    ALTER TABLE store.Products
    ADD CONSTRAINT CK_Products_Stock_NonNegative
    CHECK (Stock >= 0);
    PRINT 'Check Constraint CK_Products_Stock_NonNegative added.';
END
ELSE
BEGIN
    PRINT 'Check Constraint CK_Products_Stock_NonNegative already exists.';
END
GO

-- 4. Concurrency: Add RowVersion to Categories
IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'RowVersion' AND Object_ID = Object_ID(N'store.Categories'))
BEGIN
    ALTER TABLE store.Categories
    ADD RowVersion ROWVERSION;
    PRINT 'Column RowVersion added to store.Categories.';
END
ELSE
BEGIN
    PRINT 'Column RowVersion already exists in store.Categories.';
END
GO

PRINT 'Database hardening complete.';
