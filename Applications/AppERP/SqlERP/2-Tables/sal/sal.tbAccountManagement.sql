IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccountManagementDocs' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[AccountManagementDocs]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccountManagement' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[AccountManagement]
GO

CREATE TABLE [sal].[AccountManagement](
	[ManageID] [gen].[ManageID] IDENTITY(1,1) NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[State] [gen].[State],
	[Note] [gen].[Note] NOT NULL,
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_sal.AccountManagement] PRIMARY KEY CLUSTERED 
	([ManageID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [sal].[AccountManagementDocs](
	[ManageID] [gen].[ManageID] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
 CONSTRAINT [PK_sal.AccountManagementDocs] PRIMARY KEY CLUSTERED 
	([ManageID] ASC,[DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

