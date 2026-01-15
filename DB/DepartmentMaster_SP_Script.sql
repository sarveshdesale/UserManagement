-- =====================================================
-- STORED PROCEDURE FOR DEPARTMENT MASTER CRUD
-- =====================================================

USE [SarveshTraning];
GO

-- Drop existing stored procedure if exists
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[kn_Department_Master_CRUD]') AND type in (N'P', N'PC'))
BEGIN
    DROP PROCEDURE [dbo].[kn_Department_Master_CRUD];
END
GO

-- Create stored procedure
CREATE PROCEDURE [dbo].[kn_Department_Master_CRUD]
    @Action VARCHAR(50),
    @ECMDM_ID INT = NULL,
    @ECMDM_DepartmentName NVARCHAR(100) = NULL,
    @ECMDM_IsActive BIT = NULL,
    @ECMDM_CreatedBy BIGINT = NULL,
    @ECMDM_UpdatedBy BIGINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Action = 'SELECT_ALL'
    BEGIN
        SELECT * FROM EY_COM_MAS_Department_Master
        WHERE ECMDM_IsActive = 1
        ORDER BY ECMDM_DepartmentName
    END

    ELSE IF @Action = 'SELECT'
    BEGIN
        SELECT * FROM EY_COM_MAS_Department_Master 
        WHERE ECMDM_ID = @ECMDM_ID
    END

    ELSE IF @Action = 'INSERT'
    BEGIN
        INSERT INTO EY_COM_MAS_Department_Master (
            ECMDM_DepartmentName,
            ECMDM_IsActive,
            ECMDM_CreatedBy,
            ECMDM_CreatedDate,
            ECMDM_UpdatedBy,
            ECMDM_UpdatedDate
        ) VALUES (
            @ECMDM_DepartmentName,
            @ECMDM_IsActive,
            @ECMDM_CreatedBy,
            GETDATE(),
            @ECMDM_UpdatedBy,
            GETDATE()
        )
    END

    ELSE IF @Action = 'UPDATE'
    BEGIN
        UPDATE EY_COM_MAS_Department_Master
        SET
            ECMDM_DepartmentName = @ECMDM_DepartmentName,
            ECMDM_IsActive = @ECMDM_IsActive,
            ECMDM_UpdatedBy = @ECMDM_UpdatedBy,
            ECMDM_UpdatedDate = GETDATE()
        WHERE ECMDM_ID = @ECMDM_ID
    END

    ELSE IF @Action = 'DELETE'
    BEGIN
        DELETE FROM EY_COM_MAS_Department_Master 
        WHERE ECMDM_ID = @ECMDM_ID
    END
END
GO

PRINT 'Stored procedure [kn_Department_Master_CRUD] created successfully!';
GO

-- Test the stored procedure
PRINT 'Testing stored procedure...';
EXEC [dbo].[kn_Department_Master_CRUD] @Action = 'SELECT_ALL';
GO
