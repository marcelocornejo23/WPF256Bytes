IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_dboUsers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[dboUsers]'))
	DROP INDEX [IX_dboUsers_ID_PERIOD_COLUMNS] ON [his].[dboUsers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Users' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[Users] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [dbo].[Users]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'dboUsers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[dboUsers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Users' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Users]
GO

CREATE TABLE [dbo].[Users](
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[UserName] [char](20) NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[UserGroupID] [tinyint] NOT NULL default (0),
	[UserLevelID] [tinyint] NOT NULL default (0),
	[ThemeID] [int] NOT NULL default (0),
	[EMail] [varchar](50) NOT NULL default (''),
	[Resolution] [varchar](15) NOT NULL default(''),
	[FormZoom] [int] NOT NULL default(100),
	[OpenMenu] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Users] PRIMARY KEY CLUSTERED 
(	[UserID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Users] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.Users] UNIQUE NONCLUSTERED 
(	[UserName] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Users] ADD CONSTRAINT [DF_dbo.Users_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [dbo].[Users]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [dbo].[Users]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.dboUsers))   
GO

CREATE NONCLUSTERED INDEX IX_dboUsers_ID_PERIOD_COLUMNS   
   ON his.dboUsers (ValidFrom, ValidTo, UserID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_dboPermissions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[dboPermissions]'))
	DROP INDEX [IX_dboPermissions_ID_PERIOD_COLUMNS] ON [his].[dboPermissions]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Permissions' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[Permissions] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [dbo].[Permissions]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'dboPermissions' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[dboPermissions]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Permissions' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Permissions]
GO

CREATE TABLE [dbo].[Permissions](
	[UserID] [int] NOT NULL,
	[MenuID] [int] NOT NULL,
	[IsVisible] [bit] NOT NULL,
	[IsEnabled] [bit] NOT NULL,
	[UserLevelID] [tinyint] NOT NULL,
	[TemplateID] [int] NOT NULL,
	[IsEnabledQ] [bit] NOT NULL,
	[IsEnabledR] [bit] NOT NULL,
	[IsEnabledI] [bit] NOT NULL,
	[IsEnabledU] [bit] NOT NULL,
	[IsEnabledD] [bit] NOT NULL,
	[IsEnabledS] [bit] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Permissions] PRIMARY KEY CLUSTERED 
(	[UserID] ASC,
	[MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Permissions] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Permissions] ADD  DEFAULT ((0)) FOR [IsVisible]
GO
ALTER TABLE [dbo].[Permissions] ADD  DEFAULT ((0)) FOR [IsEnabled]
GO
ALTER TABLE [dbo].[Permissions] ADD  DEFAULT ((5)) FOR [UserLevelID]
GO
ALTER TABLE [dbo].[Permissions] ADD  DEFAULT ((5)) FOR [TemplateID]
GO
ALTER TABLE [dbo].[Permissions] ADD  DEFAULT ((0)) FOR [IsEnabledQ]
GO
ALTER TABLE [dbo].[Permissions] ADD  DEFAULT ((0)) FOR [IsEnabledR]
GO
ALTER TABLE [dbo].[Permissions] ADD  DEFAULT ((0)) FOR [IsEnabledI]
GO
ALTER TABLE [dbo].[Permissions] ADD  DEFAULT ((0)) FOR [IsEnabledU]
GO
ALTER TABLE [dbo].[Permissions] ADD  DEFAULT ((0)) FOR [IsEnabledD]
GO
ALTER TABLE [dbo].[Permissions] ADD  DEFAULT ((0)) FOR [IsEnabledS]
GO
ALTER TABLE [dbo].[Permissions] ADD  CONSTRAINT [DF_dbo.Permissions_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [dbo].[Permissions]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [dbo].[Permissions]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.dboPermissions))   
GO

CREATE NONCLUSTERED INDEX IX_dboPermissions_ID_PERIOD_COLUMNS   
   ON his.dboPermissions (ValidFrom, ValidTo, UserID, MenuID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_dboPermissionGroups_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[dboPermissionGroups]'))
	DROP INDEX [IX_dboPermissionGroups_ID_PERIOD_COLUMNS] ON [his].[dboPermissionGroups]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PermissionGroups' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[PermissionGroups] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [dbo].[PermissionGroups]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'dboPermissionGroups' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[dboPermissionGroups]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PermissionGroups' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[PermissionGroups]
GO

CREATE TABLE [dbo].[PermissionGroups](
	[UserGroupID] [tinyint] NOT NULL,
	[UserLevelID] [tinyint] NOT NULL,
	[MenuID] [int] NOT NULL,
	[IsVisible] [bit] NOT NULL,
	[IsEnabled] [bit] NOT NULL,
	[TemplateID] [int] NOT NULL,
	[IsShortCut] [bit] NOT NULL,
	[IsEnabledQ] [bit] NOT NULL,
	[IsEnabledR] [bit] NOT NULL,
	[IsEnabledI] [bit] NOT NULL,
	[IsEnabledU] [bit] NOT NULL,
	[IsEnabledD] [bit] NOT NULL,
	[IsEnabledS] [bit] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PermissionGroups] PRIMARY KEY CLUSTERED 
(	[UserGroupID] ASC, [UserLevelID] ASC, [MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PermissionGroups] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [IsVisible]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [IsEnabled]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((5)) FOR [UserLevelID]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((5)) FOR [TemplateID]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [IsShortCut]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [IsEnabledQ]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [IsEnabledR]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [IsEnabledI]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [IsEnabledU]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [IsEnabledD]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [IsEnabledS]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  CONSTRAINT [DF_dbo.PermissionGroups_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [dbo].[PermissionGroups]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [dbo].[PermissionGroups]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.dboPermissionGroups))   
GO

CREATE NONCLUSTERED INDEX IX_dboPermissionGroups_ID_PERIOD_COLUMNS   
   ON his.dboPermissionGroups (ValidFrom, ValidTo, UserGroupID, UserLevelID, MenuID);   
GO
