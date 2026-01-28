-- Variables for ProductIds
DECLARE @LaptopId INT, @HeadphonesId INT, @WatchId INT, @KeyboardId INT;

SELECT @LaptopId = ProductId FROM store.Products WHERE ProductName = 'UltraBook Pro 14';
SELECT @HeadphonesId = ProductId FROM store.Products WHERE ProductName = 'Wireless Headphones X1';
SELECT @WatchId = ProductId FROM store.Products WHERE ProductName = 'Smart Watch Series 7';
SELECT @KeyboardId = ProductId FROM store.Products WHERE ProductName = 'Mechanical Keyboard';

-- 1. UltraBook Pro 14
UPDATE store.Products 
SET Description = 'The UltraBook Pro 14 combines power and portability in a sleek aluminum chassis. Featuring the latest M2 processor, a stunning 4K Retina display, and all-day battery life, it is perfect for professionals and creatives on the go.'
WHERE ProductId = @LaptopId;

-- Clear old specs/images if any to avoid dupes/conflicts
DELETE FROM store.ProductSpecifications WHERE ProductId = @LaptopId;
DELETE FROM store.ProductImages WHERE ProductId = @LaptopId AND IsPrimary = 0;

INSERT INTO store.ProductSpecifications (ProductId, SpecKey, SpecValue, DisplayOrder) VALUES
(@LaptopId, 'Processor', 'M2 Pro Chip', 1),
(@LaptopId, 'RAM', '16GB Unified Memory', 2),
(@LaptopId, 'Storage', '512GB SSD', 3),
(@LaptopId, 'Display', '14-inch Liquid Retina XDR', 4),
(@LaptopId, 'Battery', 'Up to 18 hours', 5);

-- Link existing secondary images
IF EXISTS (SELECT 1 FROM store.Products WHERE ProductId = @LaptopId)
BEGIN
    INSERT INTO store.ProductImages (ProductId, ImageUrl, IsPrimary) VALUES 
    (@LaptopId, 'images/Products/laptop_back.png', 0),
    (@LaptopId, 'images/Products/laptop.png', 0); -- Assuming this is a different view
END

-- 2. Wireless Headphones X1
UPDATE store.Products 
SET Description = 'Immerse yourself in pure sound with the Wireless Headphones X1. Featuring industry-leading active noise cancellation, 30-hour battery life, and plush memory foam ear cups for all-day comfort.'
WHERE ProductId = @HeadphonesId;

DELETE FROM store.ProductSpecifications WHERE ProductId = @HeadphonesId;
DELETE FROM store.ProductImages WHERE ProductId = @HeadphonesId AND IsPrimary = 0;

INSERT INTO store.ProductSpecifications (ProductId, SpecKey, SpecValue, DisplayOrder) VALUES
(@HeadphonesId, 'Type', 'Over-Ear Wireless', 1),
(@HeadphonesId, 'Connectivity', 'Bluetooth 5.2', 2),
(@HeadphonesId, 'Battery Life', '30 Hours (ANC On)', 3),
(@HeadphonesId, 'Noise Cancelling', 'Active (ANC)', 4),
(@HeadphonesId, 'Water Resistance', 'IPX4', 5);

-- Link existing secondary images (if any match, headphones.png might be different)
INSERT INTO store.ProductImages (ProductId, ImageUrl, IsPrimary) VALUES 
(@HeadphonesId, 'images/Products/headphones.png', 0);

-- 3. Smart Watch Series 7
UPDATE store.Products 
SET Description = 'Stay connected and healthy with the Smart Watch Series 7. With its largest Always-On Retina display, advanced health sensors for blood oxygen and ECG, and durable crack-resistant front crystal.'
WHERE ProductId = @WatchId;

DELETE FROM store.ProductSpecifications WHERE ProductId = @WatchId;
DELETE FROM store.ProductImages WHERE ProductId = @WatchId AND IsPrimary = 0;

INSERT INTO store.ProductSpecifications (ProductId, SpecKey, SpecValue, DisplayOrder) VALUES
(@WatchId, 'Case Size', '45mm', 1),
(@WatchId, 'Connectivity', 'GPS + Cellular', 2),
(@WatchId, 'Sensors', 'Blood Oxygen, ECG', 3),
(@WatchId, 'Water Resistance', 'WR50 (Swimproof)', 4),
(@WatchId, 'Display', 'Always-On Retina', 5);

-- Link existing secondary images
INSERT INTO store.ProductImages (ProductId, ImageUrl, IsPrimary) VALUES 
(@WatchId, 'images/Products/smartwatch_side.png', 0),
(@WatchId, 'images/Products/smartwatch_back.png', 0),
(@WatchId, 'images/Products/smartwatch_top.png', 0);

-- 4. Mechanical Keyboard
UPDATE store.Products 
SET Description = 'Elevate your typing experience with the KeyPro Mechanical Keyboard. partial customizable RGB lighting, durable mechanical switches rated for 50 million keystrokes, and a compact tenkeyless design.'
WHERE ProductId = @KeyboardId;

DELETE FROM store.ProductSpecifications WHERE ProductId = @KeyboardId;
-- No secondary images known for keyboard yet
DELETE FROM store.ProductImages WHERE ProductId = @KeyboardId AND IsPrimary = 0;

INSERT INTO store.ProductSpecifications (ProductId, SpecKey, SpecValue, DisplayOrder) VALUES
(@KeyboardId, 'Switch Type', 'Blue Mechanical', 1),
(@KeyboardId, 'Backlight', 'RGB Customizable', 2),
(@KeyboardId, 'Connectivity', 'Wired USB-C', 3),
(@KeyboardId, 'Keycap Material', 'Double-shot PBT', 4),
(@KeyboardId, 'Layout', 'TKL (87 Keys)', 5);
GO
