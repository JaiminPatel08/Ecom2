SELECT
    p.ProductId,
    p.ProductName,
    p.IsActive,
    p.CategoryId,
    c.CategoryName,
    c.IsActive AS CategoryIsActive
FROM store.Products p
LEFT JOIN store.Categories c
    ON p.CategoryId = c.CategoryId;
