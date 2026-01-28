-- Ensure schema exists
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'store')
    EXEC('CREATE SCHEMA store');
GO

-- Create ElectronicsCategories table if it does not exist
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'store.ElectronicsCategories') AND type in (N'U'))
BEGIN
CREATE TABLE store.ElectronicsCategories
(
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_ElectronicsCategories_IsActive DEFAULT (1),
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ElectronicsCategories_CreatedAt DEFAULT SYSUTCDATETIME()
);
CREATE UNIQUE INDEX UX_ElectronicsCategories_CategoryName ON store.ElectronicsCategories(CategoryName);
END
GO

-- Insert electronics categories if they do not already exist
IF NOT EXISTS (SELECT 1 FROM store.ElectronicsCategories WHERE CategoryName = N'Laptop')
    INSERT INTO store.ElectronicsCategories (CategoryName, Description) VALUES (N'Laptop', N'Laptop computers and ultrabooks.');
IF NOT EXISTS (SELECT 1 FROM store.ElectronicsCategories WHERE CategoryName = N'Mobile Phone')
    INSERT INTO store.ElectronicsCategories (CategoryName, Description) VALUES (N'Mobile Phone', N'Smartphones and mobile devices.');
IF NOT EXISTS (SELECT 1 FROM store.ElectronicsCategories WHERE CategoryName = N'Smart Watch')
    INSERT INTO store.ElectronicsCategories (CategoryName, Description) VALUES (N'Smart Watch', N'Smart watches and wearable devices.');
IF NOT EXISTS (SELECT 1 FROM store.ElectronicsCategories WHERE CategoryName = N'PC Components')
    INSERT INTO store.ElectronicsCategories (CategoryName, Description) VALUES (N'PC Components', N'Components and parts for desktop PCs (CPU, GPU, RAM, etc.).');
IF NOT EXISTS (SELECT 1 FROM store.ElectronicsCategories WHERE CategoryName = N'Headphones')
    INSERT INTO store.ElectronicsCategories (CategoryName, Description) VALUES (N'Headphones', N'Wired and wireless headphones and earphones.');
IF NOT EXISTS (SELECT 1 FROM store.ElectronicsCategories WHERE CategoryName = N'Chargers & Cables')
    INSERT INTO store.ElectronicsCategories (CategoryName, Description) VALUES (N'Chargers & Cables', N'Charging adapters, USB/Type-C cables and power accessories.');
IF NOT EXISTS (SELECT 1 FROM store.ElectronicsCategories WHERE CategoryName = N'Gaming')
    INSERT INTO store.ElectronicsCategories (CategoryName, Description) VALUES (N'Gaming', N'Gaming consoles, accessories and peripherals.');
GO