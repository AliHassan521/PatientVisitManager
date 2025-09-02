-- Create Visits table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Visits]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Visits] (
        [VisitId] INT IDENTITY(1,1) PRIMARY KEY,
        [PatientId] INT NOT NULL,
        [DoctorId] INT NOT NULL,
        [VisitDate] DATETIME NOT NULL,
        [Reason] NVARCHAR(500) NOT NULL,
        [Diagnosis] NVARCHAR(500),
        [Prescription] NVARCHAR(1000),
        [Notes] NVARCHAR(1000),
        [Status] NVARCHAR(20) NOT NULL DEFAULT 'Scheduled',
        [CreatedAt] DATETIME DEFAULT GETDATE(),
        [UpdatedAt] DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (PatientId) REFERENCES Patients(PatientId),
        FOREIGN KEY (DoctorId) REFERENCES Doctors(DoctorId)
    )
END
GO

-- Create Fees table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Fees]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Fees] (
        [FeeId] INT IDENTITY(1,1) PRIMARY KEY,
        [VisitId] INT NOT NULL,
        [Amount] DECIMAL(10, 2) NOT NULL,
        [PaymentStatus] NVARCHAR(20) NOT NULL DEFAULT 'Pending',
        [PaymentDate] DATETIME,
        [PaymentMethod] NVARCHAR(50),
        [CreatedAt] DATETIME DEFAULT GETDATE(),
        [UpdatedAt] DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (VisitId) REFERENCES Visits(VisitId)
    )
END
GO

-- Create Visit stored procedures
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spGetAllVisits')
    DROP PROCEDURE spGetAllVisits
GO

CREATE PROCEDURE spGetAllVisits
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        v.VisitId,
        v.VisitDate,
        v.Reason,
        v.Diagnosis,
        v.Prescription,
        v.Notes,
        v.Status,
        p.PatientId,
        p.FirstName AS PatientFirstName,
        p.LastName AS PatientLastName,
        d.DoctorId,
        d.FirstName AS DoctorFirstName,
        d.LastName AS DoctorLastName,
        d.Specialty
    FROM Visits v
    INNER JOIN Patients p ON v.PatientId = p.PatientId
    INNER JOIN Doctors d ON v.DoctorId = d.DoctorId
    ORDER BY v.VisitDate DESC;
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spAddVisit')
    DROP PROCEDURE spAddVisit
GO

CREATE PROCEDURE spAddVisit
    @PatientId INT,
    @DoctorId INT,
    @VisitDate DATETIME,
    @Reason NVARCHAR(500),
    @Diagnosis NVARCHAR(500) = NULL,
    @Prescription NVARCHAR(1000) = NULL,
    @Notes NVARCHAR(1000) = NULL,
    @Status NVARCHAR(20) = 'Scheduled'
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO Visits (
        PatientId, DoctorId, VisitDate, Reason, 
        Diagnosis, Prescription, Notes, Status
    )
    VALUES (
        @PatientId, @DoctorId, @VisitDate, @Reason,
        @Diagnosis, @Prescription, @Notes, @Status
    );
    
    DECLARE @VisitId INT = SCOPE_IDENTITY();
    
    -- Create a pending fee record
    INSERT INTO Fees (VisitId, Amount, PaymentStatus)
    VALUES (@VisitId, 0.00, 'Pending');
    
    SELECT @VisitId AS VisitId;
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spUpdateVisit')
    DROP PROCEDURE spUpdateVisit
GO

CREATE PROCEDURE spUpdateVisit
    @VisitId INT,
    @PatientId INT,
    @DoctorId INT,
    @VisitDate DATETIME,
    @Reason NVARCHAR(500),
    @Diagnosis NVARCHAR(500) = NULL,
    @Prescription NVARCHAR(1000) = NULL,
    @Notes NVARCHAR(1000) = NULL,
    @Status NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Visits
    SET PatientId = @PatientId,
        DoctorId = @DoctorId,
        VisitDate = @VisitDate,
        Reason = @Reason,
        Diagnosis = @Diagnosis,
        Prescription = @Prescription,
        Notes = @Notes,
        Status = @Status,
        UpdatedAt = GETDATE()
    WHERE VisitId = @VisitId;
    
    SELECT @VisitId AS VisitId;
END
GO

-- Create Fee stored procedures
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spGetAllFees')
    DROP PROCEDURE spGetAllFees
GO

CREATE PROCEDURE spGetAllFees
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        f.FeeId,
        f.VisitId,
        f.Amount,
        f.PaymentStatus,
        f.PaymentDate,
        f.PaymentMethod,
        v.VisitDate,
        p.PatientId,
        p.FirstName AS PatientFirstName,
        p.LastName AS PatientLastName,
        d.DoctorId,
        d.FirstName AS DoctorFirstName,
        d.LastName AS DoctorLastName
    FROM Fees f
    INNER JOIN Visits v ON f.VisitId = v.VisitId
    INNER JOIN Patients p ON v.PatientId = p.PatientId
    INNER JOIN Doctors d ON v.DoctorId = d.DoctorId
    ORDER BY v.VisitDate DESC;
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'spUpdateFee')
    DROP PROCEDURE spUpdateFee
GO

CREATE PROCEDURE spUpdateFee
    @FeeId INT,
    @Amount DECIMAL(10, 2),
    @PaymentStatus NVARCHAR(20),
    @PaymentMethod NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Fees
    SET Amount = @Amount,
        PaymentStatus = @PaymentStatus,
        PaymentMethod = @PaymentMethod,
        PaymentDate = CASE 
            WHEN @PaymentStatus = 'Paid' AND PaymentDate IS NULL THEN GETDATE()
            ELSE PaymentDate
        END,
        UpdatedAt = GETDATE()
    WHERE FeeId = @FeeId;
    
    SELECT @FeeId AS FeeId;
END
GO
