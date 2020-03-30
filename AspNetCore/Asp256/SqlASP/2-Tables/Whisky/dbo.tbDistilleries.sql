IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Distilleries' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Distilleries]
GO

CREATE TABLE [dbo].[Distilleries](
	[DistilleryID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](30) NOT NULL,
	[RegionID] [int] NOT NULL,
	[Founded] [int] NOT NULL,
	[MainImage] [varbynary](max) NULL,
	[ProcessImage] [varbynary](max) NULL,
 CONSTRAINT [PK_dbo_Distilleries] PRIMARY KEY CLUSTERED 
([TypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO