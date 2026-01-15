-- =====================================================
-- UPDATE USER MASTER STORED PROCEDURE
-- Change Department parameter to DepartmentID (INT)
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

-- Create updated stored procedure with DepartmentID as INT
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
	@ECMUM_DepartmentID INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	IF @Action = 'SELECT_ALL'
	BEGIN
		SELECT 
			u.*,
			d.ECMDM_DepartmentName as DepartmentName
		FROM EY_COM_MAS_User_Master u
		LEFT JOIN EY_COM_MAS_Department_Master d ON u.ECMUM_DepartmentID = d.ECMDM_ID
	END

	ELSE IF @Action = 'SELECT'
	BEGIN
		SELECT 
			u.*,
			d.ECMDM_DepartmentName as DepartmentName
		FROM EY_COM_MAS_User_Master u
		LEFT JOIN EY_COM_MAS_Department_Master d ON u.ECMUM_DepartmentID = d.ECMDM_ID
		WHERE u.ECMUM_ID = @ECMUM_ID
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
			ECMUM_DepartmentID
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
			@ECMUM_DepartmentID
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
			ECMUM_DepartmentID = @ECMUM_DepartmentID
		WHERE ECMUM_ID = @ECMUM_ID
	END

	ELSE IF @Action = 'DELETE'
	BEGIN
		DELETE FROM EY_COM_MAS_User_Master WHERE ECMUM_ID = @ECMUM_ID
	END
END
GO

PRINT 'Stored procedure [kn_User_Master_CRUD] updated successfully with DepartmentID!';
GO
