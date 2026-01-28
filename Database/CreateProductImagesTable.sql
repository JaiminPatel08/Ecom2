IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'store')
    EXEC('CREATE SCHEMA store');
GO

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'store.ProductImages') AND type in (N'U'))
BEGIN
    CREATE TABLE store.ProductImages
    (
        ProductImageId INT IDENTITY(1,1) PRIMARY KEY,
        ProductId INT NOT NULL,
        ImageUrl NVARCHAR(1000) NOT NULL,
        IsPrimary BIT NOT NULL DEFAULT (0),
        CONSTRAINT FK_ProductImages_Products FOREIGN KEY (ProductId) 
            REFERENCES store.Products(ProductId) 
            ON DELETE CASCADE
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ProductImages_ProductId' AND object_id = OBJECT_ID(N'store.ProductImages'))
BEGIN
    CREATE INDEX IX_ProductImages_ProductId ON store.ProductImages(ProductId);
END
GO
