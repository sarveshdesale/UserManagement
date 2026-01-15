USE [SarveshTraning];
GO

-- 2. Update kn_User_Master_CRUD to join with Departments table
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[kn_User_Master_CRUD]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[kn_User_Master_CRUD];
GO

CREATE PROCEDURE [dbo].[kn_User_Master_CRUD]
	@Action VARCHAR(50),
	@ECMUM_ID BIGINT = NULL,
	@ECMUM_UserName NVARCHAR(100) = NULL,
	@ECMUM_Email NVARCHAR(100) = NULL,
	@ECMUM_Password NVARCHAR(100) = NULL,
	@ECMUM_RoleName NVARCHAR(100) = NULL,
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
		SELECT u.*, d.DepartmentName
		FROM EY_COM_MAS_User_Master u
		LEFT JOIN Departments d ON u.ECMUM_DepartmentID = d.DepartmentId
	END

	ELSE IF @Action = 'SELECT'
	BEGIN
		SELECT u.*, d.DepartmentName
		FROM EY_COM_MAS_User_Master u
		LEFT JOIN Departments d ON u.ECMUM_DepartmentID = d.DepartmentId
		WHERE u.ECMUM_ID = @ECMUM_ID
	END

	ELSE IF @Action = 'INSERT'
	BEGIN
		INSERT INTO EY_COM_MAS_User_Master (
			ECMUM_UserName, ECMUM_Email, ECMUM_Password, ECMUM_RoleName, ECMUM_IsActive,
			ECMUM_CreatedBy, ECMUM_CreatedDate, ECMUM_UpdatedBy, ECMUM_UpdatedDate,
			ECMUM_Remark, ECMUM_DepartmentID
		) VALUES (
			@ECMUM_UserName, @ECMUM_Email, @ECMUM_Password, @ECMUM_RoleName, @ECMUM_IsActive,
			@ECMUM_CreatedBy, GETDATE(), @ECMUM_UpdatedBy, GETDATE(),
			@ECMUM_Remark, @ECMUM_DepartmentID
		)
	END

	ELSE IF @Action = 'UPDATE'
	BEGIN
		UPDATE EY_COM_MAS_User_Master
		SET ECMUM_UserName = @ECMUM_UserName, ECMUM_Email = @ECMUM_Email,
			ECMUM_Password = @ECMUM_Password, ECMUM_RoleName = @ECMUM_RoleName,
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

PRINT 'Refactored kn_User_Master_CRUD updated to join with Departments table.';
GO
