IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Services' AND TABLE_SCHEMA = 'srv')
    DROP TABLE  [srv].[Services]
GO
CREATE TABLE [srv].[Services](
	[ServiceID] [int] NOT NULL Identity(1,1),
	[Name] [varchar](50) NOT NULL,
	[ServerName] [varchar](50) NOT NULL,
	[STypeID] [tinyint] NOT NULL,
	[Prioridad] [tinyint] NOT NULL Default(2),
	[Note] [varchar](250) NOT NULL,
	[LogDate] [datetime] NULL,
	[LogParams] [varchar] (500) NULL,
	[LogResponse] [varchar](500) NULL,
	[LogProcOK] [bit] NULL,
	[Active] [bit] NOT NULL Default (1),
	[Installed] [bit] NOT NULL Default (0),
	[Testing] [bit] NOT NULL Default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_srv.Services] PRIMARY KEY CLUSTERED 
([ServiceID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
