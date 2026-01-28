USE UrbanStoreDB;
GO

CREATE OR ALTER PROCEDURE store.UpdateLastLogin
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE store.Users
    SET LastLoginAt = SYSDATETIME()
    WHERE UserId = @UserId
      AND IsActive = 1;
END;
GO
