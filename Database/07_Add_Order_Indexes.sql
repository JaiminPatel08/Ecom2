-- 1. Index on Orders.UserId for fast retrieval of user history
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Orders_UserId' AND object_id = OBJECT_ID('store.Orders'))
BEGIN
    CREATE INDEX IX_Orders_UserId ON store.Orders(UserId);
    PRINT 'Created Index IX_Orders_UserId';
END
GO

-- 2. Index on OrderItems.OrderId for fast retrieval of order details
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_OrderItems_OrderId' AND object_id = OBJECT_ID('store.OrderItems'))
BEGIN
    CREATE INDEX IX_OrderItems_OrderId ON store.OrderItems(OrderId);
    PRINT 'Created Index IX_OrderItems_OrderId';
END
GO
