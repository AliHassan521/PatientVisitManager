-- Create Doctors table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Doctors]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Doctors] (
        [DoctorId] INT IDENTITY(1,1) PRIMARY KEY,
        [FirstName] NVARCHAR(100) NOT NULL,
        [LastName] NVARCHAR(100) NOT NULL,
        [Specialty] NVARCHAR(100) NOT NULL,
        [Phone] NVARCHAR(20) NOT NULL,
        [Email] NVARCHAR(100) NOT NULL,
        [CreatedAt] DATETIME DEFAULT GETDATE(),
        [UpdatedAt] DATETIME DEFAULT GETDATE()
    )
END
GO

-- Create or alter stored procedures
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spGetAllDoctors')
    DROP PROCEDURE spGetAllDoctors
GO

CREATE PROCEDURE spGetAllDoctors
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        DoctorId, FirstName, LastName, Specialty, 
        Phone, Email
    FROM Doctors
    ORDER BY LastName, FirstName;
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spAddDoctor')
    DROP PROCEDURE spAddDoctor
GO

CREATE PROCEDURE spAddDoctor
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @Specialty NVARCHAR(100),
    @Phone NVARCHAR(20),
    @Email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO Doctors (FirstName, LastName, Specialty, Phone, Email)
    VALUES (@FirstName, @LastName, @Specialty, @Phone, @Email);
    
    SELECT SCOPE_IDENTITY() AS DoctorId;
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spUpdateDoctor')
    DROP PROCEDURE spUpdateDoctor
GO

CREATE PROCEDURE spUpdateDoctor
    @DoctorId INT,
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @Specialty NVARCHAR(100),
    @Phone NVARCHAR(20),
    @Email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Doctors
    SET FirstName = @FirstName,
        LastName = @LastName,
        Specialty = @Specialty,
        Phone = @Phone,
        Email = @Email,
        UpdatedAt = GETDATE()
    WHERE DoctorId = @DoctorId;
    
    SELECT @DoctorId AS DoctorId;
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spDeleteDoctor')
    DROP PROCEDURE spDeleteDoctor
GO

CREATE PROCEDURE spDeleteDoctor
    @DoctorId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM Doctors
    WHERE DoctorId = @DoctorId;
    
    SELECT @DoctorId AS DoctorId;
END
GO
