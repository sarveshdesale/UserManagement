-- =====================================================
-- CREATE DEPARTMENT MASTER TABLE
-- =====================================================

USE [SarveshTraning];
GO

-- Create Department Master Table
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
    PRINT 'Department Master table created successfully!';
END
ELSE
BEGIN
    PRINT 'Department Master table already exists.';
END
GO

-- Insert sample department data
IF NOT EXISTS (SELECT * FROM [dbo].[EY_COM_MAS_Department_Master])
BEGIN
    INSERT INTO [dbo].[EY_COM_MAS_Department_Master] 
        ([ECMDM_DepartmentName], [ECMDM_IsActive], [ECMDM_CreatedDate])
    VALUES
        ('IT', 1, GETDATE()),
        ('PLC', 1, GETDATE()),
        ('Design', 1, GETDATE()),
        ('Accounts', 1, GETDATE());
    
    PRINT '4 departments inserted successfully!';
END
ELSE
BEGIN
    PRINT 'Department data already exists.';
END
GO

-- Update User Master table - change Department column to DepartmentID
IF EXISTS (
    SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'EY_COM_MAS_User_Master' 
    AND COLUMN_NAME = 'ECMUM_Department'
)
BEGIN
    -- First, drop the old column
    ALTER TABLE [dbo].[EY_COM_MAS_User_Master]
    DROP COLUMN [ECMUM_Department];
    PRINT 'Old ECMUM_Department column dropped.';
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
    PRINT 'ECMUM_DepartmentID column added.';
    
    -- Add foreign key constraint
    ALTER TABLE [dbo].[EY_COM_MAS_User_Master]
    ADD CONSTRAINT [FK_User_Department] 
    FOREIGN KEY ([ECMUM_DepartmentID]) 
    REFERENCES [dbo].[EY_COM_MAS_Department_Master]([ECMDM_ID]);
    PRINT 'Foreign key constraint added.';
END
ELSE
BEGIN
    PRINT 'ECMUM_DepartmentID column already exists.';
END
GO

-- Verify the setup
PRINT 'Verifying Department Master table...';
SELECT * FROM [dbo].[EY_COM_MAS_Department_Master];
GO

PRINT 'Department Master setup completed successfully!';
GO
