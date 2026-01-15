-- =====================================================
-- Stored Procedure: kn_Department_Master_CRUD
-- Description: Handles CRUD operations for EY_COM_MAS_Department_Master
-- =====================================================

USE [SarveshTraning];
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[kn_Department_Master_CRUD]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[kn_Department_Master_CRUD];
GO

CREATE PROCEDURE [dbo].[kn_Department_Master_CRUD]
    @Action VARCHAR(50),
    @ECMDM_ID INT = NULL,
    @ECMDM_DepartmentName NVARCHAR(100) = NULL,
    @ECMDM_IsActive BIT = 1,
    @ECMDM_CreatedBy BIGINT = NULL,
    @ECMDM_UpdatedBy BIGINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- SELECT ALL
    IF @Action = 'SELECT_ALL'
    BEGIN
        SELECT 
            ECMDM_ID, 
            ECMDM_DepartmentName, 
            ECMDM_IsActive 
        FROM EY_COM_MAS_Department_Master
        ORDER BY ECMDM_DepartmentName;
    END

    -- SELECT SINGLE
    ELSE IF @Action = 'SELECT'
    BEGIN
        SELECT 
            ECMDM_ID, 
            ECMDM_DepartmentName, 
            ECMDM_IsActive
        FROM EY_COM_MAS_Department_Master
        WHERE ECMDM_ID = @ECMDM_ID;
    END

    -- INSERT
    ELSE IF @Action = 'INSERT'
    BEGIN
        INSERT INTO EY_COM_MAS_Department_Master (
            ECMDM_DepartmentName,
            ECMDM_IsActive
        ) VALUES (
            @ECMDM_DepartmentName,
            @ECMDM_IsActive
        );
        
        -- Return the ID of the new record
        SELECT SCOPE_IDENTITY() AS NewID;
    END

    -- UPDATE
    ELSE IF @Action = 'UPDATE'
    BEGIN
        UPDATE EY_COM_MAS_Department_Master
        SET 
            ECMDM_DepartmentName = @ECMDM_DepartmentName,
            ECMDM_IsActive = @ECMDM_IsActive
        WHERE ECMDM_ID = @ECMDM_ID;
    END

    -- DELETE
    ELSE IF @Action = 'DELETE'
    BEGIN
        DELETE FROM EY_COM_MAS_Department_Master
        WHERE ECMDM_ID = @ECMDM_ID;
    END
END
GO

PRINT 'Stored Procedure kn_Department_Master_CRUD created successfully.';
GO
