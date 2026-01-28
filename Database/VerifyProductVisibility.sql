SELECT 
    p.ProductId,
    p.ProductName,
    p.IsActive,
    p.CategoryId,
    c.CategoryName,
    c.IsActive AS CategoryIsActive
FROM Products p
LEFT JOIN Categories c ON p.CategoryId = c.CategoryId;
