IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ServiceLogs' AND TABLE_SCHEMA = 'srv')
    DROP TABLE  [srv].[ServiceLogs]
GO
CREATE TABLE [srv].[ServiceLogs](
	[ServiceID] [int] NOT NULL,
	[LogDate] [datetime] NOT NULL Default getdate(),
	[Params] [varchar] (500) NOT NULL,
	[Response] [varchar](500) NOT NULL,
	[ProcOK] [bit] NOT NULL,
	[Msg] [nvarchar](800) NOT NULL,
 CONSTRAINT [PK_srv.ServiceLogs] PRIMARY KEY CLUSTERED 
([ServiceID] ASC, [LogDate] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
