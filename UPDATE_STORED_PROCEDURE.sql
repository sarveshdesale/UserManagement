-- =====================================================
-- UPDATE STORED PROCEDURE - kn_User_Master_CRUD
-- This script will drop and recreate the stored procedure
-- with Department and Remark parameters
-- =====================================================

USE [SarveshTraning];
GO

-- Drop existing stored procedure
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[kn_User_Master_CRUD]') AND type in (N'P', N'PC'))
BEGIN
    DROP PROCEDURE [dbo].[kn_User_Master_CRUD];
    PRINT 'Existing stored procedure dropped.';
END
GO

-- Create updated stored procedure
CREATE PROCEDURE [dbo].[kn_User_Master_CRUD]
	@Action VARCHAR(50),
	@ECMUM_ID BIGINT = NULL,
	@ECMUM_UserName NVARCHAR(100) = NULL,
	@ECMUM_Email NVARCHAR(100) = NULL,
	@ECMUM_Password NVARCHAR(100) = NULL,
	@ECMUM_RoleID INT = NULL,
	@ECMUM_IsActive BIT = NULL,
	@ECMUM_CreatedBy BIGINT = NULL,
	@ECMUM_CreatedDate DATETIME = NULL,
	@ECMUM_UpdatedBy BIGINT = NULL,
	@ECMUM_UpdatedDate DATETIME = NULL,
	@ECMUM_Remark NVARCHAR(100) = NULL,
	@ECMUM_Department NVARCHAR(50) = NULL
AS
BEGIN
	SET NOCOUNT ON;

	IF @Action = 'SELECT_ALL'
	BEGIN
		SELECT * FROM EY_COM_MAS_User_Master
	END

	ELSE IF @Action = 'SELECT'
	BEGIN
		SELECT * FROM EY_COM_MAS_User_Master WHERE ECMUM_ID = @ECMUM_ID
	END

	ELSE IF @Action = 'INSERT'
	BEGIN
		INSERT INTO EY_COM_MAS_User_Master (
			ECMUM_UserName,
			ECMUM_Email,
			ECMUM_Password,
			ECMUM_RoleID,
			ECMUM_IsActive,
			ECMUM_CreatedBy,
			ECMUM_CreatedDate,
			ECMUM_UpdatedBy,
			ECMUM_UpdatedDate,
			ECMUM_Remark,
			ECMUM_Department
		) VALUES (
			@ECMUM_UserName,
			@ECMUM_Email,
			@ECMUM_Password,
			@ECMUM_RoleID,
			@ECMUM_IsActive,
			@ECMUM_CreatedBy,
			GETDATE(),
			@ECMUM_UpdatedBy,
			GETDATE(),
			@ECMUM_Remark,
			@ECMUM_Department
		)
	END

	ELSE IF @Action = 'UPDATE'
	BEGIN
		UPDATE EY_COM_MAS_User_Master
		SET
			ECMUM_UserName = @ECMUM_UserName,
			ECMUM_Email = @ECMUM_Email,
			ECMUM_Password = @ECMUM_Password,
			ECMUM_RoleID = @ECMUM_RoleID,
			ECMUM_IsActive = @ECMUM_IsActive,
			ECMUM_UpdatedBy = @ECMUM_UpdatedBy,
			ECMUM_UpdatedDate = GETDATE(),
			ECMUM_Remark = @ECMUM_Remark,
			ECMUM_Department = @ECMUM_Department
		WHERE ECMUM_ID = @ECMUM_ID
	END

	ELSE IF @Action = 'DELETE'
	BEGIN
		DELETE FROM EY_COM_MAS_User_Master WHERE ECMUM_ID = @ECMUM_ID
	END
END
GO

PRINT 'Stored procedure [kn_User_Master_CRUD] created successfully!';
GO

-- Test the stored procedure
PRINT 'Testing stored procedure...';
EXEC [dbo].[kn_User_Master_CRUD] @Action = 'SELECT_ALL';
GO
