USE UrbanStoreDB;
GO

PRINT 'Creating store.Orders...';

IF NOT EXISTS (
    SELECT 1 FROM sys.tables 
    WHERE name = N'Orders' 
      AND schema_id = SCHEMA_ID(N'store')
)
BEGIN
    CREATE TABLE store.Orders (
        OrderId INT IDENTITY PRIMARY KEY,
        UserId INT NOT NULL,
        AddressId INT NOT NULL,
        OrderNumber NVARCHAR(50) NOT NULL,
        OrderStatus NVARCHAR(30) NOT NULL DEFAULT 'Pending',
        PaymentStatus NVARCHAR(30) NOT NULL DEFAULT 'Pending',
        SubTotal DECIMAL(10,2) NOT NULL,
        TaxAmount DECIMAL(10,2) NOT NULL DEFAULT 0,
        ShippingAmount DECIMAL(10,2) NOT NULL DEFAULT 0,
        TotalAmount DECIMAL(10,2) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        UpdatedAt DATETIME2 NULL
    );
END
GO

-- Constraints
ALTER TABLE store.Orders
ADD CONSTRAINT FK_Orders_Users 
FOREIGN KEY (UserId) REFERENCES store.Users(UserId);
GO

ALTER TABLE store.Orders
ADD CONSTRAINT FK_Orders_UserAddresses 
FOREIGN KEY (AddressId) REFERENCES store.UserAddresses(AddressId);
GO

-- Indexes
CREATE UNIQUE NONCLUSTERED INDEX UQ_Orders_OrderNumber 
ON store.Orders(OrderNumber);
GO

CREATE NONCLUSTERED INDEX IX_Orders_UserId 
ON store.Orders(UserId);
GO

PRINT 'Orders table ready.';
GO
