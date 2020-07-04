IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Barrels' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Barrels]
GO

CREATE TABLE [dbo].[Barrels](
	[BarrelID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[CharLevel] [varchar](50) NOT NULL,
	[Capacity] [varchar](20) NOT NULL,
	[ABV] [varchar](10) NOT NULL,
	[Image] [varbynary](max) NULL,
 CONSTRAINT [PK_dbo_Barrels] PRIMARY KEY CLUSTERED 
([BarrelID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO