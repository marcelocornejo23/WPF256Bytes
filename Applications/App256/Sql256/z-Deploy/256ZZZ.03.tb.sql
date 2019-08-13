IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboComputerForms_dboComputers_Cascade')
	ALTER TABLE [dbo].[ComputerForms] DROP CONSTRAINT [FK_dboComputerForms_dboComputers_Cascade]	
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboUserGroupForms_dboUserGroups_Cascade')
	ALTER TABLE [dbo].[UserGroupForms] DROP CONSTRAINT [FK_dboUserGroupForms_dboUserGroups_Cascade]	
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboMenuUsers_dboUsers_Cascade')
	ALTER TABLE [dbo].[MenuUsers] DROP CONSTRAINT [FK_dboMenuUsers_dboUsers_Cascade]	
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboMenuUsers_dboMenu_Cascade')
	ALTER TABLE [dbo].[MenuUsers] DROP CONSTRAINT [FK_dboMenuUsers_dboMenu_Cascade]
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboPrinterTrays_dboPrinters_Cascade')
	ALTER TABLE [dbo].[PrinterTrays] DROP CONSTRAINT [FK_dboPrinterTrays_dboPrinters_Cascade]	
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AssemblyMenu' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[AssemblyMenu]
GO

CREATE TABLE [dbo].[AssemblyMenu](
	[AssemblyID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.AssemblyMenu] PRIMARY KEY CLUSTERED 
(	[AssemblyID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UN_dbo.AssemblyMenu] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.AssemblyMenu] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[AssemblyMenu] 
	ADD CONSTRAINT [DF_dbo.AssemblyMenu_rowguid]  DEFAULT (newid()) FOR [rowguid]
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
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[Maintenance] [bit] NOT NULL default (0),
	[PrintServerID] [tinyint] NOT NULL default(1),
	[MacAddress] [char](12) NOT NULL default(''),
	[Location] [varchar](50) NOT NULL default(''),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Computers] PRIMARY KEY CLUSTERED 
([ComputerID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.Computers] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Computers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Computers] ADD CONSTRAINT [DF_Computers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [dbo].[ComputerForms](
	[ComputerID] [tinyint] NOT NULL,
	[PrintFormID] [tinyint] NOT NULL,
	[PrintTrayID] [tinyint] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.ComputerForms] PRIMARY KEY CLUSTERED 
([ComputerID] ASC, [PrintFormID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.ComputerForms] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[ComputerForms] ADD CONSTRAINT [DF_ComputerForms_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ErrorLog' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[ErrorLog]
GO

CREATE TABLE [dbo].[ErrorLog](
	[ErrorLogID] [int] IDENTITY(1,1) NOT NULL,
	[ErrorTime] [datetime] NOT NULL,
	[UserLog] [varchar](50) NULL,
	[ErrorProcedure] [nvarchar](126) NULL,
	[ErrorLine] [int] NULL,
	[ErrorMessage] [nvarchar](400) NULL,
	[ErrorNumber] [int] NULL,
	[ErrorSeverity] [int] NULL,
	[ErrorState] [int] NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.ErrorLog] PRIMARY KEY CLUSTERED 
(	[ErrorLogID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.ErrorLog] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[ErrorLog] ADD CONSTRAINT [DF_ErrorLog_ErrorTime] 
	DEFAULT (getdate()) FOR [ErrorTime]
GO
ALTER TABLE [dbo].[ErrorLog] ADD CONSTRAINT [DF_ErrorLog_rowguid] 
	DEFAULT (newid()) FOR [rowguid]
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
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Menu] PRIMARY KEY CLUSTERED 
(	[MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Menu] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Menu] ADD DEFAULT ('') FOR [Icon]
GO
ALTER TABLE [dbo].[Menu] ADD CONSTRAINT [DF_dbo.Menu_rowguid] DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'MenuUsers' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[MenuUsers]
GO

CREATE TABLE [dbo].[MenuUsers](
	[UserGroupID] [tinyint] NOT NULL,
	[UserID] [int] NOT NULL,
	[MenuID] [int]  NOT NULL,
	[IsOpen] [bit] NOT NULL,
	[OrdNum] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.MenuUsers] PRIMARY KEY CLUSTERED 
(	[UserGroupID] ASC, [UserID] ASC, [MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.MenuUsers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[MenuUsers] ADD CONSTRAINT [DF_dbo.MenuUsers_rowguid] DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'KeyBindings' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[KeyBindings]
GO

CREATE TABLE [dbo].[KeyBindings](
	[UserGroupID] [tinyint] NOT NULL,
	[UserID] [int] NOT NULL,
	[KeyGesture] [varchar](20)  NOT NULL,
	[WriteText] [varchar](250) NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.KeyBindings] PRIMARY KEY CLUSTERED 
(	[UserGroupID] ASC, [UserID] ASC, [KeyGesture] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.KeyBindings] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[KeyBindings] ADD CONSTRAINT [DF_dbo.KeyBindings_rowguid] DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PadMenu] PRIMARY KEY CLUSTERED 
(	[PadID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PadMenu] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PadMenu] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[PadMenu] ADD CONSTRAINT [DF_dbo.PadMenu_rowguid] DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PaperSizes] PRIMARY KEY CLUSTERED 
(	[PaperSizeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PaperSizes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PaperSizes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PaperSizes] ADD  CONSTRAINT [DF_PaperSizes_rowguid]  DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PaperTypes] PRIMARY KEY CLUSTERED 
(	[PaperTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PaperTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PaperTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PaperTypes] ADD  CONSTRAINT [DF_PaperTypes_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Parameters' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Parameters]
GO

CREATE TABLE [dbo].[Parameters](
	[ParameterID] [tinyint] IDENTITY(1,1) NOT NULL,
 CONSTRAINT [PK_dbo.Parameters] PRIMARY KEY CLUSTERED 
(	[ParameterID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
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
	[Maintenance] [bit] NOT NULL default (0),
	[MacAddress] [char](12) NOT NULL default(''),
	[Driver] [varchar](50) NOT NULL default(''),
	[Location] [varchar](50) NOT NULL default(''),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Printers] PRIMARY KEY CLUSTERED 
(	[PrinterID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.Printers] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Printers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Printers] 
	ADD CONSTRAINT [DF_Printers_rowguid]  DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PrinterTrays] PRIMARY KEY CLUSTERED 
(	[PrintTrayID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UX_dbo.PrinterTrays] UNIQUE NONCLUSTERED 
(	[PrinterID] ASC, [Tray] ASC, [PrintFormID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PrinterTrays] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PrinterTrays] 
	ADD CONSTRAINT [DF_PrinterTrays_rowguid]  DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PrintForms] PRIMARY KEY CLUSTERED 
(	[PrintFormID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PrintForms] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PrintForms] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PrintForms] 
	ADD CONSTRAINT [DF_PrintForms_rowguid]  DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PrintServers] PRIMARY KEY CLUSTERED 
(	[PrintServerID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PrintServers] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PrintServers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PrintServers] ADD  CONSTRAINT [DF_PrintServers_rowguid]  DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Process] PRIMARY KEY CLUSTERED 
(	[ProcID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Process] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Process] ADD  CONSTRAINT [DF_Process_rowguid]  DEFAULT (newid()) FOR [rowguid]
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
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Template] PRIMARY KEY CLUSTERED 
(	[TemplateID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Template] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.Template] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Templates] ADD CONSTRAINT [DF_dbo.Templates_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.TemplateDetails] PRIMARY KEY CLUSTERED 
(	[TemplateID] ASC, [Field] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.TemplateDetails] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 ) ON [PRIMARY]
GO

ALTER TABLE [dbo].[TemplateDetails] ADD CONSTRAINT [DF_dbo.TemplateDetails_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Theme] PRIMARY KEY CLUSTERED 
(	[ThemeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UN_dbo.Themes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Theme] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.Theme] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Themes] ADD CONSTRAINT [DF_dbo.Themes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserGroupForms' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[ComputerForms]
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
	[Location] [varchar](50) NOT NULL default(''),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.UserGroup] PRIMARY KEY CLUSTERED 
(	[UserGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.UserGroup] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.UserGroup] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[UserGroups] ADD CONSTRAINT [DF_dbo.UserGroups_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [dbo].[UserGroupForms](
	[UserGroupID] [tinyint] NOT NULL,
	[PrintFormID] [tinyint] NOT NULL,
	[PrintTrayID] [int] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.UserGroupForms] PRIMARY KEY CLUSTERED 
([UserGroupID] ASC, [PrintFormID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.UserGroupForms] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[UserGroupForms] ADD CONSTRAINT [DF_UserGroupForms_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.UserProfile] PRIMARY KEY CLUSTERED 
(	[UserProfileID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.UserProfile] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.UserProfile] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[UserProfiles] ADD CONSTRAINT [DF_dbo.UserProfiles_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.UserLevel] PRIMARY KEY CLUSTERED 
(	[UserLevelID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.UserLevel] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.UserLevel] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[UserLevels] ADD CONSTRAINT [DF_dbo.UserLevels_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FileTypes' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[FileTypes]
GO

CREATE TABLE [dbo].[FileTypes](
	[FileTypeID] [dbo].[FileTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](50) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.FileTypes] PRIMARY KEY CLUSTERED 
([FileTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.FileTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.FileTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[FileTypes] ADD CONSTRAINT [DF_FileTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FileTablesMenu' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[FileTablesMenu]
GO
CREATE TABLE [dbo].[FileTablesMenu](
	[MenuID] [int] NOT NULL,
	[ParentSchema] [char](3) NOT NULL,
	[ParentTable] [varchar] (20) NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.FileTablesMenu] PRIMARY KEY CLUSTERED 
([MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.FileTablesMenu] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[FileTablesMenu] ADD CONSTRAINT [DF_FileTablesMenu_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FileTypesMenu' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[FileTypesMenu]
GO
CREATE TABLE [dbo].[FileTypesMenu](
	[MenuID] [int] NOT NULL,
	[FileTypeID] [dbo].[FileTypeID] NOT NULL,
	[Active] [dbo].[Active],
	[IsDefault] [bit] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.FileTypesMenu] PRIMARY KEY CLUSTERED 
([MenuID] ASC, [FileTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.FileTypesMenu] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[FileTypesMenu] ADD CONSTRAINT [DF_FileTypesMenu_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Files' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Files]
GO

CREATE TABLE [dbo].[Files](
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboComputerForms_dboComputers_Cascade')
	ALTER TABLE [dbo].[ComputerForms] DROP CONSTRAINT [FK_dboComputerForms_dboComputers_Cascade]	
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboUserGroupForms_dboUserGroups_Cascade')
	ALTER TABLE [dbo].[UserGroupForms] DROP CONSTRAINT [FK_dboUserGroupForms_dboUserGroups_Cascade]	
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboMenuUsers_dboUsers_Cascade')
	ALTER TABLE [dbo].[MenuUsers] DROP CONSTRAINT [FK_dboMenuUsers_dboUsers_Cascade]	
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboMenuUsers_dboMenu_Cascade')
	ALTER TABLE [dbo].[MenuUsers] DROP CONSTRAINT [FK_dboMenuUsers_dboMenu_Cascade]
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboPrinterTrays_dboPrinters_Cascade')
	ALTER TABLE [dbo].[PrinterTrays] DROP CONSTRAINT [FK_dboPrinterTrays_dboPrinters_Cascade]	
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AssemblyMenu' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[AssemblyMenu]
GO

CREATE TABLE [dbo].[AssemblyMenu](
	[AssemblyID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.AssemblyMenu] PRIMARY KEY CLUSTERED 
(	[AssemblyID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UN_dbo.AssemblyMenu] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.AssemblyMenu] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[AssemblyMenu] 
	ADD CONSTRAINT [DF_dbo.AssemblyMenu_rowguid]  DEFAULT (newid()) FOR [rowguid]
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
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[Maintenance] [bit] NOT NULL default (0),
	[PrintServerID] [tinyint] NOT NULL default(1),
	[MacAddress] [char](12) NOT NULL default(''),
	[Location] [varchar](50) NOT NULL default(''),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Computers] PRIMARY KEY CLUSTERED 
([ComputerID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.Computers] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Computers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Computers] ADD CONSTRAINT [DF_Computers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [dbo].[ComputerForms](
	[ComputerID] [tinyint] NOT NULL,
	[PrintFormID] [tinyint] NOT NULL,
	[PrintTrayID] [tinyint] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.ComputerForms] PRIMARY KEY CLUSTERED 
([ComputerID] ASC, [PrintFormID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.ComputerForms] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[ComputerForms] ADD CONSTRAINT [DF_ComputerForms_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ErrorLog' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[ErrorLog]
GO

CREATE TABLE [dbo].[ErrorLog](
	[ErrorLogID] [int] IDENTITY(1,1) NOT NULL,
	[ErrorTime] [datetime] NOT NULL,
	[UserLog] [varchar](50) NULL,
	[ErrorProcedure] [nvarchar](126) NULL,
	[ErrorLine] [int] NULL,
	[ErrorMessage] [nvarchar](400) NULL,
	[ErrorNumber] [int] NULL,
	[ErrorSeverity] [int] NULL,
	[ErrorState] [int] NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.ErrorLog] PRIMARY KEY CLUSTERED 
(	[ErrorLogID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.ErrorLog] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[ErrorLog] ADD CONSTRAINT [DF_ErrorLog_ErrorTime] 
	DEFAULT (getdate()) FOR [ErrorTime]
GO
ALTER TABLE [dbo].[ErrorLog] ADD CONSTRAINT [DF_ErrorLog_rowguid] 
	DEFAULT (newid()) FOR [rowguid]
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
	[Note] [varchar](250) NOT NULL default(''),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Menu] PRIMARY KEY CLUSTERED 
(	[MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Menu] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Menu] ADD DEFAULT ('') FOR [Icon]
GO
ALTER TABLE [dbo].[Menu] ADD CONSTRAINT [DF_dbo.Menu_rowguid] DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'MenuUsers' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[MenuUsers]
GO

CREATE TABLE [dbo].[MenuUsers](
	[UserGroupID] [tinyint] NOT NULL,
	[UserID] [int] NOT NULL,
	[MenuID] [int]  NOT NULL,
	[IsOpen] [bit] NOT NULL,
	[OrdNum] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.MenuUsers] PRIMARY KEY CLUSTERED 
(	[UserGroupID] ASC, [UserID] ASC, [MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.MenuUsers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[MenuUsers] ADD CONSTRAINT [DF_dbo.MenuUsers_rowguid] DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'KeyBindings' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[KeyBindings]
GO

CREATE TABLE [dbo].[KeyBindings](
	[UserGroupID] [tinyint] NOT NULL,
	[UserID] [int] NOT NULL,
	[KeyGesture] [varchar](20)  NOT NULL,
	[WriteText] [varchar](250) NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.KeyBindings] PRIMARY KEY CLUSTERED 
(	[UserGroupID] ASC, [UserID] ASC, [KeyGesture] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.KeyBindings] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[KeyBindings] ADD CONSTRAINT [DF_dbo.KeyBindings_rowguid] DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PadMenu] PRIMARY KEY CLUSTERED 
(	[PadID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PadMenu] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PadMenu] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[PadMenu] ADD CONSTRAINT [DF_dbo.PadMenu_rowguid] DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PaperSizes] PRIMARY KEY CLUSTERED 
(	[PaperSizeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PaperSizes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PaperSizes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PaperSizes] ADD  CONSTRAINT [DF_PaperSizes_rowguid]  DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PaperTypes] PRIMARY KEY CLUSTERED 
(	[PaperTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PaperTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PaperTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PaperTypes] ADD  CONSTRAINT [DF_PaperTypes_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Parameters' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Parameters]
GO

CREATE TABLE [dbo].[Parameters](
	[ParameterID] [tinyint] IDENTITY(1,1) NOT NULL,
 CONSTRAINT [PK_dbo.Parameters] PRIMARY KEY CLUSTERED 
(	[ParameterID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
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
	[Maintenance] [bit] NOT NULL default (0),
	[MacAddress] [char](12) NOT NULL default(''),
	[Driver] [varchar](50) NOT NULL default(''),
	[Location] [varchar](50) NOT NULL default(''),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Printers] PRIMARY KEY CLUSTERED 
(	[PrinterID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.Printers] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Printers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Printers] 
	ADD CONSTRAINT [DF_Printers_rowguid]  DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PrinterTrays] PRIMARY KEY CLUSTERED 
(	[PrintTrayID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UX_dbo.PrinterTrays] UNIQUE NONCLUSTERED 
(	[PrinterID] ASC, [Tray] ASC, [PrintFormID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PrinterTrays] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PrinterTrays] 
	ADD CONSTRAINT [DF_PrinterTrays_rowguid]  DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PrintForms] PRIMARY KEY CLUSTERED 
(	[PrintFormID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PrintForms] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PrintForms] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PrintForms] 
	ADD CONSTRAINT [DF_PrintForms_rowguid]  DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PrintServers] PRIMARY KEY CLUSTERED 
(	[PrintServerID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PrintServers] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PrintServers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PrintServers] ADD  CONSTRAINT [DF_PrintServers_rowguid]  DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Process] PRIMARY KEY CLUSTERED 
(	[ProcID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Process] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Process] ADD  CONSTRAINT [DF_Process_rowguid]  DEFAULT (newid()) FOR [rowguid]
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
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Template] PRIMARY KEY CLUSTERED 
(	[TemplateID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Template] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.Template] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Templates] ADD CONSTRAINT [DF_dbo.Templates_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.TemplateDetails] PRIMARY KEY CLUSTERED 
(	[TemplateID] ASC, [Field] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.TemplateDetails] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 ) ON [PRIMARY]
GO

ALTER TABLE [dbo].[TemplateDetails] ADD CONSTRAINT [DF_dbo.TemplateDetails_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Theme] PRIMARY KEY CLUSTERED 
(	[ThemeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UN_dbo.Themes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Theme] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.Theme] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Themes] ADD CONSTRAINT [DF_dbo.Themes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserGroupForms' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[ComputerForms]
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
	[Location] [varchar](50) NOT NULL default(''),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.UserGroup] PRIMARY KEY CLUSTERED 
(	[UserGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.UserGroup] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.UserGroup] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[UserGroups] ADD CONSTRAINT [DF_dbo.UserGroups_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [dbo].[UserGroupForms](
	[UserGroupID] [tinyint] NOT NULL,
	[PrintFormID] [tinyint] NOT NULL,
	[PrintTrayID] [int] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.UserGroupForms] PRIMARY KEY CLUSTERED 
([UserGroupID] ASC, [PrintFormID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.UserGroupForms] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[UserGroupForms] ADD CONSTRAINT [DF_UserGroupForms_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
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
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.UserLevel] PRIMARY KEY CLUSTERED 
(	[UserLevelID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.UserLevel] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.UserLevel] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[UserLevels] ADD CONSTRAINT [DF_dbo.UserLevels_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FileTypes' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[FileTypes]
GO

CREATE TABLE [dbo].[FileTypes](
	[FileTypeID] [dbo].[FileTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](50) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.FileTypes] PRIMARY KEY CLUSTERED 
([FileTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.FileTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.FileTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[FileTypes] ADD CONSTRAINT [DF_FileTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FileTablesMenu' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[FileTablesMenu]
GO
CREATE TABLE [dbo].[FileTablesMenu](
	[MenuID] [int] NOT NULL,
	[ParentSchema] [char](3) NOT NULL,
	[ParentTable] [varchar] (20) NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.FileTablesMenu] PRIMARY KEY CLUSTERED 
([MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.FileTablesMenu] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[FileTablesMenu] ADD CONSTRAINT [DF_FileTablesMenu_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FileTypesMenu' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[FileTypesMenu]
GO
CREATE TABLE [dbo].[FileTypesMenu](
	[MenuID] [int] NOT NULL,
	[FileTypeID] [dbo].[FileTypeID] NOT NULL,
	[Active] [dbo].[Active],
	[IsDefault] [bit] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.FileTypesMenu] PRIMARY KEY CLUSTERED 
([MenuID] ASC, [FileTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.FileTypesMenu] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[FileTypesMenu] ADD CONSTRAINT [DF_FileTypesMenu_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Files' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Files]
GO

CREATE TABLE [dbo].[Files](
	[FileID] [dbo].[FileID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](100) NOT NULL,
	[Extension] [varchar](10) NOT NULL,
	[DataBinary] [varbinary](max) NOT NULL,
	[FileTypeID] [dbo].[FileTypeID] NOT NULL,
	[MenuID] [int] NOT NULL,
	[ParentID] [int] NOT NULL,
	[ParentSchema] [char](3) NOT NULL,
	[ParentTable] [varchar](20) NOT NULL,
	[CreUser] [dbo].[CreUser] NOT NULL,
	[CreDate] [dbo].[CreDate] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Files] PRIMARY KEY CLUSTERED 
([FileID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Files] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Files] ADD CONSTRAINT [DF_Files_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Create Trigger [dbo].[fiFiles] On [dbo].[Files] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @ParentSchema char(3),@ParentTable varchar(20)
		Select @ParentSchema=ParentSchema,@ParentTable=ParentTable 
			From [dbo].[FileTablesMenu] Where MenuID=(Select Top 1 MenuID From Inserted)
		If LEN(rtrim(@ParentSchema))>0
			Begin
				Declare @TableName varchar(100),@TriggerName varchar(100),
					@PrimaryKey varchar(50),@RunSQL varchar(1000),
					@Separator char(1)='.'
				Set @TableName='['+@ParentSchema+'].['+@ParentTable+']'
				Set @TriggerName='['+@ParentSchema+'].[fdFile'+@ParentTable+']'
				Select @PrimaryKey=COLUMN_NAME From INFORMATION_SCHEMA.KEY_COLUMN_USAGE
					Where OBJECTPROPERTY(OBJECT_ID(CONSTRAINT_SCHEMA + '.' + QUOTENAME(CONSTRAINT_NAME)), 'IsPrimaryKey') = 1
						AND TABLE_NAME = @ParentTable AND TABLE_SCHEMA = @ParentSchema
				IF NOT EXISTS (SELECT * FROM sys.triggers 
					WHERE object_id = OBJECT_ID(@TriggerName))
					Set @RunSQL='Create Trigger '+@TriggerName+' On '+@TableName+' For Delete ' +
					'As 
					Begin 
						Set Xact_Abort, NoCount On 
						Begin Try 
							Delete From [dbo].[Files] 
								Where ParentSchema+'''+@Separator+'''+ParentTable+Convert(varchar(15),ParentID) In 
								(Select '''+@ParentSchema+@Separator+@ParentTable+'''+Convert(varchar(15),'+@PrimaryKey+')
									From Deleted)
						End Try 
						Begin Catch
							If @@Trancount>0 Rollback Transaction
							Declare @ErrorID int,@RaisError bit=0
							Exec [dbo].[uspErrorLog] @ErrorID Output
							Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
						End Catch
					End'
					Exec(@RunSQL)
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO


 CONSTRAINT [PK_dbo.Files] PRIMARY KEY CLUSTERED 
([FileID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Files] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Files] ADD CONSTRAINT [DF_Files_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Create Trigger [dbo].[fiFiles] On [dbo].[Files] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @ParentSchema char(3),@ParentTable varchar(20)
		Select @ParentSchema=ParentSchema,@ParentTable=ParentTable 
			From [dbo].[FileTablesMenu] Where MenuID=(Select Top 1 MenuID From Inserted)
		If LEN(rtrim(@ParentSchema))>0
			Begin
				Declare @TableName varchar(100),@TriggerName varchar(100),
					@PrimaryKey varchar(50),@RunSQL varchar(1000),
					@Separator char(1)='.'
				Set @TableName='['+@ParentSchema+'].['+@ParentTable+']'
				Set @TriggerName='['+@ParentSchema+'].[fdFile'+@ParentTable+']'
				Select @PrimaryKey=COLUMN_NAME From INFORMATION_SCHEMA.KEY_COLUMN_USAGE
					Where OBJECTPROPERTY(OBJECT_ID(CONSTRAINT_SCHEMA + '.' + QUOTENAME(CONSTRAINT_NAME)), 'IsPrimaryKey') = 1
						AND TABLE_NAME = @ParentTable AND TABLE_SCHEMA = @ParentSchema
				IF NOT EXISTS (SELECT * FROM sys.triggers 
					WHERE object_id = OBJECT_ID(@TriggerName))
					Set @RunSQL='Create Trigger '+@TriggerName+' On '+@TableName+' For Delete ' +
					'As 
					Begin 
						Set Xact_Abort, NoCount On 
						Begin Try 
							Delete From [dbo].[Files] 
								Where ParentSchema+'''+@Separator+'''+ParentTable+Convert(varchar(15),ParentID) In 
								(Select '''+@ParentSchema+@Separator+@ParentTable+'''+Convert(varchar(15),'+@PrimaryKey+')
									From Deleted)
						End Try 
						Begin Catch
							If @@Trancount>0 Rollback Transaction
							Declare @ErrorID int,@RaisError bit=0
							Exec [dbo].[uspErrorLog] @ErrorID Output
							Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
						End Catch
					End'
					Exec(@RunSQL)
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

