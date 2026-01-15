USE [SarveshTraning];
GO

-- 1. Create/Replace kn_Department_Master_CRUD for the new table
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[kn_Department_Master_CRUD]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[kn_Department_Master_CRUD];
GO

CREATE PROCEDURE [dbo].[kn_Department_Master_CRUD]
    @Action VARCHAR(50),
    @DepartmentId INT = NULL,
    @DepartmentName NVARCHAR(100) = NULL
    -- Removed unused/old params like IsActive if not in new table, or keep optional
AS
BEGIN
    SET NOCOUNT ON;

    -- SELECT ALL
    IF @Action = 'SELECT_ALL'
    BEGIN
        SELECT 
            DepartmentId, 
            DepartmentName
        FROM Departments
        ORDER BY DepartmentName;
    END

    -- SELECT SINGLE
    ELSE IF @Action = 'SELECT'
    BEGIN
        SELECT 
            DepartmentId, 
            DepartmentName
        FROM Departments
        WHERE DepartmentId = @DepartmentId;
    END

    -- INSERT
    ELSE IF @Action = 'INSERT'
    BEGIN
        INSERT INTO Departments (
            DepartmentName
        ) VALUES (
            @DepartmentName
        );
        
        SELECT SCOPE_IDENTITY() AS NewID;
    END

    -- UPDATE
    ELSE IF @Action = 'UPDATE'
    BEGIN
        UPDATE Departments
        SET 
            DepartmentName = @DepartmentName
        WHERE DepartmentId = @DepartmentId;
    END

    -- DELETE
    ELSE IF @Action = 'DELETE'
    BEGIN
        DELETE FROM Departments
        WHERE DepartmentId = @DepartmentId;
    END
END
GO

PRINT 'Refactored kn_Department_Master_CRUD created for table Departments.';
GO
