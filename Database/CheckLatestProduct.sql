-- Check the last 5 products added to the database
SELECT TOP 5 
    ProductId, 
    ProductName, 
    Price,
    Stock,
    IsActive, 
    CreatedAt 
FROM store.Products 
ORDER BY ProductId DESC;
