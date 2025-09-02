-- Create Users table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Users] (
        [UserId] INT IDENTITY(1,1) PRIMARY KEY,
        [Username] NVARCHAR(100) NOT NULL UNIQUE,
        [PasswordHash] NVARCHAR(200) NOT NULL,
        [Email] NVARCHAR(100) NOT NULL UNIQUE,
        [Role] NVARCHAR(20) NOT NULL DEFAULT 'User',
        [CreatedAt] DATETIME DEFAULT GETDATE(),
        [UpdatedAt] DATETIME DEFAULT GETDATE()
    )
END
GO

-- Create stored procedures
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spGetUserByUsername')
    DROP PROCEDURE spGetUserByUsername
GO

CREATE PROCEDURE spGetUserByUsername
    @Username NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT UserId, Username, PasswordHash, Email, Role
    FROM Users
    WHERE Username = @Username;
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spRegisterUser')
    DROP PROCEDURE spRegisterUser
GO

CREATE PROCEDURE spRegisterUser
    @Username NVARCHAR(100),
    @PasswordHash NVARCHAR(200),
    @Email NVARCHAR(100),
    @Role NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if username or email already exists
    IF EXISTS (SELECT 1 FROM Users WHERE Username = @Username)
        THROW 50000, 'Username already exists', 1;
        
    IF EXISTS (SELECT 1 FROM Users WHERE Email = @Email)
        THROW 50000, 'Email already exists', 1;
    
    INSERT INTO Users (Username, PasswordHash, Email, Role)
    VALUES (@Username, @PasswordHash, @Email, @Role);
    
    SELECT SCOPE_IDENTITY() AS UserId;
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spUpdateUserPassword')
    DROP PROCEDURE spUpdateUserPassword
GO

CREATE PROCEDURE spUpdateUserPassword
    @UserId INT,
    @PasswordHash NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Users
    SET PasswordHash = @PasswordHash,
        UpdatedAt = GETDATE()
    WHERE UserId = @UserId;
    
    SELECT @UserId AS UserId;
END
GO

-- Create an admin user if it doesn't exist
IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
BEGIN
    -- Password is 'admin123'
    INSERT INTO Users (Username, PasswordHash, Email, Role)
    VALUES ('admin', '$2a$11$kj6JyktHvn9D6kEY.YBGmeQVjZctXhsyt4AYgIJB0tFYpxFRoAjGa', 'admin@example.com', 'Admin')
END
GO
