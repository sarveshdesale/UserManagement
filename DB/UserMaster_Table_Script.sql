CREATE TABLE [dbo].[EY_COM_MAS_User_Master](
	[ECMUM_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[ECMUM_UserName] [nvarchar](100) NULL,
	[ECMUM_Email] [nvarchar](100) NULL,
	[ECMUM_Password] [nvarchar](100) NULL,
	[ECMUM_RoleID] [int] NULL,
	[ECMUM_IsActive] [bit] NULL,
	[ECMUM_CreatedBy] [bigint] NULL,
	[ECMUM_CreatedDate] [datetime] NULL,
	[ECMUM_UpdatedBy] [bigint] NULL,
	[ECMUM_UpdatedDate] [datetime] NULL,
	[ECMUM_Remark] [nvarchar](100) NULL,
	[ECMUM_Department] [nvarchar](50) NULL,
 CONSTRAINT [PK_EY_COM_MAS_User_Master] PRIMARY KEY CLUSTERED 
(
	[ECMUM_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

-- Add Department column to existing table (run this if table already exists)
-- ALTER TABLE [dbo].[EY_COM_MAS_User_Master]
-- ADD [ECMUM_Department] [nvarchar](50) NULL;
-- GO
