-- 06_Add_Order_Address_And_Hardening.sql

USE UrbanStoreDB;
GO

-- 1. Add AddressId to Orders
IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'AddressId' AND Object_ID = Object_ID(N'store.Orders'))
BEGIN
    ALTER TABLE store.Orders ADD AddressId INT NOT NULL DEFAULT 0;
    PRINT 'Added AddressId column to store.Orders';
END
GO

-- 2. Add Foreign Key for AddressId
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'store.FK_Orders_UserAddresses_AddressId'))
BEGIN
    ALTER TABLE store.Orders
    ADD CONSTRAINT FK_Orders_UserAddresses_AddressId
    FOREIGN KEY (AddressId) REFERENCES store.UserAddresses (AddressId)
    ON DELETE NO ACTION; -- Don't delete order if address deleted (though address soft delete preferred)
    PRINT 'Added FK_Orders_UserAddresses_AddressId';
END
GO

-- 3. Hardening: Ensure OrderItems FKs exist (Safety Check)
-- Usually created by EF, but ensuring here as requested
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'store.FK_OrderItems_Orders_OrderId'))
BEGIN
    ALTER TABLE store.OrderItems
    ADD CONSTRAINT FK_OrderItems_Orders_OrderId
    FOREIGN KEY (OrderId) REFERENCES store.Orders (OrderId)
    ON DELETE NO ACTION; -- Prevent accidental deletion of orders with items
    PRINT 'Added FK_OrderItems_Orders_OrderId';
END
GO

-- 4. Performance Index
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_OrderItems_OrderId' AND object_id = OBJECT_ID(N'store.OrderItems'))
BEGIN
    CREATE INDEX IX_OrderItems_OrderId ON store.OrderItems(OrderId);
    PRINT 'Added Index IX_OrderItems_OrderId';
END
GO

PRINT 'Phase 8 Database Updates Complete.';
