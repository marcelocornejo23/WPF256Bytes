IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDevolutions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDevolutions]'))
	DROP INDEX [IX_purDevolutions_ID_PERIOD_COLUMNS] ON [his].[purDevolutions]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDevolutionsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDevolutionsDetail]'))
	DROP INDEX [IX_purDevolutionsDetail_ID_PERIOD_COLUMNS] ON [his].[purDevolutionsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevolutionsDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DevolutionsDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Devolutions' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Devolutions] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevolutionsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevolutionsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevolutions' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevolutions]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevolutionsDetail' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[DevolutionsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Devolutions' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Devolutions]
GO

CREATE TABLE [pur].[Devolutions](
	[DocID] [gen].[DocID] IDENTITY(1,1) NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('DC'),
	[DocLet] [gen].[DocLet] NOT NULL default('R'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL default(11),
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[AgentID] [snt].[AgentID] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(2),
	[SignDispatchNotes] [bit] NOT NULL DEFAULT(0),
	[DeliveryPayment] [bit] NOT NULL DEFAULT(0),
	[Priority] [tinyint] NOT NULL,
	[NotDispatch] [bit] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[LargeVolumes] [bit] NOT NULL,
	[FixCarrier] [bit] NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[PackID] [log].[PackID] NOT NULL DEFAULT(0),
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[ShipDate] [datetime] NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.Devolutions] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Devolutions] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Devolutions] ADD CONSTRAINT [DF_Devolutions_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [pur].[DevolutionsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[CostID] [pur].[CostID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[OrdID] [gen].[DocID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.DevolutionsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [WarehID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.DevolutionsDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[DevolutionsDetail] ADD CONSTRAINT [DF_DevolutionsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

--HISTORY
ALTER TABLE [pur].[Devolutions]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Devolutions]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDevolutions))   
GO

CREATE NONCLUSTERED INDEX IX_purDevolutions_ID_PERIOD_COLUMNS   
   ON his.purDevolutions (ValidFrom, ValidTo, DocID);   
GO

ALTER TABLE [pur].[DevolutionsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[DevolutionsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDevolutionsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purDevolutionsDetail_ID_PERIOD_COLUMNS   
   ON his.purDevolutionsDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WarehID, SerialID);   
GO
