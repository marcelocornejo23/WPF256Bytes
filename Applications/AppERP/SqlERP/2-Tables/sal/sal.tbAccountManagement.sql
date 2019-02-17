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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.AccountManagement] PRIMARY KEY CLUSTERED 
	([ManageID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AccountManagement] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[AccountManagement] ADD CONSTRAINT [DF_sAccountManagement_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [sal].[AccountManagementDocs](
	[ManageID] [gen].[ManageID] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.AccountManagementDocs] PRIMARY KEY CLUSTERED 
	([ManageID] ASC,[DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AccountManagementDocs] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[AccountManagementDocs] ADD CONSTRAINT [DF_sAccountManagementDocs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO