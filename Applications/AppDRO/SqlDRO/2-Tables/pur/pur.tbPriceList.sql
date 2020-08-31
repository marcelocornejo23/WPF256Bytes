IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purPriceList_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purPriceList]'))
	DROP INDEX [IX_purPriceList_ID_PERIOD_COLUMNS] ON [his].[purPriceList]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purPriceListCols_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purPriceListCols]'))
	DROP INDEX [IX_purPriceListCols_ID_PERIOD_COLUMNS] ON [his].[purPriceListCols]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purPriceListColumns_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purPriceListColumns]'))
	DROP INDEX [IX_purPriceListColumns_ID_PERIOD_COLUMNS] ON [his].[purPriceListColumns]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PriceListColumns' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[PriceListColumns] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[PriceListColumns]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PriceListCols' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[PriceListCols] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[PriceListCols]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PriceList' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[PriceList] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[PriceList]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purPriceListColumns' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purPriceListColumns]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purPriceListCols' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purPriceListCols]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purPriceList' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purPriceList]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PriceListColumns' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[PriceListColumns]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PriceList' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[PriceList]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PriceListCols' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[PriceListCols]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ListTypes' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[ListTypes]
GO

CREATE TABLE [pur].[ListTypes](
	[LTypeID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.ListTypes] PRIMARY KEY CLUSTERED 
	([LTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.ListTypes] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[ListTypes] ADD CONSTRAINT [DF_PListTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [pur].[PriceListCols](
	[ColID] [tinyint] NOT NULL,
	[Name] [varchar](20) NOT NULL,
	[Descrip] [varchar](50) NOT NULL,
	[ColWid] [int] NOT NULL,
	[ColOrd] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.PriceListCols] PRIMARY KEY CLUSTERED 
	([ColID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.PriceListCols] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[PriceListCols] ADD CONSTRAINT [DF_PPriceListCols_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[PriceListCols]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[PriceListCols]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purPriceListCols))   
GO

CREATE NONCLUSTERED INDEX IX_purPriceListCols_ID_PERIOD_COLUMNS   
   ON his.purPriceListCols (ValidFrom, ValidTo, ColID);   
GO

CREATE TABLE [pur].[PriceList](
	[PListID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[CostID] [tinyint] NOT NULL,
	[LTypeID] [tinyint] NOT NULL,
	[Active] [dbo].[Active],
	[ProcFile] [dbo].[Active],
	[Formula] [varchar](250) Default(''),
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.PriceList] PRIMARY KEY CLUSTERED 
	([PListID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pur.PriceList] UNIQUE NONCLUSTERED 
(	[LaboratoryID] ASC, [Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.PriceList] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[PriceList] ADD CONSTRAINT [DF_PPriceList_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[PriceList]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[PriceList]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purPriceList))   
GO

CREATE NONCLUSTERED INDEX IX_purPriceList_ID_PERIOD_COLUMNS   
   ON his.purPriceList (ValidFrom, ValidTo, PListID);   
GO

CREATE TABLE [pur].[PriceListColumns](
	[PListID] [int] NOT NULL,
	[ColID] [tinyint] NOT NULL,
	[ColNro] [tinyint] NOT NULL Default(0),
	[ColOrd] [tinyint] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.PriceListColumns] PRIMARY KEY CLUSTERED 
	([PListID] ASC,[ColID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.PriceListColumns] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[PriceListColumns] ADD CONSTRAINT [DF_PPriceListColumns_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[PriceListColumns]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[PriceListColumns]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purPriceListColumns))   
GO

CREATE NONCLUSTERED INDEX IX_purPriceListColumns_ID_PERIOD_COLUMNS   
   ON his.purPriceListColumns (ValidFrom, ValidTo, PListID, ColID);   
GO


Create Or Alter Trigger [pur].[fiPriceList] On [pur].[PriceList] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[PriceListColumns] 
			(PListID,ColID)
			Select a.PListID,b.ColID
				From Inserted a
				Left Outer Join [pur].[PriceListCols] b On b.ColID<>0
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [pur].[fdPriceList] On [pur].[PriceList] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[PriceListColumns] Where PListID In 
			(Select PListID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

