IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Services' AND TABLE_SCHEMA = 'srv')
    DROP TABLE  [srv].[Services]
GO
CREATE TABLE [srv].[Services](
	[ServiceID] [int] NOT NULL Identity(1,1),
	[Name] [varchar](50) NOT NULL,
	[Prioridad] [tinyint] NOT NULL Default(2),
	[Note] [varchar](250) NOT NULL,
	[LogDate] [datetime] NULL,
	[LogParams] [varchar] (500) NULL,
	[LogResponse] [varchar](500) NULL,
	[LogProcOK] [bit] NULL,
	[Testing] [bit] NOT NULL Default (1),
	[CreUser] [varchar](20) NOT NULL,
	[CreDate] [datetime] NOT NULL Default getdate(),
 CONSTRAINT [PK_srv.Services] PRIMARY KEY CLUSTERED 
([ServiceID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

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

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Notifications' AND TABLE_SCHEMA = 'srv')
    DROP TABLE  [srv].[Notifications]
GO
CREATE TABLE [srv].[Notifications](
	[ServiceID] [int] NOT NULL,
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

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[srv].[dServices]'))
	Drop Trigger [srv].[dServices]
GO

Create Trigger [srv].[dServices] On [srv].[Services] For Delete
As
Begin
	Set NoCount On
	Begin Try
		Delete From [srv].[ServiceParams] Where ServiceID In
			(Select ServiceID From Deleted)
		Delete From [srv].[Notifications] Where ServiceID In
			(Select ServiceID From Deleted)
		Delete From [srv].[ServiceLogs] Where ServiceID In
			(Select ServiceID From Deleted)
	End Try
	Begin Catch
		Execute [dbo].[uspErrorPrint]
		If @@Trancount>0 Rollback Transaction
		Execute [dbo].[uspErrorLog]
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[srv].[iServiceLogs]'))
	Drop Trigger [srv].[iServiceLogs]
GO

Create Trigger [srv].[iServiceLogs] On [srv].[ServiceLogs] For Insert
As
Begin
	Set NoCount On
	Begin Try
		Update [srv].[Services]
			Set LogDate=b.LogDate,LogParams=b.Params,
				LogResponse=b.Response,LogProcOk=ProcOk
			From [srv].[Services] a,
			(Select ServiceID,Params,Response,ProcOK,LogDate
				From inserted) b 
			Where a.ServiceID=b.ServiceID
	End Try
	Begin Catch
		Execute [dbo].[uspErrorPrint]
		If @@Trancount>0 Rollback Transaction
		Execute [dbo].[uspErrorLog]
	End Catch
End
GO
