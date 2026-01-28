IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'store')
    EXEC('CREATE SCHEMA store');
GO

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'store.ProductSpecifications') AND type in (N'U'))
BEGIN
    CREATE TABLE store.ProductSpecifications
    (
        SpecificationId INT IDENTITY(1,1) PRIMARY KEY,
        ProductId INT NOT NULL,
        SpecKey NVARCHAR(100) NOT NULL,
        SpecValue NVARCHAR(500) NOT NULL,
        DisplayOrder INT NOT NULL DEFAULT (0),
        CONSTRAINT FK_ProductSpecifications_Products FOREIGN KEY (ProductId) 
            REFERENCES store.Products(ProductId) 
            ON DELETE CASCADE
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ProductSpecifications_ProductId' AND object_id = OBJECT_ID(N'store.ProductSpecifications'))
BEGIN
    CREATE INDEX IX_ProductSpecifications_ProductId ON store.ProductSpecifications(ProductId);
END
GO
