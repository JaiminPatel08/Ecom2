USE UrbanStoreDB;
GO

PRINT 'Starting setup for store.UserAddresses...';

--------------------------------------------------
-- 1. Create table if not exists
--------------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.tables 
    WHERE name = N'UserAddresses' 
      AND schema_id = SCHEMA_ID(N'store')
)
BEGIN
    PRINT 'Creating table store.UserAddresses...';

    CREATE TABLE store.UserAddresses (
        AddressId INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        AddressLine NVARCHAR(255) NOT NULL,
        City NVARCHAR(100) NOT NULL,
        Pincode NVARCHAR(10) NOT NULL,
        IsDefault BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        UpdatedAt DATETIME2 NULL
    );
END
ELSE
BEGIN
    PRINT 'Table store.UserAddresses already exists.';
END
GO

--------------------------------------------------
-- 2. Foreign Key
--------------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys 
    WHERE name = N'FK_UserAddresses_Users'
      AND parent_object_id = OBJECT_ID(N'store.UserAddresses')
)
BEGIN
    PRINT 'Adding FK_UserAddresses_Users...';

    ALTER TABLE store.UserAddresses
    ADD CONSTRAINT FK_UserAddresses_Users
    FOREIGN KEY (UserId)
    REFERENCES store.Users(UserId)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION;
END
ELSE
BEGIN
    PRINT 'Foreign key FK_UserAddresses_Users already exists.';
END
GO

--------------------------------------------------
-- 3. Indexes
--------------------------------------------------

-- Index on UserId
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'IX_UserAddresses_UserId'
      AND object_id = OBJECT_ID(N'store.UserAddresses')
)
BEGIN
    PRINT 'Creating index IX_UserAddresses_UserId...';

    CREATE NONCLUSTERED INDEX IX_UserAddresses_UserId
    ON store.UserAddresses(UserId);
END
ELSE
BEGIN
    PRINT 'Index IX_UserAddresses_UserId already exists.';
END
GO

-- One default address per user (filtered unique index)
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'UX_UserAddresses_Default'
      AND object_id = OBJECT_ID(N'store.UserAddresses')
)
BEGIN
    PRINT 'Creating filtered unique index UX_UserAddresses_Default...';

    CREATE UNIQUE NONCLUSTERED INDEX UX_UserAddresses_Default
    ON store.UserAddresses(UserId)
    WHERE IsDefault = 1;
END
ELSE
BEGIN
    PRINT 'Filtered index UX_UserAddresses_Default already exists.';
END
GO

--------------------------------------------------
-- 4. Verification
--------------------------------------------------
PRINT '=== VERIFICATION: UserAddresses ===';

SELECT AddressId, UserId, AddressLine, City, IsDefault
FROM store.UserAddresses;

SELECT UserId, COUNT(*) AS AddressCount
FROM store.UserAddresses
GROUP BY UserId;

SELECT UserId, AddressId, AddressLine
FROM store.UserAddresses
WHERE IsDefault = 1;
GO

PRINT 'store.UserAddresses setup completed successfully.';
GO
