IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupsTypes' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupsTypes]
GO
CREATE TABLE [sal].[CustomerGroupsTypes](
	[GroupTypeID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupsTypes] PRIMARY KEY CLUSTERED 
([GroupTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupsTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupsTypes] ADD CONSTRAINT [DF_CustomerGroupsTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroups' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroups]
GO
CREATE TABLE [sal].[CustomerGroups](
	[GroupID] [int] IDENTITY(1,1) NOT NULL,
	[GroupTypeID] [int] NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroups] PRIMARY KEY CLUSTERED 
([GroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroups] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroups] ADD CONSTRAINT [DF_CustomerGroups_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupsDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupsDetail]
GO

CREATE TABLE [sal].[CustomerGroupsDetail](
	[GroupID] [int] NOT NULL,
	[GroupName] [varchar](30) NOT NULL,
	[EntityID] [int] NOT NULL,
	[Include] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupsDetail] PRIMARY KEY CLUSTERED 
([GroupID] ASC, [GroupName] ASC, [EntityID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupsDetail] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupsDetail] ADD CONSTRAINT [DF_CustomerGroupsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupsUserAccess' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupsUserAccess]
GO

CREATE TABLE [sal].[CustomerGroupsUserAccess](
	[UserName] [varchar](20) NOT NULL,
	[GroupID] [int] NOT NULL,
	[UnLocked] [dbo].[Active],
	[IsCustom] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupsUserAccess] PRIMARY KEY CLUSTERED 
([UserName] ASC, [GroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupsUserAccess] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[CustomerGroupsUserAccess] ADD CONSTRAINT [DF_CustomerGroupsUserAccess_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupsProfAccess' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupsProfAccess]
GO

CREATE TABLE [sal].[CustomerGroupsProfAccess](
	[UserGroupID] [tinyint] NOT NULL,
	[UserProfileID] [tinyint] NOT NULL,
	[GroupID] [int] NOT NULL,
	[UnLocked] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupsProfAccess] PRIMARY KEY CLUSTERED 
([UserGroupID] ASC, [UserProfileID] ASC, [GroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupsProfAccess] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[CustomerGroupsProfAccess] ADD CONSTRAINT [DF_CustomerGroupsProfAccess_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdCustomerGroups]'))
	Drop Trigger [sal].[fdCustomerGroups]
GO

Create Trigger [sal].[fdCustomerGroups] On [sal].[CustomerGroups] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[CustomerGroupsDetail] Where GroupID In 
			(Select GroupID From Deleted)
		Delete From [sal].[CustomerGroupsUserAccess] Where GroupID In 
			(Select GroupID From Deleted)
		Delete From [sal].[CustomerGroupsProfAccess] Where GroupID In 
			(Select GroupID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO