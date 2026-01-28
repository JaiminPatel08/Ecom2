DROP INDEX IF EXISTS IX_Products_CategoryId ON store.Products;
GO

----

UPDATE store.Products
SET CategoryId = (
    SELECT TOP 1 CategoryId FROM store.Categories ORDER BY CategoryId
)
WHERE CategoryId IS NULL;
GO

---

ALTER TABLE store.Products
ALTER COLUMN CategoryId INT NOT NULL;
GO

---

CREATE NONCLUSTERED INDEX IX_Products_CategoryId
ON store.Products(CategoryId);
GO

---

IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys
    WHERE name = 'FK_Products_Categories'
)
BEGIN
    ALTER TABLE store.Products
    ADD CONSTRAINT FK_Products_Categories
    FOREIGN KEY (CategoryId)
    REFERENCES store.Categories(CategoryId);
END
GO


---