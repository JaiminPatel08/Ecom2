IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users' AND schema_id = SCHEMA_ID('store'))
BEGIN
    CREATE TABLE [store].[Users] (
        [UserId] INT IDENTITY(1,1) PRIMARY KEY,
        [Name] NVARCHAR(100) NOT NULL,
        [Email] NVARCHAR(100) NOT NULL,
        [Password] NVARCHAR(100) NOT NULL,
        [Role] NVARCHAR(20) NOT NULL DEFAULT 'User',
        [IsActive] BIT NOT NULL DEFAULT 1,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );

    -- Seed Admin
    INSERT INTO [store].[Users] (Name, Email, Password, Role)
    VALUES ('Super Admin', 'admin@ecom.com', 'admin123', 'Admin');

    -- Seed User
    INSERT INTO [store].[Users] (Name, Email, Password, Role)
    VALUES ('John Doe', 'user@ecom.com', 'user123', 'User');
END
