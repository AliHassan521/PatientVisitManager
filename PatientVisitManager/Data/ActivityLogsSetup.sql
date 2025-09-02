-- Create ActivityLogs table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ActivityLogs]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[ActivityLogs] (
        [LogId] INT IDENTITY(1,1) PRIMARY KEY,
        [UserId] INT NOT NULL,
        [Action] NVARCHAR(50) NOT NULL,
        [EntityType] NVARCHAR(50) NOT NULL,
        [EntityId] INT,
        [Description] NVARCHAR(500) NOT NULL,
        [CreatedAt] DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (UserId) REFERENCES Users(UserId)
    )
END
GO

-- Create stored procedures
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spGetAllActivityLogs')
    DROP PROCEDURE spGetAllActivityLogs
GO

CREATE PROCEDURE spGetAllActivityLogs
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        l.LogId,
        l.Action,
        l.EntityType,
        l.EntityId,
        l.Description,
        l.CreatedAt,
        u.UserId,
        u.Username,
        u.Role
    FROM ActivityLogs l
    INNER JOIN Users u ON l.UserId = u.UserId
    ORDER BY l.CreatedAt DESC;
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spAddActivityLog')
    DROP PROCEDURE spAddActivityLog
GO

CREATE PROCEDURE spAddActivityLog
    @UserId INT,
    @Action NVARCHAR(50),
    @EntityType NVARCHAR(50),
    @EntityId INT = NULL,
    @Description NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO ActivityLogs (
        UserId, Action, EntityType, EntityId, Description
    )
    VALUES (
        @UserId, @Action, @EntityType, @EntityId, @Description
    );
    
    SELECT SCOPE_IDENTITY() AS LogId;
END
GO
