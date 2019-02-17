IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroups' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroups]
GO
CREATE TABLE [sal].[CustomerGroups](
	[CustGroupID] [sal].[CustGroupID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroups] PRIMARY KEY CLUSTERED 
([CustGroupID] ASC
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
	WHERE TABLE_NAME = 'CustomerGroupUser' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupUser]
GO
CREATE TABLE [sal].[CustomerGroupUser](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[UserGroupID] [tinyint] NOT NULL default (0),
	[UserLevelID] [tinyint] NOT NULL default (0),
	[UserID] [int] NOT NULL default (0),
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupUser] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [UserGroupID] ASC, [UserLevelID] ASC, [UserID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupUser] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupUser] ADD CONSTRAINT [DF_CustomerGroupUser_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupInvT' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupInvT]
GO
CREATE TABLE [sal].[CustomerGroupInvT](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupInvT] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [InvTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupInvT] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupInvT] ADD CONSTRAINT [DF_CustomerGroupInvT_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupCutT' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupCutT]
GO
CREATE TABLE [sal].[CustomerGroupCutT](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[CustTypeID] [sal].[CustTypeID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupCutT] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [CustTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupCutT] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupCutT] ADD CONSTRAINT [DF_CustomerGroupCutT_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupPayT' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupPayT]
GO
CREATE TABLE [sal].[CustomerGroupPayT](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupPayT] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [PayTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupPayT] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupPayT] ADD CONSTRAINT [DF_CustomerGroupPayT_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupProv' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupProv]
GO
CREATE TABLE [sal].[CustomerGroupProv](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[ProvinceID] [gen].[ProvinceID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupProv] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [ProvinceID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupProv] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupProv] ADD CONSTRAINT [DF_CustomerGroupProv_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupCity' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupCity]
GO
CREATE TABLE [sal].[CustomerGroupCity](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupCity] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [CityID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupCity] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupCity] ADD CONSTRAINT [DF_CustomerGroupCity_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupAmoG' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupAmoG]
GO
CREATE TABLE [sal].[CustomerGroupAmoG](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[AmountID] [gen].[AmountID] NOT NULL,
	[AmountMin] [money] NOT NULL default(0),
	[AmountMax] [money] NOT NULL default(0),
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupAmoG] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [AmountID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupAmoG] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupAmoG] ADD CONSTRAINT [DF_CustomerGroupAmoG_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CustomerGroupCust' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[CustomerGroupCust]
GO
CREATE TABLE [sal].[CustomerGroupCust](
	[CustGroupID] [sal].[CustGroupID] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.CustomerGroupCust] PRIMARY KEY CLUSTERED 
	([CustGroupID] ASC, [CustomerID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.CustomerGroupCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sal].[CustomerGroupCust] ADD CONSTRAINT [DF_CustomerGroupCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

