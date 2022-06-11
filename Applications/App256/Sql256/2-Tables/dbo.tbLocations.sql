IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Locations' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Locations]
GO

CREATE TABLE [dbo].[Locations](
	[LocationID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[PrintServerID] [tinyint] NOT NULL default(1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.Locations] PRIMARY KEY CLUSTERED 
(	[LocationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.Locations] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[LocationForms](
	[LocationID] [tinyint] NOT NULL,
	[PrintFormID] [tinyint] NOT NULL,
	[PrintTrayID] [int] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.LocationForms] PRIMARY KEY CLUSTERED 
([LocationID] ASC, [PrintFormID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
