-- Ensure 'store' schema exists
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'store')
    EXEC('CREATE SCHEMA store');
GO

-- Create Categories table if it does not exist
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'store.Categories') AND type = N'U')
BEGIN
CREATE TABLE store.Categories
(
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Categories_IsActive DEFAULT (1),
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Categories_CreatedAt DEFAULT SYSUTCDATETIME()
);
CREATE UNIQUE INDEX UX_Categories_CategoryName ON store.Categories(CategoryName);
END
GO

-- Insert required electronics categories if they do not already exist
IF NOT EXISTS (SELECT 1 FROM store.Categories WHERE CategoryName = N'Laptop')
    INSERT INTO store.Categories (CategoryName, Description) VALUES (N'Laptop', N'Laptop computers and ultrabooks.');
IF NOT EXISTS (SELECT 1 FROM store.Categories WHERE CategoryName = N'Mobile Phone')
    INSERT INTO store.Categories (CategoryName, Description) VALUES (N'Mobile Phone', N'Smartphones and mobile devices.');
IF NOT EXISTS (SELECT 1 FROM store.Categories WHERE CategoryName = N'Smart Watch')
    INSERT INTO store.Categories (CategoryName, Description) VALUES (N'Smart Watch', N'Smart watches and wearable devices.');
IF NOT EXISTS (SELECT 1 FROM store.Categories WHERE CategoryName = N'PC Components')
    INSERT INTO store.Categories (CategoryName, Description) VALUES (N'PC Components', N'Components and parts for desktop PCs (CPU, GPU, RAM, etc.).');
IF NOT EXISTS (SELECT 1 FROM store.Categories WHERE CategoryName = N'Headphones')
    INSERT INTO store.Categories (CategoryName, Description) VALUES (N'Headphones', N'Wired and wireless headphones and earphones.');
IF NOT EXISTS (SELECT 1 FROM store.Categories WHERE CategoryName = N'Chargers & Cables')
    INSERT INTO store.Categories (CategoryName, Description) VALUES (N'Chargers & Cables', N'Charging adapters, USB/Type-C cables and power accessories.');
IF NOT EXISTS (SELECT 1 FROM store.Categories WHERE CategoryName = N'Gaming')
    INSERT INTO store.Categories (CategoryName, Description) VALUES (N'Gaming', N'Gaming consoles, accessories and peripherals.');
GO

-- Create Products table if it does not exist (safe, will not overwrite existing)
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'store.Products') AND type = N'U')
BEGIN
CREATE TABLE store.Products
(
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(200) NOT NULL,
    Price DECIMAL(18,2) NOT NULL DEFAULT (0.00),
    Stock INT NOT NULL DEFAULT (0),
    Brand NVARCHAR(150) NULL,
    CategoryId INT NULL,
    MainImageUrl NVARCHAR(1000) NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Products_IsActive DEFAULT (1),
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT SYSUTCDATETIME()
);
CREATE INDEX IX_Products_CategoryId ON store.Products(CategoryId);
END
GO

-- Add foreign key constraint if not already present and both tables exist
IF EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'store.Products') AND type = N'U')
   AND EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'store.Categories') AND type = N'U')
   AND NOT EXISTS (
       SELECT 1 FROM sys.foreign_keys fk
       WHERE fk.name = N'FK_Products_Categories'
         AND fk.parent_object_id = OBJECT_ID(N'store.Products')
   )
BEGIN
    ALTER TABLE store.Products
    ADD CONSTRAINT FK_Products_Categories
        FOREIGN KEY (CategoryId) REFERENCES store.Categories(CategoryId)
        ON DELETE SET NULL
        ON UPDATE NO ACTION;
END
GO