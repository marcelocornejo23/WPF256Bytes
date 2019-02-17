IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsNeg_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsNeg]'))
	DROP INDEX [IX_stoAdjustmentsNeg_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsNegDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsNegDetail]'))
	DROP INDEX [IX_stoAdjustmentsNegDetail_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsNegDetail]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsNegCancel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsNegCancel]'))
	DROP INDEX [IX_stoAdjustmentsNegCancel_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsNegCancel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNegCancel' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsNegCancel] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[AdjustmentsNegCancel]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNegDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsNegDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[AdjustmentsNegDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNeg' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsNeg] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[AdjustmentsNeg]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsNegDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsNegDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsNeg' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsNeg]
GO

CREATE TABLE [sto].[AdjustmentsNeg](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('AN'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL default(13),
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
 CONSTRAINT [PK_sto.AdjustmentsNeg] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsNeg] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[AdjustmentsNeg] ADD CONSTRAINT [DF_AdjustmentsNeg_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[AdjustmentsNeg]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsNeg]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsNeg))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsNeg_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsNeg (ValidFrom, ValidTo, DocID);   
GO 

CREATE TABLE [sto].[AdjustmentsNegDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[QtyNeg] [int] NOT NULL,
	[QtyPos] [int] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.AdjustmentsNegDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [WareHID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsNegDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[AdjustmentsNegDetail] ADD CONSTRAINT [DF_AdjustmentsNegDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[AdjustmentsNegDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsNegDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsNegDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsNegDetail_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsNegDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WareHID, SerialID);   
GO 

CREATE TABLE [sto].[AdjustmentsNegCancel](
	[OrdID] [gen].[DocID] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.AdjustmentsNegCancel] PRIMARY KEY CLUSTERED 
	([OrdID] ASC, [Doc] ASC, [DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsNegCancel] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[AdjustmentsNegCancel] ADD CONSTRAINT [DF_AdjustmentsNegCancel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[AdjustmentsNegCancel]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsNegCancel]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsNegCancel))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsNegCancel_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsNegCancel (ValidFrom, ValidTo, OrdID, Doc, DocID, PackID, ProductID, BatchID, SerialID);   
GO 

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsPos_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsPos]'))
	DROP INDEX [IX_stoAdjustmentsPos_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsPos]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsPosDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsPosDetail]'))
	DROP INDEX [IX_stoAdjustmentsPosDetail_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsPosDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsPosDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsPosDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[AdjustmentsPosDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsPos' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsPos] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[AdjustmentsPos]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsPosDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsPosDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsPos' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsPos]
GO

CREATE TABLE [sto].[AdjustmentsPos](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('AP'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL default(7),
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
 CONSTRAINT [PK_sto.AdjustmentsPos] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsPos] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[AdjustmentsPos] ADD CONSTRAINT [DF_AdjustmentsPos_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[AdjustmentsPos]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsPos]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsPos))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsPos_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsPos (ValidFrom, ValidTo, DocID);   
GO 

CREATE TABLE [sto].[AdjustmentsPosDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.AdjustmentsPosDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [WareHID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsPosDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[AdjustmentsPosDetail] ADD CONSTRAINT [DF_AdjustmentsPosDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[AdjustmentsPosDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsPosDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsPosDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsPosDetail_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsPosDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WareHID, SerialID);   
GO 

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoDesOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoDesOrders]'))
	DROP INDEX [IX_stoDesOrders_ID_PERIOD_COLUMNS] ON [his].[stoDesOrders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoDesOrdersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoDesOrdersDetail]'))
	DROP INDEX [IX_stoDesOrdersDetail_ID_PERIOD_COLUMNS] ON [his].[stoDesOrdersDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DesOrdersDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[DesOrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[DesOrdersDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DesOrders' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[DesOrders] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[DesOrders]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDesOrdersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDesOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDesOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDesOrders]
GO

CREATE TABLE [sto].[DesOrders](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('OT'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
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
 CONSTRAINT [PK_sto.DesOrders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.DesOrders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[DesOrders] ADD CONSTRAINT [DF_DesOrders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[DesOrders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[DesOrders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoDesOrders))   
GO

CREATE NONCLUSTERED INDEX IX_stoDesOrders_ID_PERIOD_COLUMNS   
   ON his.stoDesOrders (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sto].[DesOrdersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[OrdID] [gen].[DocID] NOT NULL default(0),
	[Item] [int] NOT NULL default(0),
	[QtyRet] [int] NOT NULL,
	[QtyDes] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.DesOrdersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [WareHID] ASC, [SerialID] ASC, [OrdID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.DesOrdersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[DesOrdersDetail] ADD CONSTRAINT [DF_DesOrdersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[DesOrdersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[DesOrdersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoDesOrdersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoDesOrdersDetail_ID_PERIOD_COLUMNS   
   ON his.stoDesOrdersDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WareHID, SerialID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoDestructions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoDestructions]'))
	DROP INDEX [IX_stoDestructions_ID_PERIOD_COLUMNS] ON [his].[stoDestructions]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoDestructionsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoDestructionsDetail]'))
	DROP INDEX [IX_stoDestructionsDetail_ID_PERIOD_COLUMNS] ON [his].[stoDestructionsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DestructionsDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[DestructionsDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[DestructionsDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Destructions' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Destructions] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Destructions]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDestructionsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDestructionsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDestructions' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDestructions]
GO

CREATE TABLE [sto].[Destructions](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('DE'),
	[DocLet] [gen].[DocLet] NOT NULL default('R'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[LogAgentID] [pur].[SupplierID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(3),
	[SignDispatchNotes] [bit] NOT NULL DEFAULT(0),
	[DeliveryPayment] [bit] NOT NULL DEFAULT(0),
	[Priority] [tinyint] NOT NULL,
	[NotDispatch] [bit] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[LargeVolume] [bit] NOT NULL,
	[FixCarrier] [bit] NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[PackID] [log].[PackID] NOT NULL DEFAULT(0),
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[ShipDate] [datetime] NULL,
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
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
 CONSTRAINT [PK_sto.Destructions] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Destructions] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Destructions] ADD CONSTRAINT [DF_Destructions_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Destructions]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Destructions]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoDestructions))   
GO

CREATE NONCLUSTERED INDEX IX_stoDestructions_ID_PERIOD_COLUMNS   
   ON his.stoDestructions (ValidFrom, ValidTo, DocID);   
GO 

CREATE TABLE [sto].[DestructionsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[OrdID] [gen].[DocID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.DestructionsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [WareHID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.DestructionsDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[DestructionsDetail] ADD CONSTRAINT [DF_DestructionsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[DestructionsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[DestructionsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoDestructionsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoDestructionsDetail_ID_PERIOD_COLUMNS   
   ON his.stoDestructionsDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WareHID, SerialID);   
GO 

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoInventories_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoInventories]'))
	DROP INDEX [IX_stoInventories_ID_PERIOD_COLUMNS] ON [his].[stoInventories]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoInventoriesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoInventoriesDetail]'))
	DROP INDEX [IX_stoInventoriesDetail_ID_PERIOD_COLUMNS] ON [his].[stoInventoriesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InventoriesDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[InventoriesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[InventoriesDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Inventories' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Inventories] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Inventories]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoInventoriesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoInventoriesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoInventories' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoInventories]
GO

CREATE TABLE [sto].[Inventories](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('IN'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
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
 CONSTRAINT [PK_sto.Inventories] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Inventories] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Inventories] ADD CONSTRAINT [DF_Inventories_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Inventories]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Inventories]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoInventories))   
GO

CREATE NONCLUSTERED INDEX IX_stoInventories_ID_PERIOD_COLUMNS   
   ON his.stoInventories (ValidFrom, ValidTo, DocID);   
GO 

CREATE TABLE [sto].[InventoriesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[QtyInv] [int] NOT NULL,
	[QtySer] [int] NOT NULL,
	[QtySnt] [int] NOT NULL default(0),
	[Controlled] [bit] NOT NULL default(0),
	[Retained] [bit] NOT NULL default(0),
	[Serialized] [bit] NOT NULL default(0),
	[Labelled] [bit] NOT NULL default(0),
	[SNTInf] [bit] NOT NULL default(0),
	[ConUser] [dbo].[UserName] NOT NULL,
	[ConDate] [datetime] NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.InventoriesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [BatchID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.InventoriesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[InventoriesDetail] ADD CONSTRAINT [DF_InventoriesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[InventoriesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[InventoriesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoInventoriesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoInventoriesDetail_ID_PERIOD_COLUMNS   
   ON his.stoInventoriesDetail (ValidFrom, ValidTo, DocID, ProductID, BatchID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoLosses_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoLosses]'))
	DROP INDEX [IX_stoLosses_ID_PERIOD_COLUMNS] ON [his].[stoLosses]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoLossesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoLossesDetail]'))
	DROP INDEX [IX_stoLossesDetail_ID_PERIOD_COLUMNS] ON [his].[stoLossesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LossesDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[LossesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[LossesDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Losses' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Losses] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Losses]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoLossesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoLossesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoLosses' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoLosses]
GO

CREATE TABLE [sto].[Losses](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('PE'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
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
 CONSTRAINT [PK_sto.Losses] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Losses] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Losses] ADD CONSTRAINT [DF_Losses_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Losses]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Losses]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoLosses))   
GO

CREATE NONCLUSTERED INDEX IX_stoLosses_ID_PERIOD_COLUMNS   
   ON his.stoLosses (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sto].[LossesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.LossesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [WareHID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.LossesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[LossesDetail] ADD CONSTRAINT [DF_LossesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[LossesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[LossesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoLossesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoLossesDetail_ID_PERIOD_COLUMNS   
   ON his.stoLossesDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WareHID, SerialID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoMovements_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoMovements]'))
	DROP INDEX [IX_stoMovements_ID_PERIOD_COLUMNS] ON [his].[stoMovements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Movements' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Movements] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Movements]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoMovements' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoMovements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Movements' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[Movements]
GO

CREATE TABLE [sto].[Movements](
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL Default(0),
	[Ing] [gen].[Doc] NOT NULL default(''),
	[IngID] [gen].[DocID] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL Default(0),
	[SNTInf] [bit] NOT NULL Default(0),
	[TransNum] [snt].[TransNum] NOT NULL Default(0),
	[UpdDate] [datetime] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Movements] PRIMARY KEY CLUSTERED 
(	[Doc] ASC, [DocID] ASC, [StockID] ASC, [WareHID] ASC, 
	[ProductID] ASC, [BatchID] ASC, [SerialID] ASC,
	[Ing] ASC, [IngID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Movements] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sto].[Movements] ADD CONSTRAINT [DF_Movements_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Movements]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Movements]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoMovements))   
GO

CREATE NONCLUSTERED INDEX IX_stoMovements_ID_PERIOD_COLUMNS   
   ON his.stoMovements (ValidFrom, ValidTo, Doc, DocID, StockID, WareHID, ProductID, BatchID, SerialID, Ing, IngID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoProdExpBatchs_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoProdExpBatchs]'))
	DROP INDEX [IX_stoProdExpBatchs_ID_PERIOD_COLUMNS] ON [his].[stoProdExpBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdExpBatchs' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[ProdExpBatchs] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[ProdExpBatchs]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoProdExpBatchs' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoProdExpBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdExpBatchs' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[ProdExpBatchs]
GO

CREATE TABLE [sto].[ProdExpBatchs](
	[StockID] [sto].[StockID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[Units] [int] NOT NULL Default(0),
	[WStoCon] [int] NOT NULL Default(0),
	[WStoEti] [int] NOT NULL Default(0),
	[WStoSer] [int] NOT NULL Default(0),
	[WStoSnt] [int] NOT NULL Default(0),
	[WStoRep] [int] NOT NULL Default(0),
	[WStoRev] [int] NOT NULL Default(0),
	[WStoAut] [int] NOT NULL Default(0),
	[WRetDev] [int] NOT NULL Default(0),
	[WRetSnv] [int] NOT NULL Default(0),
	[WRetDec] [int] NOT NULL Default(0),
	[WRetDes] [int] NOT NULL Default(0),
	[WRetFal] [int] NOT NULL Default(0),
	[WRetIng] [int] NOT NULL Default(0),
	[WRetRdv] [int] NOT NULL Default(0),
	[WRetSnt] [int] NOT NULL Default(0),	
	[WStoMan] As (Units-(WStoCon+WStoEti+WStoSer+WStoSnt+WStoRep+WStoRev+WStoAut+
		WRetDev+WRetSnv+WRetDec+WRetDes+WRetFal+WRetIng+WRetRdv+WRetSnt)) PERSISTED,
	[QtySRes] [int] NOT NULL Default(0),
	[QtySSeg] [int] NOT NULL Default(0),
	[QtySAdj] [int] NOT NULL Default(0),
	[QtyPMan] [int] NOT NULL Default(0),
	[QtyPAut] [int] NOT NULL Default(0),
	[QtyDisp] As (Units-(QtySRes+QtySSeg+QtySAdj+
		WRetDev+WRetSnv+WRetDec+WRetDes+WRetFal+WRetIng+WRetRdv+WRetSnt)) PERSISTED,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.ProdExpBatchs] PRIMARY KEY CLUSTERED 
([StockID] ASC, [ProductID] ASC, [ExpDate] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.ProdExpBatchs] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sto].[ProdExpBatchs] ADD CONSTRAINT [DF_ProdExpBatchs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[ProdExpBatchs]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[ProdExpBatchs]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoProdExpBatchs))   
GO

CREATE NONCLUSTERED INDEX IX_stoProdExpBatchs_ID_PERIOD_COLUMNS   
   ON his.stoProdExpBatchs (ValidFrom, ValidTo, StockID, ProductID, ExpDate);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoProductBatchs_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoProductBatchs]'))
	DROP INDEX [IX_stoProductBatchs_ID_PERIOD_COLUMNS] ON [his].[stoProductBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductBatchs' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[ProductBatchs] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[ProductBatchs]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoProductBatchs' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoProductBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductBatchs' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[ProductBatchs]
GO

CREATE TABLE [sto].[ProductBatchs](
	[StockID] [sto].[StockID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[Batch] [pro].[Batch] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[Units] [int] NOT NULL Default(0),
	[WStoCon] [int] NOT NULL Default(0),
	[WStoEti] [int] NOT NULL Default(0),
	[WStoSer] [int] NOT NULL Default(0),
	[WStoSnt] [int] NOT NULL Default(0),
	[WStoRep] [int] NOT NULL Default(0),
	[WStoRev] [int] NOT NULL Default(0),
	[WStoAut] [int] NOT NULL Default(0),
	[WRetDev] [int] NOT NULL Default(0),
	[WRetSnv] [int] NOT NULL Default(0),
	[WRetDec] [int] NOT NULL Default(0),
	[WRetDes] [int] NOT NULL Default(0),
	[WRetFal] [int] NOT NULL Default(0),
	[WRetIng] [int] NOT NULL Default(0),
	[WRetRdv] [int] NOT NULL Default(0),
	[WRetSnt] [int] NOT NULL Default(0),	
	[WStoMan] As (Units-(WStoCon+WStoEti+WStoSer+WStoSnt+WStoRep+WStoRev+WStoAut+
		WRetDev+WRetSnv+WRetDec+WRetDes+WRetFal+WRetIng+WRetRdv+WRetSnt)) PERSISTED,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.ProductBatchs] PRIMARY KEY CLUSTERED 
([StockID] ASC, [ProductID] ASC, [BatchID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.ProductBatchs] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sto].[ProductBatchs] ADD CONSTRAINT [DF_ProductBatchs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[ProductBatchs]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[ProductBatchs]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoProductBatchs))   
GO

CREATE NONCLUSTERED INDEX IX_stoProductBatchs_ID_PERIOD_COLUMNS   
   ON his.stoProductBatchs (ValidFrom, ValidTo, StockID, ProductID, BatchID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoProductStock_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoProductStock]'))
	DROP INDEX [IX_stoProductStock_ID_PERIOD_COLUMNS] ON [his].[stoProductStock]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductStock' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[ProductStock] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[ProductStock]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoProductStock' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoProductStock]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductStock' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[ProductStock]
GO

CREATE TABLE [sto].[ProductStock](
	[StockID] [sto].[StockID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[Units] [int] NOT NULL Default(0),
	[WStoCon] [int] NOT NULL Default(0),
	[WStoEti] [int] NOT NULL Default(0),
	[WStoSer] [int] NOT NULL Default(0),
	[WStoSnt] [int] NOT NULL Default(0),
	[WStoRep] [int] NOT NULL Default(0),
	[WStoRev] [int] NOT NULL Default(0),
	[WStoAut] [int] NOT NULL Default(0),
	[WRetDev] [int] NOT NULL Default(0),
	[WRetSnv] [int] NOT NULL Default(0),
	[WRetDec] [int] NOT NULL Default(0),
	[WRetDes] [int] NOT NULL Default(0),
	[WRetFal] [int] NOT NULL Default(0),
	[WRetIng] [int] NOT NULL Default(0),
	[WRetRdv] [int] NOT NULL Default(0),
	[WRetSnt] [int] NOT NULL Default(0),	
	[WStoMan] As (Units-(WStoCon+WStoEti+WStoSer+WStoSnt+WStoRep+WStoRev+WStoAut+
		WRetDev+WRetSnv+WRetDec+WRetDes+WRetFal+WRetIng+WRetRdv+WRetSnt)) PERSISTED,
	[QtySRes] [int] NOT NULL Default(0),
	[QtySSeg] [int] NOT NULL Default(0),
	[QtySAdj] [int] NOT NULL Default(0),
	[QtyPMan] [int] NOT NULL Default(0),
	[QtyPAut] [int] NOT NULL Default(0),
	[QtyDisp] As (Units-(QtySRes+QtySSeg+QtySAdj+
		WRetDev+WRetSnv+WRetDec+WRetDes+WRetFal+WRetIng+WRetRdv+WRetSnt)) PERSISTED,
	[QtyPOrd] [int] NOT NULL Default(0),
	[QtySOrd] [int] NOT NULL Default(0),
	[QtySMin] [int] NOT NULL Default(0),
	[QtySFal] [int] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.ProductStock] PRIMARY KEY CLUSTERED 
([StockID] ASC, [ProductID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.ProductStock] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[ProductStock] ADD CONSTRAINT [DF_ProductStock_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[ProductStock]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[ProductStock]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoProductStock))   
GO

CREATE NONCLUSTERED INDEX IX_stoProductStock_ID_PERIOD_COLUMNS   
   ON his.stoProductStock (ValidFrom, ValidTo, StockID, ProductID);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Stocks' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[Stocks]
GO

CREATE TABLE [sto].[Stocks](
	[StockID] [sto].[StockID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Stocks] PRIMARY KEY CLUSTERED 
([StockID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_sto.Stocks] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Stocks] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Stocks] ADD CONSTRAINT [DF_Stocks_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoTransfers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoTransfers]'))
	DROP INDEX [IX_stoTransfers_ID_PERIOD_COLUMNS] ON [his].[stoTransfers]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoTransfersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoTransfersDetail]'))
	DROP INDEX [IX_stoTransfersDetail_ID_PERIOD_COLUMNS] ON [his].[stoTransfersDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransfersDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[TransfersDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[TransfersDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Transfers' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Transfers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Transfers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoTransfersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoTransfersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoTransfers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoTransfers]
GO

CREATE TABLE [sto].[Transfers](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('TR'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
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
 CONSTRAINT [PK_sto.Transfers] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Transfers] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Transfers] ADD CONSTRAINT [DF_Transfers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Transfers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Transfers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoTransfers))   
GO

CREATE NONCLUSTERED INDEX IX_stoTransfers_ID_PERIOD_COLUMNS   
   ON his.stoTransfers (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sto].[TransfersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL default(1),
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.TransfersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [StockID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [WareHID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.TransfersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[TransfersDetail] ADD CONSTRAINT [DF_TransfersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[TransfersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[TransfersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoTransfersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoTransfersDetail_ID_PERIOD_COLUMNS   
   ON his.stoTransfersDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WareHID, SerialID);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WareHouses' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[WareHouses]
GO

CREATE TABLE [sto].[WareHouses](
	[WareHID] [sto].[WareHID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[ColName] [char] (7) NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.WareHouses] PRIMARY KEY CLUSTERED 
([WareHID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.WareHouses_ColName] UNIQUE NONCLUSTERED 
(	[ColName] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.WareHouses] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[WareHouses] ADD CONSTRAINT [DF_WareHouses_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoSerOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoSerOrders]'))
	DROP INDEX [IX_stoSerOrders_ID_PERIOD_COLUMNS] ON [his].[stoSerOrders]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SerOrders' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[SerOrders] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[SerOrders]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoSerOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoSerOrders]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SerOrders' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[SerOrders]
GO

CREATE TABLE [sto].[SerOrders](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('OS'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL default(3),
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[Ing] [gen].[Doc] NOT NULL,
	[IngID] [gen].[DocID] NOT NULL,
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
 CONSTRAINT [PK_sto.SerOrders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.SerOrders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[SerOrders] ADD CONSTRAINT [DF_SerOrders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[SerOrders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[SerOrders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoSerOrders))   
GO

CREATE NONCLUSTERED INDEX IX_stoSerOrders_ID_PERIOD_COLUMNS   
   ON his.stoSerOrders (ValidFrom, ValidTo, DocID);   
GO

