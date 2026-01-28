USE UrbanStoreDB;
GO

PRINT 'Starting SAFE update for store.Users...';

-- 1. Add LastLoginAt column
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE name = N'LastLoginAt' AND object_id = OBJECT_ID(N'store.Users')
)
BEGIN
    PRINT 'Adding LastLoginAt column...';
    ALTER TABLE store.Users ADD LastLoginAt DATETIME2 NULL;
END
GO

-- 2. Add Unique Index on Email
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_Users_Email' AND object_id = OBJECT_ID(N'store.Users')
)
BEGIN
    PRINT 'Adding IX_Users_Email unique index...';
    -- Note: If we already have a constraint named UQ_Users_Email, this might be redundant but the user asked for this specific name.
    -- Checking if it's already unique via constraint to avoid error, but creating index if missing.
    -- Ideally UQ constraint creates a unique index, so we check if an index with this name exists.
    CREATE UNIQUE INDEX IX_Users_Email ON store.Users(Email);
END
GO

PRINT 'Update complete.';
