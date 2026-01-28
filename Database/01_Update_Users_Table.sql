USE UrbanStoreDB;
GO

PRINT 'Starting SAFE update for store.Users...';

--------------------------------------------------
-- 1. Rename columns safely (schema-qualified)
--------------------------------------------------

-- Name → FullName
IF EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE name = N'Name' AND object_id = OBJECT_ID(N'store.Users')
)
BEGIN
    PRINT 'Renaming Name to FullName...';
    EXEC sp_rename 'store.Users.Name', 'FullName', 'COLUMN';
END
GO

-- Password → PasswordHash
IF EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE name = N'Password' AND object_id = OBJECT_ID(N'store.Users')
)
BEGIN
    PRINT 'Renaming Password to PasswordHash...';
    EXEC sp_rename 'store.Users.Password', 'PasswordHash', 'COLUMN';
END
GO

--------------------------------------------------
-- 2. Ensure required columns exist
--------------------------------------------------

-- FullName (safe NOT NULL migration)
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE name = N'FullName' AND object_id = OBJECT_ID(N'store.Users')
)
BEGIN
    PRINT 'Adding FullName column...';
    ALTER TABLE store.Users ADD FullName NVARCHAR(200) NULL;
    UPDATE store.Users SET FullName = 'Unknown' WHERE FullName IS NULL;
    ALTER TABLE store.Users ALTER COLUMN FullName NVARCHAR(200) NOT NULL;
END
GO

-- Role
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE name = N'Role' AND object_id = OBJECT_ID(N'store.Users')
)
BEGIN
    PRINT 'Adding Role column...';
    ALTER TABLE store.Users ADD Role NVARCHAR(20) NOT NULL DEFAULT 'User';
END
GO

-- IsActive
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE name = N'IsActive' AND object_id = OBJECT_ID(N'store.Users')
)
BEGIN
    PRINT 'Adding IsActive column...';
    ALTER TABLE store.Users ADD IsActive BIT NOT NULL DEFAULT 1;
END
GO

-- CreatedAt
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE name = N'CreatedAt' AND object_id = OBJECT_ID(N'store.Users')
)
BEGIN
    PRINT 'Adding CreatedAt column...';
    ALTER TABLE store.Users ADD CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME();
END
GO

-- UpdatedAt
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE name = N'UpdatedAt' AND object_id = OBJECT_ID(N'store.Users')
)
BEGIN
    PRINT 'Adding UpdatedAt column...';
    ALTER TABLE store.Users ADD UpdatedAt DATETIME2 NULL;
END
GO

-- Phone
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE name = N'Phone' AND object_id = OBJECT_ID(N'store.Users')
)
BEGIN
    PRINT 'Adding Phone column...';
    ALTER TABLE store.Users ADD Phone NVARCHAR(20) NULL;
END
GO

-- PasswordHash
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE name = N'PasswordHash' AND object_id = OBJECT_ID(N'store.Users')
)
BEGIN
    PRINT 'Adding PasswordHash column...';
    ALTER TABLE store.Users ADD PasswordHash NVARCHAR(200) NULL;
END
GO

--------------------------------------------------
-- 3. Email column (safe + unique)
--------------------------------------------------

IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE name = N'Email' AND object_id = OBJECT_ID(N'store.Users')
)
BEGIN
    PRINT 'Adding Email column...';
    ALTER TABLE store.Users ADD Email NVARCHAR(255) NULL;
END
GO

-- Fill missing emails before NOT NULL
UPDATE store.Users
SET Email = 'user_' + CAST(NEWID() AS NVARCHAR(50)) + '@placeholder.com'
WHERE Email IS NULL;
GO

ALTER TABLE store.Users ALTER COLUMN Email NVARCHAR(255) NOT NULL;
GO

--------------------------------------------------
-- 4. Constraints
--------------------------------------------------

-- Unique Email
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = N'UQ_Users_Email' 
      AND object_id = OBJECT_ID(N'store.Users')
)
BEGIN
    PRINT 'Adding UNIQUE constraint on Email...';
    ALTER TABLE store.Users 
    ADD CONSTRAINT UQ_Users_Email UNIQUE (Email);
END
GO

-- Role CHECK
IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints 
    WHERE name = N'CK_Users_Role'
)
BEGIN
    PRINT 'Adding Role CHECK constraint...';
    ALTER TABLE store.Users 
    ADD CONSTRAINT CK_Users_Role CHECK (Role IN ('Admin','User'));
END
GO

--------------------------------------------------
-- 5. Verification
--------------------------------------------------

PRINT '=== USERS VERIFICATION ===';

SELECT name, max_length, is_nullable 
FROM sys.columns 
WHERE object_id = OBJECT_ID(N'store.Users');

SELECT Role, COUNT(*) AS UserCount FROM store.Users GROUP BY Role;
SELECT IsActive, COUNT(*) AS StatusCount FROM store.Users GROUP BY IsActive;
GO
