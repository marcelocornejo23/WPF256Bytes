IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Notifications' AND TABLE_SCHEMA = 'srv')
    DROP TABLE  [srv].[Notifications]
GO
CREATE TABLE [srv].[Notifications](
	[ServiceID] [int] NOT NULL,
	[EntityID] [int] NOT NULL DEFAULT(0),
	[Email] [varchar] (100) NOT NULL,
	[NotifyOK] [bit] NOT NULL,
	[NotifyErr] [bit] NOT NULL,
	[NofifyLog] [bit] NOT NULL,
 CONSTRAINT [PK_srv.Notifications] PRIMARY KEY CLUSTERED 
([ServiceID] ASC, [Email] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
