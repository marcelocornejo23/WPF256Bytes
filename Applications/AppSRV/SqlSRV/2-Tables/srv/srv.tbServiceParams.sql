IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ServiceParams' AND TABLE_SCHEMA = 'srv')
    DROP TABLE  [srv].[ServiceParams]
GO
CREATE TABLE [srv].[ServiceParams](
	[ServiceID] [int] NOT NULL,
	[ParamName] [varchar] (50) NOT NULL,
	[ParamValue] VarBinary(500) Null,
 CONSTRAINT [PK_srv.ServiceParams] PRIMARY KEY CLUSTERED 
([ServiceID] ASC, [ParamName] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
