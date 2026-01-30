IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[store].[Products]') 
    AND name = 'UpdatedAt'
)
BEGIN
    ALTER TABLE [store].[Products]
    ADD [UpdatedAt] DATETIME2 NULL;
END
GO
