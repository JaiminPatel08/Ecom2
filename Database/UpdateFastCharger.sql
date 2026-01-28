-- Add Description column to Products table
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'Description' AND Object_ID = Object_ID(N'store.Products'))
BEGIN
    ALTER TABLE store.Products ADD Description NVARCHAR(MAX) NULL;
END
GO

DECLARE @ProductId INT;
SELECT @ProductId = ProductId FROM store.Products WHERE ProductName = 'Fast Charger 65W';

-- Update Main Image and Description for Fast Charger
UPDATE store.Products
SET MainImageUrl = 'images/Products/charger_front.png',
    Description = 'Experience rapid charging with the PowerHigh 65W GaN Fast Charger. Designed for efficiency and portability, this charger is compatible with laptops, tablets, and smartphones. Its GaN technology ensures cooler operation and a compact form factor.'
WHERE ProductId = @ProductId;

-- Insert Side Image (Secondary)
-- Check if exists first to avoid duplicates if re-run
IF NOT EXISTS (SELECT 1 FROM store.ProductImages WHERE ProductId = @ProductId AND ImageUrl = 'images/Products/charger_side.png')
BEGIN
    INSERT INTO store.ProductImages (ProductId, ImageUrl, IsPrimary)
    VALUES (@ProductId, 'images/Products/charger_side.png', 0);
END

-- Insert Specifications
-- Clear existing to avoid duplicates/conflicts during development
DELETE FROM store.ProductSpecifications WHERE ProductId = @ProductId;

INSERT INTO store.ProductSpecifications (ProductId, SpecKey, SpecValue, DisplayOrder)
VALUES 
(@ProductId, 'Power Output', '65W Max', 1),
(@ProductId, 'Technology', 'GaN (Gallium Nitride)', 2),
(@ProductId, 'Ports', '1x USB-C, 1x USB-A', 3),
(@ProductId, 'Input', '100-240V ~ 50/60Hz', 4),
(@ProductId, 'Compatibility', 'Universal (PD 3.0, QC 4.0)', 5),
(@ProductId, 'Color', 'White', 6);
GO
