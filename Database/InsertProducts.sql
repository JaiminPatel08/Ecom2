-- Insert products into store.Products using lookups for CategoryId

INSERT INTO store.Products (ProductName, Price, Stock, Brand, CategoryId, MainImageUrl, IsActive)
SELECT 'UltraBook Pro 14', 1299.00, 25, 'TechBrand', C.CategoryId, 'images/Products/laptop_front.png', 1
FROM store.Categories C WHERE C.CategoryName = 'Laptop';

INSERT INTO store.Products (ProductName, Price, Stock, Brand, CategoryId, MainImageUrl, IsActive)
SELECT 'Wireless Headphones X1', 199.99, 50, 'AudioMaster', C.CategoryId, 'images/Products/headphones-x1.png', 1
FROM store.Categories C WHERE C.CategoryName = 'Headphones';

INSERT INTO store.Products (ProductName, Price, Stock, Brand, CategoryId, MainImageUrl, IsActive)
SELECT 'Smart Watch Series 7', 299.50, 30, 'WearTech', C.CategoryId, 'images/Products/smartwatch.png', 1
FROM store.Categories C WHERE C.CategoryName = 'Smart Watch';

INSERT INTO store.Products (ProductName, Price, Stock, Brand, CategoryId, MainImageUrl, IsActive)
SELECT 'Mechanical Keyboard', 89.99, 75, 'KeyPro', C.CategoryId, 'images/Products/keyboard.png', 1
FROM store.Categories C WHERE C.CategoryName = 'Gaming';

INSERT INTO store.Products (ProductName, Price, Stock, Brand, CategoryId, MainImageUrl, IsActive)
SELECT 'Fast Charger 65W', 34.99, 100, 'PowerUp', C.CategoryId, 'images/Products/charger.png', 1
FROM store.Categories C WHERE C.CategoryName = 'Chargers & Cables';
GO
