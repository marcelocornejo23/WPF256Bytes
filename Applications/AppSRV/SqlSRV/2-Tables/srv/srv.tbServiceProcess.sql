IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ServiceProcess' AND TABLE_SCHEMA = 'srv')
    DROP TABLE  [srv].[ServiceProcess]
GO
CREATE TABLE [srv].[ServiceProcess](
	[ServiceID] [int] NOT NULL,
	[ItemID] [varchar] (200) NOT NULL,
	[IniDate] [datetime] NOT NULL,
	[EndDate] [datetime] NULL,
	[State] [char](1) NOT NULL DEFAULT('')
 CONSTRAINT [PK_srv.ServiceProcess] PRIMARY KEY CLUSTERED 
([ServiceID] ASC, [ItemID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_srv.ServiceProcess' 
    AND object_id = OBJECT_ID('[srv].[ServiceProcess]'))
	DROP INDEX [IN_srv.ServiceProcess] ON [srv].[ServiceProcess]
CREATE NONCLUSTERED INDEX [IN_srv.ServiceProcess]
	ON [srv].[ServiceProcess] ([ServiceID],[State])
GO