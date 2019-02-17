IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroups' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroups]
GO
CREATE TABLE [pur].[SupplierGroups](
	[SuppGroupID] [pur].[SuppGroupID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroups] PRIMARY KEY CLUSTERED 
([SuppGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroups] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroups] ADD CONSTRAINT [DF_SupplierGroups_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupUser' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupUser]
GO
CREATE TABLE [pur].[SupplierGroupUser](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[UserGroupID] [tinyint] NOT NULL default (0),
	[UserLevelID] [tinyint] NOT NULL default (0),
	[UserID] [int] NOT NULL default (0),
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupUser] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [UserGroupID] ASC, [UserLevelID] ASC, [UserID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupUser] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupUser] ADD CONSTRAINT [DF_SupplierGroupUser_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupInvT' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupInvT]
GO
CREATE TABLE [pur].[SupplierGroupInvT](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupInvT] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [InvTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupInvT] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupInvT] ADD CONSTRAINT [DF_SupplierGroupInvT_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupSupT' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupSupT]
GO
CREATE TABLE [pur].[SupplierGroupSupT](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[SuppTypeID] [pur].[SuppTypeID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupSupT] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [SuppTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupSupT] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupSupT] ADD CONSTRAINT [DF_SupplierGroupSupT_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupPayT' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupPayT]
GO
CREATE TABLE [pur].[SupplierGroupPayT](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupPayT] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [PayTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupPayT] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupPayT] ADD CONSTRAINT [DF_SupplierGroupPayT_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupProv' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupProv]
GO
CREATE TABLE [pur].[SupplierGroupProv](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[ProvinceID] [gen].[ProvinceID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupProv] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [ProvinceID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupProv] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupProv] ADD CONSTRAINT [DF_SupplierGroupProv_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupCity' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupCity]
GO
CREATE TABLE [pur].[SupplierGroupCity](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupCity] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [CityID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupCity] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupCity] ADD CONSTRAINT [DF_SupplierGroupCity_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupAmoG' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupAmoG]
GO
CREATE TABLE [pur].[SupplierGroupAmoG](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[AmountID] [gen].[AmountID] NOT NULL,
	[AmountMin] [money] NOT NULL default(0),
	[AmountMax] [money] NOT NULL default(0),
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupAmoG] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [AmountID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupAmoG] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupAmoG] ADD CONSTRAINT [DF_SupplierGroupAmoG_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SupplierGroupSupp' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[SupplierGroupSupp]
GO
CREATE TABLE [pur].[SupplierGroupSupp](
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[Include] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.SupplierGroupSupp] PRIMARY KEY CLUSTERED 
	([SuppGroupID] ASC, [SupplierID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.SupplierGroupSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [pur].[SupplierGroupSupp] ADD CONSTRAINT [DF_SupplierGroupSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

