IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccessFilters' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[AccessFilters]
GO

CREATE TABLE [dbo].[AccessFilters](
	[AccessFilterID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.AccessFilter] PRIMARY KEY CLUSTERED 
(	[AccessFilterID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.AccessFilter] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AssemblyMenu' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[AssemblyMenu]
GO

CREATE TABLE [dbo].[AssemblyMenu](
	[AssemblyID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[UpdUser] [dbo].[CreUser] NOT NULL,
	[UpdDate] [dbo].[CreDate] NOT NULL,
 CONSTRAINT [PK_dbo.AssemblyMenu] PRIMARY KEY CLUSTERED 
(
	[AssemblyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UN_dbo.AssemblyMenu] UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ComputerForms' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[ComputerForms]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Computers' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Computers]
GO

CREATE TABLE [dbo].[Computers](
	[ComputerID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](20) NOT NULL,
	[Description] [varchar](100) NOT NULL,
	[Users] [varchar](100) NOT NULL default(''),
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[Maintenance] [bit] NOT NULL default (0),
	[PrintServerID] [tinyint] NOT NULL default(1),
	[IPAddress] [char](15) NOT NULL default(''),
	[MacAddress] [char](12) NOT NULL default(''),
	[LocationID] [tinyint] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.Computers] PRIMARY KEY CLUSTERED 
([ComputerID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.Computers] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[ComputerForms](
	[ComputerID] [tinyint] NOT NULL,
	[PrintFormID] [tinyint] NOT NULL,
	[PrintTrayID] [tinyint] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.ComputerForms] PRIMARY KEY CLUSTERED 
([ComputerID] ASC, [PrintFormID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'KeyBindings' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[KeyBindings]
GO

CREATE TABLE [dbo].[KeyBindings](
	[UserID] [int] NOT NULL,
	[KeyGesture] [varchar](20)  NOT NULL,
	[WriteText] [varchar](250) NOT NULL,
 CONSTRAINT [PK_dbo.KeyBindings] PRIMARY KEY CLUSTERED 
(	[UserID] ASC, [KeyGesture] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Locations' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Locations]
GO

CREATE TABLE [dbo].[Locations](
	[LocationID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[PrintServerID] [tinyint] NOT NULL default(1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.Locations] PRIMARY KEY CLUSTERED 
(	[LocationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.Locations] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[LocationForms](
	[LocationID] [tinyint] NOT NULL,
	[PrintFormID] [tinyint] NOT NULL,
	[PrintTrayID] [int] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.LocationForms] PRIMARY KEY CLUSTERED 
([LocationID] ASC, [PrintFormID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Menu' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Menu]
GO

CREATE TABLE [dbo].[Menu](
	[MenuID] [int] IDENTITY(1,1) NOT NULL,
	[PadID] [int] NOT NULL,
	[OrdNum] [int] NOT NULL,
	[SubMenu] [varchar](50) NOT NULL default(''),
	[Header] [varchar](50) NOT NULL,
	[AssemblyName] [varchar](50) NOT NULL,
	[ParentControl] [varchar](50) NOT NULL default(''),
	[UserControl] [varchar](50) NOT NULL,
	[Icon] [varchar](500) NOT NULL,
	[Parameter] [varchar](20) NOT NULL default(''),
	[AccessFilterID] [TinyInt] NOT NULL default(0),
	[Note] [varchar](250) NOT NULL default(''),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.Menu] PRIMARY KEY CLUSTERED 
(	[MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Menu] ADD DEFAULT ('') FOR [Icon]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'MenuUsers' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[MenuUsers]
GO

CREATE TABLE [dbo].[MenuUsers](
	[UserID] [int] NOT NULL,
	[MenuID] [int]  NOT NULL,
	[IsOpen] [bit] NOT NULL,
	[OrdNum] [int] NOT NULL,
 CONSTRAINT [PK_dbo.MenuUsers] PRIMARY KEY CLUSTERED 
(	[UserID] ASC, [MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PadMenu' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[PadMenu]
GO

CREATE TABLE [dbo].[PadMenu](
	[PadID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Icon] [varchar](50) NOT NULL,
	[OrdNum] [int] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.PadMenu] PRIMARY KEY CLUSTERED 
(	[PadID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PadMenu] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PadMenu] ADD DEFAULT ('') FOR [Icon]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaperSizes' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[PaperSizes]
GO

CREATE TABLE [dbo].[PaperSizes](
	[PaperSizeID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](20) NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[Length] [int] NOT NULL default(0),
	[Width] [int] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.PaperSizes] PRIMARY KEY CLUSTERED 
(	[PaperSizeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PaperSizes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaperTypes' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[PaperTypes]
GO

CREATE TABLE [dbo].[PaperTypes](
	[PaperTypeID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](20) NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.PaperTypes] PRIMARY KEY CLUSTERED 
(	[PaperTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PaperTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Parameters' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Parameters]
GO

CREATE TABLE [dbo].[Parameters](
	[ParameterID] [tinyint] IDENTITY(1,1) NOT NULL,
	[SRVFileName] [varchar](100) NOT NULL,
	[SRVFilePath] [varchar](100) NOT NULL,
 CONSTRAINT [PK_dbo.Parameters] PRIMARY KEY CLUSTERED 
(	[ParameterID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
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
	[UserProfileID] [tinyint] NOT NULL,
	[UserLevelID] [tinyint] NOT NULL,
	[MenuID] [int] NOT NULL,
	[IsVisible] [bit] NULL,
	[IsEnabled] [bit] NULL,
	[TemplateID] [int] NOT NULL,
	[IsShortCut] [bit] NULL,
	[IsEnabledQ] [bit] NULL,
	[IsEnabledR] [bit] NULL,
	[IsEnabledI] [bit] NULL,
	[IsEnabledU] [bit] NULL,
	[IsEnabledD] [bit] NULL,
	[IsEnabledS] [bit] NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.PermissionGroups] PRIMARY KEY CLUSTERED 
(	[UserGroupID] ASC, [UserProfileID] ASC, [MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING OFF
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [UserProfileID]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [UserLevelID]
GO
ALTER TABLE [dbo].[PermissionGroups] ADD  DEFAULT ((0)) FOR [TemplateID]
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
	[IsVisible] [bit] NULL,
	[IsEnabled] [bit] NULL,
	[UserLevelID] [tinyint] NOT NULL,
	[TemplateID] [int] NOT NULL,
	[IsEnabledQ] [bit] NULL,
	[IsEnabledR] [bit] NULL,
	[IsEnabledI] [bit] NULL,
	[IsEnabledU] [bit] NULL,
	[IsEnabledD] [bit] NULL,
	[IsEnabledS] [bit] NULL,
	[IsCustom] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.Permissions] PRIMARY KEY CLUSTERED 
(	[UserID] ASC,
	[MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Permissions] ADD  DEFAULT ((5)) FOR [UserLevelID]
GO
ALTER TABLE [dbo].[Permissions] ADD  DEFAULT ((5)) FOR [TemplateID]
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

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PrinterMenuUsers' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[PrinterMenuUsers]
GO

CREATE TABLE [dbo].[PrinterMenuUsers](
	[UserID] [int] NOT NULL,
	[MenuID] [int] NOT NULL,
	[PrintTrayID] [int] NOT NULL,
	[LocationID] [int] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.PrinterMenuUsers] PRIMARY KEY CLUSTERED 
(	[UserID] ASC, [MenuID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Printers' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Printers]
GO

CREATE TABLE [dbo].[Printers](
	[PrinterID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](20) NOT NULL,
	[Description] [varchar](100) NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[Trays] [tinyint] NOT NULL default(1),
	[TraysPrn] [bit] NOT NULL default(0),
	[Maintenance] [bit] NOT NULL default (0),
	[IPAddress] [char](15) NOT NULL default(''),
	[MacAddress] [char](12) NOT NULL default(''),
	[Driver] [varchar](50) NOT NULL default(''),
	[LocationID] [tinyint] NOT NULL default(0),
	[ComputerID] [int] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.Printers] PRIMARY KEY CLUSTERED 
(	[PrinterID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.Printers] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PrinterTrays' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[PrinterTrays]
GO

CREATE TABLE [dbo].[PrinterTrays](
	[PrintTrayID] [int] IDENTITY(1,1) NOT NULL,
	[PrinterID] [tinyint] NOT NULL,
	[Tray] [tinyint] NOT NULL,
	[PrintFormID] [tinyint] NOT NULL default(0),
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[IsPrivate] [bit] NOT NULL default (0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.PrinterTrays] PRIMARY KEY CLUSTERED 
(	[PrintTrayID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UX_dbo.PrinterTrays] UNIQUE NONCLUSTERED 
(	[PrinterID] ASC, [Tray] ASC, [PrintFormID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PrintForms' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[PrintForms]
GO

CREATE TABLE [dbo].[PrintForms](
	[PrintFormID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](20) NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[PaperSizeID] [tinyint] NOT NULL,
	[PaperTypeID] [tinyint] NOT NULL,
	[Orientation] [char](10) NOT NULL,
	[BothSides] [varchar](15) NOT NULL default('NO'),
	[PagesPerSheet] [tinyint] NOT NULL default(1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.PrintForms] PRIMARY KEY CLUSTERED 
(	[PrintFormID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PrintForms] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PrintServers' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[PrintServers]
GO

CREATE TABLE [dbo].[PrintServers](
	[PrintServerID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](20) NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[Location] [varchar](50) NOT NULL default(''),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.PrintServers] PRIMARY KEY CLUSTERED 
(	[PrintServerID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PrintServers] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Process' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Process]
GO

CREATE TABLE [dbo].[Process](
	[ProcID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](100) NOT NULL,
	[Folder] [varchar](100) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.Process] PRIMARY KEY CLUSTERED 
(	[ProcID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TemplateDetails' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[TemplateDetails]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Templates' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Templates]
GO

CREATE TABLE [dbo].[Templates](
	[TemplateID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [char](50) NOT NULL,
	[MenuID] [int] NOT NULL,
	[UserControl] [varchar](50) NOT NULL default(''),
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.Template] PRIMARY KEY CLUSTERED 
(	[TemplateID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.Template] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[TemplateDetails](
	[TemplateID] [int] NOT NULL,
	[PageNo] [tinyint] NOT NULL default(0),
	[OrdNum] [tinyint] NOT NULL,
	[Field] [Varchar](30) NOT NULL,
	[Label] [Varchar](30) NOT NULL,
	[AssemblyName] [Varchar](60) NOT NULL default (''),
	[ClassName] [Varchar](60) NOT NULL,
	[StyleName] [Varchar](60) NOT NULL,
	[CntAddRow] [bit] NOT NULL default (1),
	[CntVerticalOrientation] [bit] NOT NULL default (1),
	[CntIsRequired] [bit] NOT NULL default (0),
	[CntIsGridQuery] [bit] NOT NULL default (0),
	[CntTipNote] [Varchar](200) NOT NULL default (''),
	[CntIsReadOnly] [bit] NOT NULL default (0),
	[LblWidth] [int] NOT NULL default(100),
	[LblFontSize] [tinyint] NOT NULL default(11),
	[LblAlignment] [Varchar](7) NOT NULL default ('Justify'),
	[LblFontStyle] [Varchar](50) NOT NULL default ('Italic'),
	[LblForeGround] [Varchar](20) NOT NULL default ('Black'),
	[LblBackGround] [Varchar](20) NOT NULL default ('Transparent'),
	[ValWidth] [int] NOT NULL default(200),
	[ValFontSize] [tinyint] NOT NULL default(11),
	[ValBinding] [bit] NOT NULL default (1),
	[TxtAlignment] [Varchar](6) NOT NULL default ('Left'),
	[TxtCharacterCasing] [Varchar](6) NOT NULL default ('Normal'),
	[TxtDataType] [Varchar](20) NOT NULL default (''),
	[TxtMask] [Varchar](20) NOT NULL default (''),
	[TxtMaxLength] [int] NOT NULL default(0),
	[TxtStringFormatEnabled] [Varchar](20) NOT NULL default (''),
	[TxtStringFormatDisabled] [Varchar](20) NOT NULL default (''),
	[TxtValidationRule] [Varchar](50) NOT NULL default (''),
 CONSTRAINT [PK_dbo.TemplateDetails] PRIMARY KEY CLUSTERED 
(	[TemplateID] ASC, [Field] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
 ) ON [PRIMARY]
GO

ALTER TABLE [dbo].[TemplateDetails]
   ADD CONSTRAINT FK_dboTemplateDetails_dboTemplates_Cascade
   FOREIGN KEY (TemplateID) REFERENCES [dbo].[Templates](TemplateID) ON DELETE CASCADE
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Themes' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Themes]
GO

CREATE TABLE [dbo].[Themes](
	[ThemeID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [char](20) NOT NULL,
	[Skin] [char](20) NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.Theme] PRIMARY KEY CLUSTERED 
(	[ThemeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UN_dbo.Themes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UX_dbo.Theme] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserGroupForms' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[UserGroupForms]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserGroups' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[UserGroups]
GO

CREATE TABLE [dbo].[UserGroups](
	[UserGroupID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[PrintServerID] [tinyint] NOT NULL default(1),
	[LocationID] [tinyint] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.UserGroup] PRIMARY KEY CLUSTERED 
(	[UserGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.UserGroup] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[UserGroupForms](
	[UserGroupID] [tinyint] NOT NULL,
	[PrintFormID] [tinyint] NOT NULL,
	[PrintTrayID] [int] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.UserGroupForms] PRIMARY KEY CLUSTERED 
([UserGroupID] ASC, [PrintFormID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserLevels' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[UserLevels]
GO

CREATE TABLE [dbo].[UserLevels](
	[UserLevelID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.UserLevel] PRIMARY KEY CLUSTERED 
(	[UserLevelID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.UserLevel] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserProfiles' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[UserProfiles]
GO

CREATE TABLE [dbo].[UserProfiles](
	[UserProfileID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.UserProfile] PRIMARY KEY CLUSTERED 
(	[UserProfileID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.UserProfile] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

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
	[UserProfileID] [tinyint] NOT NULL default (0),
	[ThemeID] [int] NOT NULL default (0),
	[EMail] [varchar](50) NOT NULL default (''),
	[Resolution] [varchar](15) NOT NULL default(''),
	[FormZoom] [int] NOT NULL default(100),
	[OpenMenu] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.Users] PRIMARY KEY CLUSTERED 
(	[UserID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.Users] UNIQUE NONCLUSTERED 
(	[UserName] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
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



