IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purLabPriceList_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purLabPriceList]'))
	DROP INDEX [IX_purLabPriceList_ID_PERIOD_COLUMNS] ON [his].[purLabPriceList]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purLabPriceListCols_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purLabPriceListCols]'))
	DROP INDEX [IX_purLabPriceListCols_ID_PERIOD_COLUMNS] ON [his].[purLabPriceListCols]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purLabPriceListColumns_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purLabPriceListColumns]'))
	DROP INDEX [IX_purLabPriceListColumns_ID_PERIOD_COLUMNS] ON [his].[purLabPriceListColumns]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabPriceListColumns' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[LabPriceListColumns] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[LabPriceListColumns]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabPriceListCols' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[LabPriceListCols] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[LabPriceListCols]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabPriceList' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[LabPriceList] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[LabPriceList]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purLabPriceListColumns' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purLabPriceListColumns]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purLabPriceListCols' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purLabPriceListCols]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purLabPriceList' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purLabPriceList]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabPriceListColumns' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[LabPriceListColumns]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabPriceList' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[LabPriceList]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabPriceListCols' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[LabPriceListCols]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabListTypes' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[LabListTypes]
GO

CREATE TABLE [pur].[LabListTypes](
	[LTypeID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.LabListTypes] PRIMARY KEY CLUSTERED 
	([LTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.LabListTypes] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[LabListTypes] ADD CONSTRAINT [DF_PLabListTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [pur].[LabPriceListCols](
	[ColID] [tinyint] NOT NULL,
	[Name] [varchar](20) NOT NULL,
	[Descrip] [varchar](50) NOT NULL,
	[ColWid] [int] NOT NULL,
	[ColOrd] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.LabPriceListCols] PRIMARY KEY CLUSTERED 
	([ColID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.LabPriceListCols] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[LabPriceListCols] ADD CONSTRAINT [DF_PLabPriceListCols_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[LabPriceListCols]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[LabPriceListCols]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purLabPriceListCols))   
GO

CREATE NONCLUSTERED INDEX IX_purLabPriceListCols_ID_PERIOD_COLUMNS   
   ON his.purLabPriceListCols (ValidFrom, ValidTo, ColID);   
GO

CREATE TABLE [pur].[LabPriceList](
	[LListID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[PListID] [int] NOT NULL,
	[LTypeID] [tinyint] NOT NULL,
	[Active] [dbo].[Active],
	[ProcFile] [dbo].[Active],
	[Formula] [varchar](250) Default(''),
	[Note] [gen].[Note],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.LabPriceList] PRIMARY KEY CLUSTERED 
	([LListID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pur.LabPriceList] UNIQUE NONCLUSTERED 
(	[LaboratoryID] ASC, [Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.LabPriceList] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[LabPriceList] ADD CONSTRAINT [DF_PLabPriceList_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[LabPriceList]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[LabPriceList]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purLabPriceList))   
GO

CREATE NONCLUSTERED INDEX IX_purLabPriceList_ID_PERIOD_COLUMNS   
   ON his.purLabPriceList (ValidFrom, ValidTo, LListID);   
GO

CREATE TABLE [pur].[LabPriceListColumns](
	[LListID] [int] NOT NULL,
	[ColID] [tinyint] NOT NULL,
	[ColNro] [tinyint] NOT NULL Default(0),
	[ColOrd] [tinyint] NOT NULL Default(0),
	[LabName] [varchar](50) NOT NULL Default(''),
	[Note] [gen].[Note],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.LabPriceListColumns] PRIMARY KEY CLUSTERED 
	([LListID] ASC,[ColID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.LabPriceListColumns] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[LabPriceListColumns] ADD CONSTRAINT [DF_PLabPriceListColumns_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[LabPriceListColumns]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[LabPriceListColumns]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purLabPriceListColumns))   
GO

CREATE NONCLUSTERED INDEX IX_purLabPriceListColumns_ID_PERIOD_COLUMNS   
   ON his.purLabPriceListColumns (ValidFrom, ValidTo, LListID, ColID);   
GO


Create Or Alter Trigger [pur].[fiLabPriceList] On [pur].[LabPriceList] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[LabPriceListColumns] 
			(LListID,ColID)
			Select a.LListID,b.ColID
				From Inserted a
				Left Outer Join [pur].[LabPriceListCols] b On b.ColID<>0
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [pur].[fdLabPriceList] On [pur].[LabPriceList] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[LabPriceListColumns] Where LListID In 
			(Select LListID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

