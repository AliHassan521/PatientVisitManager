-- Create Patients table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Patients]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Patients] (
        [PatientId] INT IDENTITY(1,1) PRIMARY KEY,
        [FirstName] NVARCHAR(100) NOT NULL,
        [LastName] NVARCHAR(100) NOT NULL,
        [DateOfBirth] DATE NOT NULL,
        [Gender] NVARCHAR(10) NOT NULL,
        [Phone] NVARCHAR(20) NOT NULL,
        [Email] NVARCHAR(100) NOT NULL,
        [Address] NVARCHAR(500) NOT NULL,
        [CreatedAt] DATETIME DEFAULT GETDATE(),
        [UpdatedAt] DATETIME DEFAULT GETDATE()
    )
END
GO

-- Create or alter stored procedures
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spGetAllPatients')
    DROP PROCEDURE spGetAllPatients
GO

CREATE PROCEDURE spGetAllPatients
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        PatientId, FirstName, LastName, DateOfBirth, 
        Gender, Phone, Email, Address
    FROM Patients
    ORDER BY LastName, FirstName;
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spAddPatient')
    DROP PROCEDURE spAddPatient
GO

CREATE PROCEDURE spAddPatient
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @DateOfBirth DATE,
    @Gender NVARCHAR(10),
    @Phone NVARCHAR(20),
    @Email NVARCHAR(100),
    @Address NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO Patients (FirstName, LastName, DateOfBirth, Gender, Phone, Email, Address)
    VALUES (@FirstName, @LastName, @DateOfBirth, @Gender, @Phone, @Email, @Address);
    
    SELECT SCOPE_IDENTITY() AS PatientId;
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spUpdatePatient')
    DROP PROCEDURE spUpdatePatient
GO

CREATE PROCEDURE spUpdatePatient
    @PatientId INT,
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @DateOfBirth DATE,
    @Gender NVARCHAR(10),
    @Phone NVARCHAR(20),
    @Email NVARCHAR(100),
    @Address NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Patients
    SET FirstName = @FirstName,
        LastName = @LastName,
        DateOfBirth = @DateOfBirth,
        Gender = @Gender,
        Phone = @Phone,
        Email = @Email,
        Address = @Address,
        UpdatedAt = GETDATE()
    WHERE PatientId = @PatientId;
    
    SELECT @PatientId AS PatientId;
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spDeletePatient')
    DROP PROCEDURE spDeletePatient
GO

CREATE PROCEDURE spDeletePatient
    @PatientId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM Patients
    WHERE PatientId = @PatientId;
    
    SELECT @PatientId AS PatientId;
END
GO
