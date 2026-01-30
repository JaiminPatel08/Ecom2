/*
USE UrbanStoreDB;
GO

SELECT
    ProductId,
    ProductName,
    Price,
    IsActive,
    CategoryId
FROM store.Products
ORDER BY ProductId DESC;

*/

-- EXEC sp_help 'store.Orders';

-- ProductAdded --------------------------------------------------
/*
USE UrbanStoreDB;
GO

SELECT
    ProductId,
    ProductName,
    Price,
    IsActive,
    CategoryId
FROM store.Products
ORDER BY ProductId DESC;

*/


-- ProductImage --------------------------------------------------
/*
USE UrbanStoreDB;
GO

SELECT
    pi.ProductId,
    p.ProductName,
    pi.ImageUrl,
    pi.IsMain
FROM store.ProductImages pi
JOIN store.Products p
    ON p.ProductId = pi.ProductId
ORDER BY pi.ProductId DESC;

*/
-- Image Path ----------------------------------------------------
/*
USE UrbanStoreDB;
GO

SELECT DISTINCT ImageUrl
FROM store.ProductImages;
*/


-- Catagory Visibile ---------------------------------------------
/*
USE UrbanStoreDB;
GO

SELECT
    p.ProductName,
    p.IsActive AS ProductActive,
    c.CategoryName,
    c.IsActive AS CategoryActive
FROM store.Products p
JOIN store.Categories c
    ON c.CategoryId = p.CategoryId;
*/


-- Product Specification -----------------------------------------
/*
USE UrbanStoreDB;
GO

SELECT
    ps.ProductId,
    p.ProductName,
    ps.SpecKey,
    ps.SpecValue
FROM store.ProductSpecifications ps
JOIN store.Products p
    ON p.ProductId = ps.ProductId
ORDER BY ps.ProductId;
*/


-- ProductEdit ---------------------------------------------------
/*
USE UrbanStoreDB;
GO

SELECT 
    ProductId,
    ProductName,
    Price,
    UpdatedAt,
    UpdatedBy
FROM store.Products
WHERE UpdatedAt IS NOT NULL
ORDER BY UpdatedAt DESC;
*/
