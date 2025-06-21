CREATE TABLE [dbo].[Jobs](
	[JobDate] [dbo].[CreDate],
	[JobName] [varchar](100) NOT NULL,
	[ErrorLogID] [int] not null default(0)
) ON [PRIMARY]
GO
