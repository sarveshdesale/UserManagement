-- =====================================================
-- USE EXISTING Departments TABLE
-- Simple SELECT SP for dropdown
-- =====================================================

USE [SarveshTraning];
GO

-- Add DepartmentID to User Master (if not exists)
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'EY_COM_MAS_User_Master' AND COLUMN_NAME = 'ECMUM_DepartmentID')
BEGIN
    ALTER TABLE [dbo].[EY_COM_MAS_User_Master] ADD [ECMUM_DepartmentID] [int] NULL;
    PRINT 'DepartmentID column added to User Master.';
END
GO

-- Drop old Department column if exists
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'EY_COM_MAS_User_Master' AND COLUMN_NAME = 'ECMUM_Department')
BEGIN
    ALTER TABLE [dbo].[EY_COM_MAS_User_Master] DROP COLUMN [ECMUM_Department];
END
GO

-- Add Remark column if missing
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'EY_COM_MAS_User_Master' AND COLUMN_NAME = 'ECMUM_Remark')
BEGIN
    ALTER TABLE [dbo].[EY_COM_MAS_User_Master] ADD [ECMUM_Remark] [nvarchar](100) NULL;
END
GO

-- =====================================================
-- STORED PROCEDURE FOR DEPARTMENT DROPDOWN
-- Uses existing Departments table
-- =====================================================

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_Get_Departments]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[sp_Get_Departments];
GO

CREATE PROCEDURE [dbo].[sp_Get_Departments]
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        id,
        name
    FROM Departments
    ORDER BY name;
END
GO

PRINT 'Department dropdown SP created using existing Departments table';
GO

-- =====================================================
-- UPDATE USER MASTER SP
-- =====================================================

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[kn_User_Master_CRUD]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[kn_User_Master_CRUD];
GO

CREATE PROCEDURE [dbo].[kn_User_Master_CRUD]
	@Action VARCHAR(50),
	@ECMUM_ID BIGINT = NULL,
	@ECMUM_UserName NVARCHAR(100) = NULL,
	@ECMUM_Email NVARCHAR(100) = NULL,
	@ECMUM_Password NVARCHAR(100) = NULL,
	@ECMUM_RoleID INT = NULL,
	@ECMUM_IsActive BIT = NULL,
	@ECMUM_CreatedBy BIGINT = NULL,
	@ECMUM_UpdatedBy BIGINT = NULL,
	@ECMUM_Remark NVARCHAR(100) = NULL,
	@ECMUM_DepartmentID INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	IF @Action = 'SELECT_ALL'
	BEGIN
		SELECT u.*, d.name as DepartmentName
		FROM EY_COM_MAS_User_Master u
		LEFT JOIN Departments d ON u.ECMUM_DepartmentID = d.id
	END

	ELSE IF @Action = 'SELECT'
	BEGIN
		SELECT u.*, d.name as DepartmentName
		FROM EY_COM_MAS_User_Master u
		LEFT JOIN Departments d ON u.ECMUM_DepartmentID = d.id
		WHERE u.ECMUM_ID = @ECMUM_ID
	END

	ELSE IF @Action = 'INSERT'
	BEGIN
		INSERT INTO EY_COM_MAS_User_Master (
			ECMUM_UserName, ECMUM_Email, ECMUM_Password, ECMUM_RoleID, ECMUM_IsActive,
			ECMUM_CreatedBy, ECMUM_CreatedDate, ECMUM_UpdatedBy, ECMUM_UpdatedDate,
			ECMUM_Remark, ECMUM_DepartmentID
		) VALUES (
			@ECMUM_UserName, @ECMUM_Email, @ECMUM_Password, @ECMUM_RoleID, @ECMUM_IsActive,
			@ECMUM_CreatedBy, GETDATE(), @ECMUM_UpdatedBy, GETDATE(),
			@ECMUM_Remark, @ECMUM_DepartmentID
		)
	END

	ELSE IF @Action = 'UPDATE'
	BEGIN
		UPDATE EY_COM_MAS_User_Master
		SET ECMUM_UserName = @ECMUM_UserName, ECMUM_Email = @ECMUM_Email,
			ECMUM_Password = @ECMUM_Password, ECMUM_RoleID = @ECMUM_RoleID,
			ECMUM_IsActive = @ECMUM_IsActive, ECMUM_UpdatedBy = @ECMUM_UpdatedBy,
			ECMUM_UpdatedDate = GETDATE(), ECMUM_Remark = @ECMUM_Remark,
			ECMUM_DepartmentID = @ECMUM_DepartmentID
		WHERE ECMUM_ID = @ECMUM_ID
	END

	ELSE IF @Action = 'DELETE'
	BEGIN
		DELETE FROM EY_COM_MAS_User_Master WHERE ECMUM_ID = @ECMUM_ID
	END
END
GO

PRINT 'User Master SP updated';
GO

-- Test
EXEC sp_Get_Departments;
GO

PRINT '✓ Setup complete using existing Departments table!';
GO
