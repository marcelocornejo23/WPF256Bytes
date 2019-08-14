Create Default [dbo].[dflUser] as upper(substring(suser_sname(),charindex('\',suser_sname())+1,
	len(suser_sname())-charindex('\',suser_sname())))
GO	
Create Default [dbo].[dflDate] as getdate()	
GO
Create Default [dbo].[dflInt] as 0
GO
Create Default [dbo].[dflBit] as 0
GO
Create Default [dbo].[dflChar] as ''
GO
Create Default [dbo].[dflOne] as 1
GO

CREATE TYPE [dbo].[DocPrinter] FROM [varchar](200) NOT NULL
CREATE TYPE [dbo].[Active] FROM [bit] NULL 
CREATE TYPE [dbo].[FileTypeID] FROM [int] NOT NULL
CREATE TYPE [dbo].[FileID] FROM [int] NOT NULL
GO

CREATE TYPE [dbo].[UserName] FROM [varchar](20) NOT NULL
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[dbo].[UserName]' , @futureonly='futureonly'
GO
Create Type [dbo].[CreUser] From [varchar](20) Not Null
EXEC sys.sp_bindefault @defname=N'[dbo].[dflUser]', @objname=N'[dbo].[CreUser]' , @futureonly='futureonly'
GO
Create Type [dbo].[CreDate] From [datetime] Not Null
EXEC sys.sp_bindefault @defname=N'[dbo].[dflDate]', @objname=N'[dbo].[CreDate]' , @futureonly='futureonly'
GO
Create Type [dbo].[UpdUser] From [varchar](20) Not Null
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[dbo].[UpdUser]' , @futureonly='futureonly'
GO
Create Type [dbo].[UpdDate] From [datetime] Null
GO

Create Function dbo.ufnSplitList
(
    @List varchar(max)
)
Returns @RtnValue Table
(
    Id INT IDENTITY(1,1),
    Value VARCHAR(max)
)
As
Begin
	Declare @SplitOn varchar(5) = ','
	Set @List = (REPLACE(@List, '''', ''))
	While (CHARINDEX(@SplitOn,@List)>0)
	Begin
		Insert Into @RtnValue (value)
		Select Value = LTRIM(RTRIM(SUBSTRING(@List, 1, CHARINDEX(@SplitOn, @List)-1)))  
		Set @List = SUBSTRING(@List, CHARINDEX(@SplitOn,@List) + LEN(@SplitOn), LEN(@List))
	End
	Insert Into @RtnValue (Value)
	Select Value = LTRIM(RTRIM(@List))
	Return
End
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboComputerForms_dboComputers_Cascade')
	ALTER TABLE [dbo].[ComputerForms] DROP CONSTRAINT [FK_dboComputerForms_dboComputers_Cascade]	
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboUserGroupForms_dboUserGroups_Cascade')
	ALTER TABLE [dbo].[UserGroupForms] DROP CONSTRAINT [FK_dboUserGroupForms_dboUserGroups_Cascade]	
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
	[Note] [varchar](50) NOT NULL default(''),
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
	[DataBinary] [varbinary](Max) NOT NULL,
	[FileTypeID] [dbo].[FileTypeID] NOT NULL,
	[MenuID] [int] NOT NULL,
	[ParentID] [int] NOT NULL Default(0),
	[ParentSchema] [char](3) NOT NULL,
	[ParentTable] [varchar] (20) NOT NULL,
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspErrorPrint]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspErrorPrint]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspErrorLog]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspErrorLog]
GO

Create Procedure [dbo].[uspErrorPrint]
	(@ErrorID int=0,@RaisError bit=0)
As
Begin
	Set NoCount On
	Declare @ErrorDetail varchar(1000),
		@ErrorSeverity Int=ERROR_SEVERITY(),
		@ErrorState Int=ERROR_STATE()
	Set @ErrorDetail=case when @ErrorID<>0 then 'Error Nº '+
			Right('00000000'+Convert(varchar(8),@ErrorID),8)+', '
			else '' end+
		'Message ' + error_message() +
		', Number '+CONVERT(varchar(50), ERROR_NUMBER())+
		', Severity ' + CONVERT(varchar(5), @ErrorSeverity) +
		', State ' + CONVERT(varchar(5), @ErrorState) + 
		', Procedure ' + ISNULL(ERROR_PROCEDURE(), '-') + 
		', Line ' + CONVERT(varchar(5), ERROR_LINE())	
    If @RaisError=1 
		Raiserror (@ErrorDetail,@ErrorSeverity,@ErrorState)		
	Else 
		Print @ErrorDetail	
End
GO

Create Procedure [dbo].[uspErrorLog] 
    @ErrorID int output,@UserLog varchar(20)='',@ErrorProcedure nvarchar(126)=''
As                               
Begin
	Set NoCount On
    Begin Try
        If ERROR_NUMBER() IS NULL
            Return	-- no exite error para informar
        If XACT_STATE() = -1
			Begin
				Print 'No Puede Informarse el Error Hasta que la Transaccion Actual se Anule'
				Return
			End
        Insert [dbo].[ErrorLog] 
            (UserLog,ErrorNumber,ErrorSeverity,ErrorState,ErrorProcedure,ErrorLine,ErrorMessage)
	        Values (@UserLog,ERROR_NUMBER(),ERROR_SEVERITY(),ERROR_STATE(),
				Case When ERROR_PROCEDURE() IS NULL OR ERROR_PROCEDURE()='uspErrorPrint' Then 
				Case When OBJECT_NAME(@@PROCID)='uspErrorLog' Then @ErrorProcedure else 
					OBJECT_NAME(@@PROCID) End Else ERROR_PROCEDURE() End,
				ERROR_LINE(),ERROR_MESSAGE())
		Set @ErrorID=@@IDENTITY
    End Try
    Begin Catch
        Print 'No Pudo Informarse el Error, Hubo Una Falla en dbo.ErrorLog: ';
        Execute [dbo].[uspErrorPrint] 
        Return -1;
    End Catch
End
GO
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboComputerForms_dboComputers_Cascade')
	ALTER TABLE [dbo].[ComputerForms] DROP CONSTRAINT [FK_dboComputerForms_dboComputers_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Computers' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ComputerForms' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[ComputerForms]
		   ADD CONSTRAINT FK_dboComputerForms_dboComputers_Cascade
		   FOREIGN KEY (ComputerID) REFERENCES [dbo].[Computers](ComputerID) ON DELETE CASCADE
	END
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboUserGroupForms_dboUserGroups_Cascade')
	ALTER TABLE [dbo].[UserGroupForms] DROP CONSTRAINT [FK_dboUserGroupForms_dboUserGroups_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserGroups' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserGroupForms' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[UserGroupForms]
		   ADD CONSTRAINT FK_dboUserGroupForms_dboUserGroups_Cascade
		   FOREIGN KEY (UserGroupID) REFERENCES [dbo].[UserGroups](UserGroupID) ON DELETE CASCADE
	END
GO


IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboMenuUsers_dboMenu_Cascade')
	ALTER TABLE [dbo].[MenuUsers] DROP CONSTRAINT [FK_dboMenuUsers_dboMenu_Cascade]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Menu' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'MenuUsers' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[MenuUsers]
		   ADD CONSTRAINT FK_dboMenuUsers_dboMenu_Cascade
		   FOREIGN KEY (MenuID) REFERENCES [dbo].[Menu](MenuID) ON DELETE CASCADE
   END
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboPrinterTrays_dboPrinters_Cascade')
	ALTER TABLE [dbo].[PrinterTrays] DROP CONSTRAINT [FK_dboPrinterTrays_dboPrinters_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Printers' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PrinterTrays' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[PrinterTrays]
		   ADD CONSTRAINT FK_dboPrinterTrays_dboPrinters_Cascade
		   FOREIGN KEY (PrinterID) REFERENCES [dbo].[Printers](PrinterID) ON DELETE CASCADE
	END
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fdUsers]'))
	Drop Trigger [dbo].[fdUsers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fiUsers]'))
	Drop Trigger [dbo].[fiUsers]
GO

Create Trigger [dbo].[fiUsers] On [dbo].[Users] For Insert As
Begin
	Set NoCount On
	Begin Try
		Insert Into [dbo].[Permissions]
			(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,
				TemplateID,IsEnabledQ,IsEnabledR,IsEnabledI,
				IsEnabledU,IsEnabledD,IsEnabledS)
			Select a.UserID,b.MenuID,b.IsVisible,b.IsEnabled,
				b.UserLevelID,b.TemplateID,b.IsEnabledQ,b.IsEnabledR,
				b.IsEnabledI,b.IsEnabledU,b.IsEnabledD,b.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[PermissionGroups] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserLevelID=b.UserLevelID
				Where b.MenuID is not null	
		Insert Into [dbo].[MenuUsers]
			(UserID,MenuID,OrdNum,UserGroupID)
			Select a.UserID,b.MenuID,99,0
				From Inserted a
				Left Outer Join [dbo].[PermissionGroups] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserLevelID=b.UserLevelID
				Where b.IsShortCut=1					
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

Create Trigger [dbo].[fdUsers] On [dbo].[Users] For Delete As
Begin
	Set NoCount On
	Begin Try
		Delete From [dbo].[Permissions]
			Where UserID In (Select UserID From Deleted)
		Delete From [dbo].[MenuUsers] 
			Where UserID In (Select UserID From Deleted)
		Delete From [dbo].[KeyBindings] 
			Where UserID In (Select UserID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fdUserGroups]'))
	Drop Trigger [dbo].[fdUserGroups]
GO

Create Trigger [dbo].[fdUserGroups] On [dbo].[UserGroups] For Delete As
Begin
	Set NoCount On
	Begin Try
		Delete From [dbo].[PermissionGroups]
			Where UserGroupID In (Select UserGroupID From Deleted)
		Delete From [dbo].[MenuUsers] 
			Where UserGroupID In (Select UserGroupID From Deleted)
				and UserID=0
		Delete From [dbo].[KeyBindings] 
			Where UserGroupID In (Select UserGroupID From Deleted)
				and UserID=0
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fdUserLevels]'))
	Drop Trigger [dbo].[fdUserLevels]
GO

Create Trigger [dbo].[fdUserLevels] On [dbo].[UserLevels] For Delete As
Begin
	Set NoCount On
	Begin Try
		Delete From [dbo].[PermissionGroups]
			Where UserLevelID In (Select UserLevelID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fdMenu]'))
	Drop Trigger [dbo].[fdMenu]
GO

Create Trigger [dbo].[fdMenu] On [dbo].[Menu] For Delete As
Begin
	Set NoCount On
	Begin Try
		Delete From [dbo].[Permissions]
			Where MenuID In (Select MenuID From Deleted)
		Delete From [dbo].[PermissionGroups]
			Where MenuID In (Select MenuID From Deleted)
		Delete From [dbo].[MenuUsers]
			Where MenuID In (Select MenuID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

IF EXISTS(SELECT 1 from sys.views where name='vMenu' and type='v')
	DROP VIEW [dbo].[vMenu]
GO

Create View [dbo].[vMenu]
As
Select a.MenuID,a.PadID,PadName=b.Name,PadIcon=b.Icon,PadOrdNum=b.OrdNum,
	a.SubMenu,a.Header,a.AssemblyName,a.ParentControl,a.UserControl,a.Icon,
	a.Parameter,a.OrdNum
	From [dbo].[Menu] a
	Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPadMenu' and type='v')
	DROP VIEW [dbo].[vPadMenu]
IF EXISTS(SELECT 1 from sys.views where name='vPadPermissions' and type='v')
	DROP VIEW [dbo].[vPadPermissions]
GO

Create View [dbo].[vPadMenu]
As
	Select PadID,PadOrdNum=OrdNum,PadName=Name,MenuID=0,SubMenu='',
		Header=Name,AssemblyName='',ParentControl='',UserControl='',
		Icon,Parameter='',OrdNum=0
		From [dbo].[PadMenu]
	Union	
	Select a.PadID,PadOrdNum=b.OrdNum,PadName=b.Name,a.MenuID,
		a.SubMenu,a.Header,a.AssemblyName,a.ParentControl,a.UserControl,
		a.Icon,a.Parameter,a.OrdNum
		From [dbo].[Menu] a
		Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
	Union	
	Select a.PadID,PadOrdNum=b.OrdNum,PadName=b.Name,MenuID=0,SubMenu='',
		Header=SubMenu,AssemblyName='',ParentControl='',UserControl='',
		Icon='SubMenu',Parameter='',OrdNum=99
		From [dbo].[Menu] a
		Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
		Where a.SubMenu<>''		
GO

Create View [dbo].[vPadPermissions]
As
Select a.PadID,b.UserID
	From [dbo].[Menu] a
	Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID
	Where b.IsEnabled=1
	Group By a.PadID,b.UserID
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetMenuFly]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetMenuFly]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetMenuTop]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetMenuTop]
GO	

IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[dbo].[ufnMenuUsers]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[ufnMenuUsers]
GO

Create Function [dbo].[ufnMenuUsers]
	(
		@UserID int
	)
Returns Table
As
Return
(	
	Select UserGroupID,UserID,MenuID,IsOpen,OrdNum
		From [dbo].[MenuUsers]
		Where UserID=@UserID
	Union
	Select UserGroupID,UserID,MenuID,IsOpen,OrdNum
		From [dbo].[MenuUsers]
		Where UserID=0 and UserGroupID=(Select UserGroupID From [dbo].[Users] Where UserID=@UserID)
			and MenuID Not In (Select MenuID From [dbo].[MenuUsers] Where UserID=@UserID)
	Union
	Select UserGroupID,UserID,MenuID,IsOpen,OrdNum
		From [dbo].[MenuUsers]
		Where UserID=0 and UserGroupID=0
			and MenuID Not In (Select MenuID From [dbo].[MenuUsers] Where UserID=@UserID)
			and MenuID Not In (Select MenuID From [dbo].[MenuUsers]	Where UserID=0 
				and UserGroupID=(Select UserGroupID From [dbo].[Users] Where UserID=@UserID)
				and MenuID Not In (Select MenuID From [dbo].[MenuUsers] Where UserID=@UserID))
)
GO


IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[dbo].[ufnKeyBindings]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[ufnKeyBindings]
GO

Create Function [dbo].[ufnKeyBindings]
	(
		@UserID int
	)
Returns Table
As
Return
(	
	Select UserGroupID,UserID,KeyGesture,[WriteText]
		From [dbo].[KeyBindings]
		Where UserID=@UserID
	Union
	Select UserGroupID,UserID,KeyGesture,[WriteText]
		From [dbo].[KeyBindings]
		Where UserID=0 and UserGroupID=(Select UserGroupID From [dbo].[Users] Where UserID=@UserID)
			and KeyGesture Not In (Select KeyGesture From [dbo].[KeyBindings] Where UserID=@UserID)
	Union
	Select UserGroupID,UserID,KeyGesture,[WriteText]
		From [dbo].[KeyBindings]
		Where UserID=0 and UserGroupID=0
			and KeyGesture Not In (Select KeyGesture From [dbo].[KeyBindings] Where UserID=@UserID)
			and KeyGesture Not In (Select KeyGesture From [dbo].[KeyBindings]	Where UserID=0 
				and UserGroupID=(Select UserGroupID From [dbo].[Users] Where UserID=@UserID)
				and KeyGesture Not In (Select KeyGesture From [dbo].[KeyBindings] Where UserID=@UserID))
)
GO



Create Procedure [dbo].[uspGetMenuFly]
	(@UserName Char(20))
As
Begin
	Declare @Active bit,@UserID int,@UserGroupID tinyint,@UserLevelID tinyint
	Select @Active=Active,@UserID=UserID,
		@UserGroupID=UserGroupID,@UserLevelID=UserLevelID 
		From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Declare @DefaultActive bit=
		case when @UserGroupID=1 and @UserLevelID=1 then 1 else 0 end,
			@DefaultLevel tinyint=
		case when @UserGroupID=1 and @UserLevelID=1 then 1 else 5 end
	If @Active=1
		Select a.MenuID,a.PadOrdNum,a.PadName,a.OrdNum,a.SubMenu,a.Header,
			a.AssemblyName,a.ParentControl,a.UserControl,a.Icon,a.Parameter,
			IsEnabled=case when a.MenuID=0 then 1 else isnull(b.IsEnabled,@DefaultActive) end,
			UserLevelID=case when a.MenuID=0 then @UserLevelID else isnull(b.UserLevelID,@DefaultLevel) end,
			TemplateID=isnull(b.TemplateID,0),
			IsEnabledQ=isnull(b.IsEnabledQ,@DefaultActive),
			IsEnabledR=isnull(b.IsEnabledR,@DefaultActive),
			IsEnabledI=isnull(b.IsEnabledI,@DefaultActive),
			IsEnabledU=isnull(b.IsEnabledU,@DefaultActive),
			IsEnabledD=isnull(b.IsEnabledD,@DefaultActive),
			IsEnabledS=isnull(b.IsEnabledS,@DefaultActive),
			Attachments=case when (Select COUNT(MenuID) From [dbo].[FileTypesMenu] Where MenuID=a.MenuID)>0 then 1 else 0 end
			From [dbo].[vPadMenu] a
			Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID 
				and b.UserID=@UserID
			Left Outer Join [dbo].[vPadPermissions] c On a.PadID=c.PadID
				and c.UserID=@UserID
			Where ((b.UserID=@UserID and b.IsVisible=1) or (@UserGroupID=1 and @UserLevelID=1))
				OR (a.MenuID=0 and c.PadID is not null)
End
GO

Create Procedure [dbo].[uspGetMenuTop]
	(@UserName Char(20))
As
Begin
	Declare @Active bit,@UserID int,@UserGroupID tinyint,@UserLevelID tinyint
	Select @Active=Active,@UserID=UserID,
		@UserGroupID=UserGroupID,@UserLevelID=UserLevelID 
		From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Declare @DefaultActive bit=
		case when @UserGroupID=1 and @UserLevelID=1 then 1 else 0 end,
			@DefaultLevel tinyint=
		case when @UserGroupID=1 and @UserLevelID=1 then 1 else 5 end
	If @Active=1
		Select a.MenuID,a.SubMenu,a.Header,d.OrdNum,PadName=isnull(e.Name,''),
			a.AssemblyName,a.ParentControl,a.UserControl,a.Icon,a.Parameter,
			IsEnabled=isnull(b.IsEnabled,@DefaultActive),
			UserLevelID=isnull(b.UserLevelID,@DefaultLevel),
			TemplateID=isnull(b.TemplateID,0),
			IsEnabledQ=isnull(b.IsEnabledQ,@DefaultActive),
			IsEnabledR=isnull(b.IsEnabledR,@DefaultActive),
			IsEnabledI=isnull(b.IsEnabledI,@DefaultActive),
			IsEnabledU=isnull(b.IsEnabledU,@DefaultActive),
			IsEnabledD=isnull(b.IsEnabledD,@DefaultActive),
			IsEnabledS=isnull(b.IsEnabledS,@DefaultActive),
			Attachments=case when (Select COUNT(MenuID) From [dbo].[FileTypesMenu] Where MenuID=a.MenuID)>0 then 1 else 0 end,
			IsOpen=isnull(d.IsOpen,0)
			From [dbo].[Menu] a
			Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID 
				and b.UserID=@UserID
			Left Outer Join [dbo].[ufnMenuUsers](@UserID) d On a.MenuID=d.MenuID
			Left Outer Join [dbo].[PadMenu] e On a.PadID=e.PadID
			Where d.MenuID is not null 
				and b.IsVisible=1
				and d.OrdNum is not null
End
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetKeyBindings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetKeyBindings]
GO
Create Procedure [dbo].[uspGetKeyBindings]
	(@UserName Char(20))
As
Begin
	Declare @UserID int
	Select @UserID=UserID From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Select UserID,KeyGesture,[WriteText]
		From [dbo].[ufnKeyBindings](@UserID) 
End
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetFileTypesMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetFileTypesMenu]
GO

Create Procedure [dbo].[uspGetFileTypesMenu]
	(@UserName Char(20))
As
Begin
	Declare @UserID int,@UserGroupID tinyint,@UserLevelID tinyint
	Select @UserID=UserID,@UserGroupID=UserGroupID,
		@UserLevelID=UserLevelID From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Select a.MenuID,y.FileTypeID,z.Name
		From [dbo].[vPadMenu] a
		Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID 
			and b.UserID=@UserID
		Left Outer Join [dbo].[vPadPermissions] c On a.PadID=c.PadID
			and c.UserID=@UserID
		Left Outer Join [dbo].[FileTypesMenu] y On a.MenuID=y.MenuID
		Left Outer Join [dbo].[FileTypes] z On y.FileTypeID=z.FileTypeID
		Where (((b.UserID=@UserID and b.IsVisible=1)
			or (@UserGroupID=1 and @UserLevelID=1))
		    or (a.MenuID=0 and c.PadID is not null)) and y.MenuID Is Not Null
End
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetProcess]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetProcFolder]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetProcFolder]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetProcess]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetProcFolder]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetProcFolder]
GO


Create Procedure [dbo].[uspGetProcFolder]
	(@ProcName varchar(100),@RetVal varchar(100) output)
As
Begin
	Select @RetVal=Folder
		From [dbo].[Process]
		Where upper(rtrim(Name))=upper(rtrim(@ProcName))
	If @RetVal is null Set @RetVal=''
End	
GO

Create Procedure [dbo].[uspGetProcess]
As
Begin
	Select ProcID,Name,Folder
		From [dbo].[Process]
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetTemplate]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetTemplate]
GO

Create Procedure [dbo].[uspGetTemplate]
	(@TemplateID int)
As
Begin
	Select a.TemplateID,b.PageNo,b.OrdNum,b.Field,b.Label,b.AssemblyName,
		b.ClassName,b.StyleName,b.CntAddRow,b.CntIsGridQuery,
		b.CntIsRequired,b.CntTipNote,b.CntIsReadOnly,
		b.CntVerticalOrientation,b.LblAlignment,b.LblBackGround,
		b.LblFontSize,b.LblFontStyle,b.LblForeGround,b.LblWidth,
		b.ValBinding,b.ValFontSize,b.ValWidth,
		b.TxtAlignment,b.TxtCharacterCasing,b.TxtDataType,b.TxtMask,
		b.TxtMaxLength,b.TxtStringFormatDisabled,b.TxtStringFormatEnabled,
		b.TxtValidationRule
		From [dbo].[Templates] a
		Left Outer Join [dbo].[TemplateDetails] b On a.TemplateID=b.TemplateID
		Where a.TemplateID=@TemplateID and Active=1
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetThemesApp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetThemesApp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetThemeByUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetThemeByUser]
GO

Create Procedure [dbo].[uspGetThemesApp]
As
Begin
	Select ThemeID,Name,Skin,Active
		From [dbo].[Themes] 
End	
GO

Create Procedure [dbo].[uspGetThemeByUser] 
	(
		@UserName Char(20),
		@RetVal VarChar(40) OutPut
	)
With Encryption
As
Begin
	Set Xact_Abort,  NoCount On
	Declare @ThemeID int,@Skin varchar(20),
		@Resolution varchar(15),@FormZoom int
	Select @ThemeID=ThemeID,@Resolution=Resolution,@FormZoom=FormZoom
		From [dbo].[Users] Where rtrim(UserName)=rtrim(@UserName)
	Select @Skin=Skin From [dbo].[Themes] Where ThemeID=@ThemeID
	Set @RetVal=isnull(@Skin,'')+'*'+
		isnull(@Resolution,'')+'*'+
		Convert(char(3),isnull(@FormZoom,0))
End
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdFilesVar]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdFilesVar]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetFilesVar]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetFilesVar]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetFiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetFiles]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdFiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdFiles]
GO	

Create Procedure [dbo].[uspGetFiles]
	(@MenuID int, @ParentID int, @UserLog varchar(20))
As
Begin
	Begin Try
		Select a.FileID,a.Name,a.Extension,
			a.FileTypeID,FileTypeName=isnull(b.Name,''),
			a.DataBinary,a.MenuID,a.ParentID,a.CreUser,a.CreDate
			From [dbo].[Files] a
			Left Outer Join [dbo].[FileTypes] b On a.FileTypeID=b.FileTypeID
			Where a.MenuID=@MenuID and a.ParentID=@ParentID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

CREATE Procedure [dbo].[uspUpdFiles]
(
	@FileID int,@Name varchar(100),@Extension varchar(10),
	@DataBinary varbinary(max),@MenuID int,@FileTypeID int,
	@ParentID int,@FlagDelete bit,@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Declare @ParentSchema varchar(3),@ParentTable varchar(20)
			Select @ParentSchema=ParentSchema,@ParentTable=ParentTable
				From [dbo].[FileTablesMenu] Where MenuID=@MenuID
			Delete From [dbo].[Files]
				Where FileID=@FileID and @FlagDelete=1
			If @FileID=0 and @FlagDelete=0
				Insert Into [dbo].[Files]
					(Name,Extension,ParentID,ParentSchema,ParentTable,
						FileTypeID,DataBinary,MenuID,CreUser)
						Values (@Name,@Extension,@ParentID,
							isnull(@ParentSchema,''),
							isnull(@ParentTable,''),
							@FileTypeID,@DataBinary,@MenuID,@UserLog)
			Set @Flag=@@Rowcount
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspGetFilesVar]
	(@MenuID int, @ParentIDList varchar(max),
		@UserLog varchar(20))
As
Begin
	Begin Try
		If @ParentIDList Is Null
			Select a.FileID,a.Name,a.Extension,
				a.FileTypeID,FileTypeName=isnull(b.Name,''),
				a.DataBinary,a.MenuID,a.ParentID,a.CreUser,a.CreDate
				From [dbo].[Files] a
				Left Outer Join [dbo].[FileTypes] b On a.FileTypeID=b.FileTypeID
				Left Outer Join dbo.ufnSplitList(@ParentIDList) z ON a.ParentID = z.Value
				Where a.MenuID=@MenuID and z.Value Is Not Null
		Else
			Select a.FileID,a.Name,a.Extension,
				a.FileTypeID,FileTypeName=isnull(b.Name,''),
				a.DataBinary,a.MenuID,a.ParentID,a.CreUser,a.CreDate
				From [dbo].[Files] a
				Left Outer Join [dbo].[FileTypes] b On a.FileTypeID=b.FileTypeID
				Where a.MenuID=@MenuID
		End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

CREATE Procedure [dbo].[uspUpdFilesVar]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [dbo].[Files]
				Where FileID In (Select FileID 
					From OpenXml (@iDoc,@XmlPath,2) 
					With (FileID int, FlagDelete bit)
					Where FlagDelete=1)
			Insert Into [dbo].[Files]
				(Name,Extension,ParentID,ParentSchema,ParentTable,
					FileTypeID,DataBinary,MenuID,CreUser)
				Select x.Name,x.Extension,x.ParentID,y.ParentSchema,
					y.ParentTable,x.FileTypeID,
					x.DataBinary,x.MenuID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (FileID int,Name varchar(100),Extension varchar(100),
						DataBinary varbinary(max),MenuID int,
						ParentID int,FileTypeID int,FlagDelete bit) x
					Left Outer Join [dbo].[FileTablesMenu] y 
						On x.MenuID=y.MenuID
					Where x.FileID=0 and x.FlagDelete=0
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO




IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetFileTypesMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetFileTypesMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetKeyBindings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetKeyBindings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetMenuFly]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetMenuFly]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetMenuTop]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetMenuTop]
GO	

Create Procedure [dbo].[uspGetMenuFly]
	(@UserName Char(20))
As
Begin
	Declare @Active bit,@UserID int,@OpenMenu bit,@UserGroupID tinyint
	Select @Active=Active,@UserID=UserID,@OpenMenu=OpenMenu,
		@UserGroupID=UserGroupID
		From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Declare @DefaultActive bit=
		case when @UserGroupID=1 then 1 else 0 end,
			@DefaultLevel tinyint=
		case when @UserGroupID=1 then 1 else 3 end
	If @Active=1
		Select OpenMenu=@OpenMenu,a.MenuID,a.PadOrdNum,a.PadName,a.OrdNum,a.SubMenu,a.Header,
			a.AssemblyName,a.ParentControl,a.UserControl,a.Icon,a.Parameter,
			IsEnabled=case when a.MenuID=0 then 1 else isnull(b.IsEnabled,@DefaultActive) end,
			UserLevelID=isnull(b.UserLevelID,@DefaultLevel),
			TemplateID=isnull(b.TemplateID,0),
			IsEnabledQ=isnull(b.IsEnabledQ,@DefaultActive),
			IsEnabledR=isnull(b.IsEnabledR,@DefaultActive),
			IsEnabledI=isnull(b.IsEnabledI,@DefaultActive),
			IsEnabledU=isnull(b.IsEnabledU,@DefaultActive),
			IsEnabledD=isnull(b.IsEnabledD,@DefaultActive),
			IsEnabledS=isnull(b.IsEnabledS,@DefaultActive),
			Attachments=case when (Select COUNT(MenuID) From [dbo].[FileTypesMenu] Where MenuID=a.MenuID)>0 then 1 else 0 end
			From [dbo].[vPadMenu] a
			Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID 
				and b.UserID=@UserID
			Left Outer Join [dbo].[vPadPermissions] c On a.PadID=c.PadID
				and c.UserID=@UserID
			Where ((b.UserID=@UserID and b.IsVisible=1) or @UserGroupID=1)
				OR (a.MenuID=0 and c.PadID is not null)
End
GO

Create Procedure [dbo].[uspGetMenuTop]
	(@UserName Char(20))
As
Begin
	Declare @Active bit,@UserID int,@UserGroupID tinyint
	Select @Active=Active,@UserID=UserID,@UserGroupID=UserGroupID
		From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Declare @DefaultActive bit=
		case when @UserGroupID=1 then 1 else 0 end,
			@DefaultLevel tinyint=
		case when @UserGroupID=1 then 1 else 3 end
	If @Active=1
		Select a.MenuID,a.SubMenu,a.Header,d.OrdNum,PadName=isnull(e.Name,''),
			a.AssemblyName,a.ParentControl,a.UserControl,a.Icon,a.Parameter,
			IsEnabled=isnull(b.IsEnabled,@DefaultActive),
			UserLevelID=isnull(b.UserLevelID,@DefaultLevel),
			TemplateID=isnull(b.TemplateID,0),
			IsEnabledQ=isnull(b.IsEnabledQ,@DefaultActive),
			IsEnabledR=isnull(b.IsEnabledR,@DefaultActive),
			IsEnabledI=isnull(b.IsEnabledI,@DefaultActive),
			IsEnabledU=isnull(b.IsEnabledU,@DefaultActive),
			IsEnabledD=isnull(b.IsEnabledD,@DefaultActive),
			IsEnabledS=isnull(b.IsEnabledS,@DefaultActive),
			Attachments=case when (Select COUNT(MenuID) From [dbo].[FileTypesMenu] Where MenuID=a.MenuID)>0 then 1 else 0 end,
			IsOpen=isnull(d.IsOpen,0)
			From [dbo].[Menu] a
			Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID 
				and b.UserID=@UserID
			Left Outer Join [dbo].[ufnMenuUsers](@UserID) d On a.MenuID=d.MenuID
			Left Outer Join [dbo].[PadMenu] e On a.PadID=e.PadID
			Where d.MenuID is not null 
				and b.IsVisible=1
				and d.OrdNum is not null
End
GO

Create Procedure [dbo].[uspGetKeyBindings]
	(@UserName Char(20))
As
Begin
	Declare @UserID int
	Select @UserID=UserID From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Select UserID,KeyGesture,[WriteText]
		From [dbo].[ufnKeyBindings](@UserID) 
End
GO

Create Procedure [dbo].[uspGetFileTypesMenu]
	(@UserName Char(20))
As
Begin
	Declare @UserID int,@UserGroupID tinyint
	Select @UserID=UserID,@UserGroupID=UserGroupID
		From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Select a.MenuID,y.FileTypeID,z.Name
		From [dbo].[vPadMenu] a
		Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID 
			and b.UserID=@UserID
		Left Outer Join [dbo].[vPadPermissions] c On a.PadID=c.PadID
			and c.UserID=@UserID
		Left Outer Join [dbo].[FileTypesMenu] y On a.MenuID=y.MenuID
		Left Outer Join [dbo].[FileTypes] z On y.FileTypeID=z.FileTypeID
		Where (((b.UserID=@UserID and b.IsVisible=1) or @UserGroupID=1)
		    or (a.MenuID=0 and c.PadID is not null)) and y.MenuID Is Not Null
End
GO
