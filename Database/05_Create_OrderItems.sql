USE UrbanStoreDB;
GO

PRINT 'Starting creation of store.OrderItems table...';

------------------------------------------------------------
-- 1. Create OrderItems table (only if not exists)
------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1 
    FROM sys.tables 
    WHERE name = N'OrderItems'
      AND schema_id = SCHEMA_ID(N'store')
)
BEGIN
    PRINT 'Creating table store.OrderItems...';

    CREATE TABLE store.OrderItems (
        OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
        OrderId INT NOT NULL,
        ProductId INT NOT NULL,
        Quantity INT NOT NULL CHECK (Quantity > 0),
        Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
    );
END
ELSE
BEGIN
    PRINT 'Table store.OrderItems already exists.';
END
GO

------------------------------------------------------------
-- 2. Foreign Key: OrderItems → Orders
------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1 
    FROM sys.foreign_keys 
    WHERE name = N'FK_OrderItems_Orders'
      AND parent_object_id = OBJECT_ID(N'store.OrderItems')
)
BEGIN
    PRINT 'Adding FK_OrderItems_Orders...';

    ALTER TABLE store.OrderItems
    ADD CONSTRAINT FK_OrderItems_Orders
        FOREIGN KEY (OrderId)
        REFERENCES store.Orders(OrderId)
        ON DELETE CASCADE;
END
GO

------------------------------------------------------------
-- 3. Foreign Key: OrderItems → Products
------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1 
    FROM sys.foreign_keys 
    WHERE name = N'FK_OrderItems_Products'
      AND parent_object_id = OBJECT_ID(N'store.OrderItems')
)
BEGIN
    PRINT 'Adding FK_OrderItems_Products...';

    ALTER TABLE store.OrderItems
    ADD CONSTRAINT FK_OrderItems_Products
        FOREIGN KEY (ProductId)
        REFERENCES store.Products(ProductId)
        ON DELETE NO ACTION;
END
GO

------------------------------------------------------------
-- 4. Helpful Indexes (Performance)
------------------------------------------------------------
-- Index on OrderId
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_OrderItems_OrderId'
      AND object_id = OBJECT_ID(N'store.OrderItems')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_OrderItems_OrderId
    ON store.OrderItems(OrderId);
END
GO

-- Index on ProductId
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_OrderItems_ProductId'
      AND object_id = OBJECT_ID(N'store.OrderItems')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_OrderItems_ProductId
    ON store.OrderItems(ProductId);
END
GO

PRINT 'store.OrderItems table setup completed successfully.';
GO

------------------------------------------------------------
-- 5. Verification Queries
------------------------------------------------------------
PRINT '';
PRINT '=== VERIFICATION ===';

PRINT '1. Table columns:';
SELECT name, system_type_id, is_nullable
FROM sys.columns
WHERE object_id = OBJECT_ID(N'store.OrderItems');
GO

PRINT '2. Foreign Keys:';
SELECT name
FROM sys.foreign_keys
WHERE parent_object_id = OBJECT_ID(N'store.OrderItems');
GO

PRINT '3. Indexes:';
SELECT name
FROM sys.indexes
WHERE object_id = OBJECT_ID(N'store.OrderItems');
GO
