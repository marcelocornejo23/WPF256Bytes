IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ServiceTypes' AND TABLE_SCHEMA = 'srv')
    DROP TABLE  [srv].[ServiceTypes]
GO
CREATE TABLE [srv].[ServiceTypes](
	[STypeID] [tinyint] NOT NULL Identity(1,1),
	[Name] [varchar](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_srv.ServiceTypes] PRIMARY KEY CLUSTERED 
([STypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
