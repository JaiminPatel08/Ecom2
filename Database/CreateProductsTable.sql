-- Ensure schema exists
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'store')
    EXEC('CREATE SCHEMA store');
GO

-- Create Products table if it does not exist
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'store.Products') AND type in (N'U'))
BEGIN
CREATE TABLE store.Products
(
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(200) NOT NULL,
    Price DECIMAL(18,2) NOT NULL DEFAULT (0.00),
    Stock INT NOT NULL DEFAULT (0),
    Brand NVARCHAR(150) NULL,
    CategoryId INT NULL,
    MainImageUrl NVARCHAR(1000) NULL, -- relative path under wwwroot (e.g. images/products/xyz.png)
    IsActive BIT NOT NULL CONSTRAINT DF_Products_IsActive DEFAULT (1),
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT SYSUTCDATETIME()
);
END
GO

-- Add foreign key constraint to existing Categories table (if not already present)
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys fk
    WHERE fk.name = 'FK_Products_Categories'
      AND fk.parent_object_id = OBJECT_ID(N'store.Products')
)
BEGIN
    ALTER TABLE store.Products
    ADD CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId)
        REFERENCES store.Categories(CategoryId)
        ON DELETE SET NULL
        ON UPDATE NO ACTION;
END
GO

-- Optional index on CategoryId for faster lookups
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Products_CategoryId' AND object_id = OBJECT_ID(N'store.Products'))
BEGIN
    CREATE INDEX IX_Products_CategoryId ON store.Products(CategoryId);
END
GO