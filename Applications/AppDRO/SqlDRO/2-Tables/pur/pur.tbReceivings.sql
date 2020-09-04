IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purReceivings_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purReceivings]'))
	DROP INDEX [IX_purReceivings_ID_PERIOD_COLUMNS] ON [his].[purReceivings]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purReceivingsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purReceivingsDetail]'))
	DROP INDEX [IX_purReceivingsDetail_ID_PERIOD_COLUMNS] ON [his].[purReceivingsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ReceivingsDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[ReceivingsDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Receivings' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Receivings] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purReceivingsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purReceivingsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purReceivings' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purReceivings]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ReceivingsDetail' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[ReceivingsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Receivings' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Receivings]
GO

CREATE TABLE [pur].[Receivings](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('IC'),
	[RemLet] [gen].[DocLet] NOT NULL,
	[RemPto] [gen].[DocPto] NOT NULL,
	[RemNum] [gen].[DocNum] NOT NULL,
	[InvLet] [gen].[DocLet] NOT NULL,
	[InvPto] [gen].[DocPto] NOT NULL,
	[InvNum] [gen].[DocNum] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[SuppPayID] [pur].[SupplierID] NOT NULL,	
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[Priority] [tinyint] NOT NULL DEFAULT(3),
	[CarrierID] [log].[CarrierID] NOT NULL,
	[LogAgentID] [pur].[SupplierID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL default(2),
	[DocCauseID] [gen].[StdCauseID],
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.Receivings] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Receivings] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Receivings] ADD CONSTRAINT [DF_Receivings_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [pur].[ReceivingsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[QtyRem] [int] NOT NULL,
	[QtyIng] [int] NOT NULL,
	[QtyDev] [int] NOT NULL default(0),
	[QtySer] [int] NOT NULL default(0),
	[QtySnt] [int] NOT NULL default(0),
	[Controlled] [bit] NOT NULL default(0),
	[Retained] [bit] NOT NULL default(0),
	[Serialized] [bit] NOT NULL default(0),
	[Labelled] [bit] NOT NULL default(0),
	[SNTInf] [bit] NOT NULL default(0),
	[ConUser] [dbo].[UserName] NOT NULL,
	[ConDate] [datetime] NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.ReceivingsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [BatchID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.ReceivingsDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[ReceivingsDetail] ADD CONSTRAINT [DF_ReceivingsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


--HISTORY
ALTER TABLE [pur].[Receivings]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Receivings]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purReceivings))   
GO

CREATE NONCLUSTERED INDEX IX_purReceivings_ID_PERIOD_COLUMNS   
   ON his.purReceivings (ValidFrom, ValidTo, DocID);   
GO

ALTER TABLE [pur].[ReceivingsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[ReceivingsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purReceivingsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purReceivingsDetail_ID_PERIOD_COLUMNS   
   ON his.purReceivingsDetail (ValidFrom, ValidTo, DocID, ProductID, BatchID);   
GO
