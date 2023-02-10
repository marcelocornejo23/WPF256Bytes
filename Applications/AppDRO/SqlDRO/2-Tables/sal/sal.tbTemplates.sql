IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Templates' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Templates]
GO

CREATE TABLE [sal].[Templates](
	[TemplateID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[BarTitle] [varchar](50) NOT NULL default(''),
	[CntMain] [varchar](50) NOT NULL default(''),
	[CntChild] [varchar](50) NOT NULL default(''),
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_sal.Templates] PRIMARY KEY CLUSTERED 
([TemplateID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

