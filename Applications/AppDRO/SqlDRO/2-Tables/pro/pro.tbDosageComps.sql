IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DosageCompForms' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[DosageCompForms]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DosageComps' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[DosageComps]
GO

CREATE TABLE [pro].[DosageComps](
	[DosageCompID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_pro.DosageComps] PRIMARY KEY CLUSTERED 
([DosageCompID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [pro].[DosageCompForms](
	[DosageCompID] [int] NOT NULL,
	[DosageID] [alf].[DosageID] NOT NULL,
 CONSTRAINT [PK_pro.DosageCompForms] PRIMARY KEY CLUSTERED 
( [DosageCompID] ASC, [DosageID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
