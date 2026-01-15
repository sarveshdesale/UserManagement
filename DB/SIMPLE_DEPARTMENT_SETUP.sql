-- =====================================================
-- SIMPLE DEPARTMENT DROPDOWN SETUP
-- Only SELECT stored procedure for dropdown
-- =====================================================

USE [SarveshTraning];
GO

-- Create Department Master Table (if not exists)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EY_COM_MAS_Department_Master]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[EY_COM_MAS_Department_Master](
        [ECMDM_ID] [int] IDENTITY(1,1) NOT NULL,
        [ECMDM_DepartmentName] [nvarchar](100) NOT NULL,
        [ECMDM_IsActive] [bit] NULL DEFAULT 1,
        CONSTRAINT [PK_EY_COM_MAS_Department_Master] PRIMARY KEY CLUSTERED ([ECMDM_ID] ASC)
    );
    
    -- Insert 4 departments
    INSERT INTO [dbo].[EY_COM_MAS_Department_Master] ([ECMDM_DepartmentName], [ECMDM_IsActive])
    VALUES ('IT', 1), ('PLC', 1), ('Design', 1), ('Accounts', 1);
    
    PRINT 'Department table created and data inserted.';
END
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
-- SIMPLE SELECT-ONLY STORED PROCEDURE FOR DROPDOWN
-- =====================================================

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_Get_Departments]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[sp_Get_Departments];
GO

CREATE PROCEDURE [dbo].[sp_Get_Departments]
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        ECMDM_ID,
        ECMDM_DepartmentName
    FROM EY_COM_MAS_Department_Master
    WHERE ECMDM_IsActive = 1
    ORDER BY ECMDM_DepartmentName;
END
GO

PRINT 'Simple department dropdown SP created: sp_Get_Departments';
GO

-- Update User Master SP to use DepartmentID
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
		SELECT u.*, d.ECMDM_DepartmentName as DepartmentName
		FROM EY_COM_MAS_User_Master u
		LEFT JOIN EY_COM_MAS_Department_Master d ON u.ECMUM_DepartmentID = d.ECMDM_ID
	END

	ELSE IF @Action = 'SELECT'
	BEGIN
		SELECT u.*, d.ECMDM_DepartmentName as DepartmentName
		FROM EY_COM_MAS_User_Master u
		LEFT JOIN EY_COM_MAS_Department_Master d ON u.ECMUM_DepartmentID = d.ECMDM_ID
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

PRINT 'User Master SP updated with DepartmentID';
GO

-- Test the department SP
EXEC sp_Get_Departments;
GO

PRINT '✓ Setup complete! Use sp_Get_Departments for dropdown.';
GO
