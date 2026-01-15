USE [SarveshTraning];
GO

-- Add Role Name column and drop Role ID column
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[EY_COM_MAS_User_Master]') AND name = 'ECMUM_RoleName')
BEGIN
    ALTER TABLE [dbo].[EY_COM_MAS_User_Master]
    ADD [ECMUM_RoleName] NVARCHAR(100) NULL;
    
    PRINT 'Added ECMUM_RoleName column.';
END
GO

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[EY_COM_MAS_User_Master]') AND name = 'ECMUM_RoleID')
BEGIN
    ALTER TABLE [dbo].[EY_COM_MAS_User_Master]
    DROP COLUMN [ECMUM_RoleID];
    
    PRINT 'Dropped ECMUM_RoleID column.';
END
GO
