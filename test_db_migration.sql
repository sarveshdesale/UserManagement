-- =====================================================
-- Database Migration Script for Department Feature
-- Run this script to add the Department column
-- =====================================================

USE [SarveshTraning];
GO

-- Check if Department column exists
IF NOT EXISTS (
    SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'EY_COM_MAS_User_Master' 
    AND COLUMN_NAME = 'ECMUM_Department'
)
BEGIN
    PRINT 'Adding ECMUM_Department column...';
    ALTER TABLE [dbo].[EY_COM_MAS_User_Master]
    ADD [ECMUM_Department] [nvarchar](50) NULL;
    PRINT 'ECMUM_Department column added successfully!';
END
ELSE
BEGIN
    PRINT 'ECMUM_Department column already exists.';
END
GO

-- Check if Remark column exists
IF NOT EXISTS (
    SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'EY_COM_MAS_User_Master' 
    AND COLUMN_NAME = 'ECMUM_Remark'
)
BEGIN
    PRINT 'Adding ECMUM_Remark column...';
    ALTER TABLE [dbo].[EY_COM_MAS_User_Master]
    ADD [ECMUM_Remark] [nvarchar](100) NULL;
    PRINT 'ECMUM_Remark column added successfully!';
END
ELSE
BEGIN
    PRINT 'ECMUM_Remark column already exists.';
END
GO

-- Verify the columns were added
SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'EY_COM_MAS_User_Master'
ORDER BY ORDINAL_POSITION;
GO

PRINT 'Migration completed successfully!';
GO
