USE UrbanStoreDB;
GO

PRINT 'Fixing Orders date index...';

-- Create index on CreatedAt instead of OrderDate
IF NOT EXISTS (
    SELECT 1 
    FROM sys.indexes 
    WHERE name = N'IX_Orders_CreatedAt'
      AND object_id = OBJECT_ID(N'store.Orders')
)
BEGIN
    PRINT 'Creating index IX_Orders_CreatedAt...';

    CREATE NONCLUSTERED INDEX IX_Orders_CreatedAt
    ON store.Orders(CreatedAt);
END
ELSE
BEGIN
    PRINT 'Index IX_Orders_CreatedAt already exists.';
END
GO

PRINT 'Orders index fix completed successfully.';
GO
