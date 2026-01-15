-- =====================================================
-- COMPLETE DATABASE SETUP FOR DEPARTMENT FEATURE
-- Run this entire script to set up everything
-- =====================================================

USE [SarveshTraning];
GO

PRINT '========================================';
PRINT 'Starting Department Feature Setup...';
PRINT '========================================';
GO

-- =====================================================
-- STEP 1: CREATE DEPARTMENT MASTER TABLE
-- =====================================================

PRINT 'Step 1: Creating Department Master Table...';
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EY_COM_MAS_Department_Master]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[EY_COM_MAS_Department_Master](
        [ECMDM_ID] [int] IDENTITY(1,1) NOT NULL,
        [ECMDM_DepartmentName] [nvarchar](100) NOT NULL,
        [ECMDM_IsActive] [bit] NULL DEFAULT 1,
        [ECMDM_CreatedBy] [bigint] NULL,
        [ECMDM_CreatedDate] [datetime] NULL DEFAULT GETDATE(),
        [ECMDM_UpdatedBy] [bigint] NULL,
        [ECMDM_UpdatedDate] [datetime] NULL,
        CONSTRAINT [PK_EY_COM_MAS_Department_Master] PRIMARY KEY CLUSTERED 
        (
            [ECMDM_ID] ASC
        )
    );
    PRINT '✓ Department Master table created successfully!';
END
ELSE
BEGIN
    PRINT '✓ Department Master table already exists.';
END
GO

-- =====================================================
-- STEP 2: INSERT DEPARTMENT DATA
-- =====================================================

PRINT 'Step 2: Inserting Department Data...';
GO

IF NOT EXISTS (SELECT * FROM [dbo].[EY_COM_MAS_Department_Master])
BEGIN
    INSERT INTO [dbo].[EY_COM_MAS_Department_Master] 
        ([ECMDM_DepartmentName], [ECMDM_IsActive], [ECMDM_CreatedDate])
    VALUES
        ('IT', 1, GETDATE()),
        ('PLC', 1, GETDATE()),
        ('Design', 1, GETDATE()),
        ('Accounts', 1, GETDATE());
    
    PRINT '✓ 4 departments inserted successfully!';
END
ELSE
BEGIN
    PRINT '✓ Department data already exists.';
END
GO

-- =====================================================
-- STEP 3: UPDATE USER MASTER TABLE
-- =====================================================

PRINT 'Step 3: Updating User Master Table...';
GO

-- Drop old Department column if exists
IF EXISTS (
    SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'EY_COM_MAS_User_Master' 
    AND COLUMN_NAME = 'ECMUM_Department'
)
BEGIN
    ALTER TABLE [dbo].[EY_COM_MAS_User_Master]
    DROP COLUMN [ECMUM_Department];
    PRINT '✓ Old ECMUM_Department column dropped.';
END
GO

-- Add new DepartmentID column
IF NOT EXISTS (
    SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'EY_COM_MAS_User_Master' 
    AND COLUMN_NAME = 'ECMUM_DepartmentID'
)
BEGIN
    ALTER TABLE [dbo].[EY_COM_MAS_User_Master]
    ADD [ECMUM_DepartmentID] [int] NULL;
    PRINT '✓ ECMUM_DepartmentID column added.';
END
ELSE
BEGIN
    PRINT '✓ ECMUM_DepartmentID column already exists.';
END
GO

-- Add Remark column if missing
IF NOT EXISTS (
    SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'EY_COM_MAS_User_Master' 
    AND COLUMN_NAME = 'ECMUM_Remark'
)
BEGIN
    ALTER TABLE [dbo].[EY_COM_MAS_User_Master]
    ADD [ECMUM_Remark] [nvarchar](100) NULL;
    PRINT '✓ ECMUM_Remark column added.';
END
ELSE
BEGIN
    PRINT '✓ ECMUM_Remark column already exists.';
END
GO

-- Add foreign key constraint
IF NOT EXISTS (
    SELECT * FROM sys.foreign_keys 
    WHERE name = 'FK_User_Department'
)
BEGIN
    ALTER TABLE [dbo].[EY_COM_MAS_User_Master]
    ADD CONSTRAINT [FK_User_Department] 
    FOREIGN KEY ([ECMUM_DepartmentID]) 
    REFERENCES [dbo].[EY_COM_MAS_Department_Master]([ECMDM_ID]);
    PRINT '✓ Foreign key constraint added.';
END
ELSE
BEGIN
    PRINT '✓ Foreign key constraint already exists.';
END
GO

-- =====================================================
-- STEP 4: CREATE DEPARTMENT STORED PROCEDURE
-- =====================================================

PRINT 'Step 4: Creating Department Stored Procedure...';
GO

-- Drop existing stored procedure if exists
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[kn_Department_Master_CRUD]') AND type in (N'P', N'PC'))
BEGIN
    DROP PROCEDURE [dbo].[kn_Department_Master_CRUD];
    PRINT '✓ Existing Department SP dropped.';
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

PRINT '✓ Department Stored Procedure created successfully!';
GO

-- =====================================================
-- STEP 5: UPDATE USER MASTER STORED PROCEDURE
-- =====================================================

PRINT 'Step 5: Updating User Master Stored Procedure...';
GO

-- Drop existing stored procedure
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[kn_User_Master_CRUD]') AND type in (N'P', N'PC'))
BEGIN
    DROP PROCEDURE [dbo].[kn_User_Master_CRUD];
    PRINT '✓ Existing User Master SP dropped.';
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

PRINT '✓ User Master Stored Procedure updated successfully!';
GO

-- =====================================================
-- STEP 6: VERIFY SETUP
-- =====================================================

PRINT '========================================';
PRINT 'Verification:';
PRINT '========================================';
GO

-- Show departments
PRINT 'Departments in database:';
SELECT ECMDM_ID, ECMDM_DepartmentName, ECMDM_IsActive 
FROM EY_COM_MAS_Department_Master;
GO

-- Show User Master columns
PRINT 'User Master table columns:';
SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'EY_COM_MAS_User_Master'
AND COLUMN_NAME IN ('ECMUM_DepartmentID', 'ECMUM_Remark')
ORDER BY ORDINAL_POSITION;
GO

PRINT '========================================';
PRINT '✓✓✓ SETUP COMPLETED SUCCESSFULLY! ✓✓✓';
PRINT '========================================';
PRINT 'Next step: Restart your backend server';
GO
