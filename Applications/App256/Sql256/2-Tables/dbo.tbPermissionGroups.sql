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
	[UserProfileID] [tinyint] NOT NULL,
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
(	[UserGroupID] ASC, [UserProfileID] ASC, [MenuID] ASC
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
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [UserProfileID]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [UserLevelID]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [TemplateID]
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
   ON his.dboPermissionGroups (ValidFrom, ValidTo, UserGroupID, UserProfileID, MenuID);   
GO
