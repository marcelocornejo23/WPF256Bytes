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
		DROP TABLE  [pur].[DevolutionsDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Devolutions' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Devolutions] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Devolutions]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevolutionsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevolutionsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevolutions' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevolutions]
GO

CREATE TABLE [pur].[Devolutions](
	[DocID] [gen].[DocID] IDENTITY(1,1) NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('DC'),
	[DocLet] [gen].[DocLet] NOT NULL default('R'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL default(11),
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[LogAgentID] [pur].[SupplierID] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(2),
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

CREATE TABLE [pur].[DevolutionsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[OrdID] [gen].[DocID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.DevolutionsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [WareHID] ASC, [SerialID] ASC)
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
   ON his.purDevolutionsDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WareHID, SerialID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDevOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDevOrders]'))
	DROP INDEX [IX_purDevOrders_ID_PERIOD_COLUMNS] ON [his].[purDevOrders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDevOrdersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDevOrdersDetail]'))
	DROP INDEX [IX_purDevOrdersDetail_ID_PERIOD_COLUMNS] ON [his].[purDevOrdersDetail]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDevOrdersCancel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDevOrdersCancel]'))
	DROP INDEX [IX_purDevOrdersCancel_ID_PERIOD_COLUMNS] ON [his].[purDevOrdersCancel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersCancel' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DevOrdersCancel] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[DevOrdersCancel]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DevOrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[DevOrdersDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrders' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DevOrders] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[DevOrders]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevOrdersCancel' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevOrdersCancel]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevOrdersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevOrders]
GO

CREATE TABLE [pur].[DevOrders](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('OD'),
	[StockID] [sto].[StockID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL default(11),
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[DOrdTypeID] [pur].[DOrdTypeID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
	[Priority] [tinyint] NOT NULL,
	[IngDoc] [gen].[Doc] NOT NULL,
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
 CONSTRAINT [PK_pur.DevOrders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.DevOrders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[DevOrders] ADD CONSTRAINT [DF_DevOrders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[DevOrders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[DevOrders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDevOrders))   
GO

CREATE NONCLUSTERED INDEX IX_purDevOrders_ID_PERIOD_COLUMNS   
   ON his.purDevOrders (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [pur].[DevOrdersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[QtyDev] [int] NOT NULL,
	[QtyDes] [int] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.DevOrdersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [WareHID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.DevOrdersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[DevOrdersDetail] ADD CONSTRAINT [DF_DevOrdersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[DevOrdersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[DevOrdersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDevOrdersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purDevOrdersDetail_ID_PERIOD_COLUMNS   
   ON his.purDevOrdersDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WareHID, SerialID);   
GO

CREATE TABLE [pur].[DevOrdersCancel](
	[OrdID] [gen].[DocID] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.DevOrdersCancel] PRIMARY KEY CLUSTERED 
	([OrdID] ASC, [Doc] ASC, [DocID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.DevOrdersCancel] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[DevOrdersCancel] ADD CONSTRAINT [DF_DevOrdersCancel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[DevOrdersCancel]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[DevOrdersCancel]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDevOrdersCancel))   
GO

CREATE NONCLUSTERED INDEX IX_purDevOrdersCancel_ID_PERIOD_COLUMNS   
   ON his.purDevOrdersCancel (ValidFrom, ValidTo, OrdID, Doc, DocID, ProductID, BatchID, SerialID);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrderTypes' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[DevOrderTypes]
GO

CREATE TABLE [pur].[DevOrderTypes](
	[DOrdTypeID] [pur].[DOrdTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.DevOrderTypes] PRIMARY KEY CLUSTERED 
([DOrdTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pur.DevOrderTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.DevOrderTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[DevOrderTypes] ADD CONSTRAINT [DF_DevOrderTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDispatchNotes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDispatchNotes]'))
	DROP INDEX [IX_purDispatchNotes_ID_PERIOD_COLUMNS] ON [his].[purDispatchNotes]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDispatchNotesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDispatchNotesDetail]'))
	DROP INDEX [IX_purDispatchNotesDetail_ID_PERIOD_COLUMNS] ON [his].[purDispatchNotesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DispatchNotesDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DispatchNotesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[DispatchNotesDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DispatchNotes' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DispatchNotes] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[DispatchNotes]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDispatchNotesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDispatchNotesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDispatchNotes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDispatchNotes]
GO

CREATE TABLE [pur].[DispatchNotes](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('RC'),
	[DocLet] [gen].[DocLet] NOT NULL default('R'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[InvLet] [gen].[DocLet] NOT NULL,
	[InvPto] [gen].[DocPto] NOT NULL,
	[InvNum] [gen].[DocNum] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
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
 CONSTRAINT [PK_pur.DispatchNotes] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.DispatchNotes] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[DispatchNotes] ADD CONSTRAINT [DF_DispatchNotes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[DispatchNotes]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[DispatchNotes]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDispatchNotes))   
GO

CREATE NONCLUSTERED INDEX IX_purDispatchNotes_ID_PERIOD_COLUMNS   
   ON his.purDispatchNotes (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [pur].[DispatchNotesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[IngID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.DispatchNotesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [IngID] ASC,[ProductID] ASC, [BatchID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.DispatchNotesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[DispatchNotesDetail] ADD CONSTRAINT [DF_DispatchNotesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[DispatchNotesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[DispatchNotesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDispatchNotesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purDispatchNotesDetail_ID_PERIOD_COLUMNS   
   ON his.purDispatchNotesDetail (ValidFrom, ValidTo, DocID, ProductID, BatchID);   
GO
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purFacTypes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purFacTypes]'))
	DROP INDEX [IX_purFacTypes_ID_PERIOD_COLUMNS] ON [his].[purFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[FacTypes] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[FacTypes]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purFacTypes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[FacTypes]
GO

CREATE TABLE [pur].[FacTypes](
	[FacTypeID] [gen].[FacTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[UniPrice] [bit] NOT NULL Default(0),
	[DruPrice] [bit] NOT NULL Default(0),
	[EnabledPBase] [bit] NOT NULL Default(0),
	[EnabledDisc1] [bit] NOT NULL Default(1),
	[EnabledDisc2] [bit] NOT NULL Default(1),
	[EnabledPrice] [bit] NOT NULL Default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.FacTypes] PRIMARY KEY CLUSTERED 
([FacTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pur.FacTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.FacTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[FacTypes] ADD CONSTRAINT [DF_FacTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[FacTypes]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[FacTypes]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purFacTypes))   
GO

CREATE NONCLUSTERED INDEX IX_purFacTypes_ID_PERIOD_COLUMNS   
   ON his.purFacTypes (ValidFrom, ValidTo, FacTypeID);   
GO


IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purInvoicesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purInvoicesDetail]'))
	DROP INDEX [IX_purInvoicesDetail_ID_PERIOD_COLUMNS] ON [his].[purInvoicesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvoicesDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[InvoicesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[InvoicesDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purInvoicesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purInvoicesDetail]
GO

CREATE TABLE [pur].[InvoicesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[IngID] [gen].[DocID] NOT NULL,
	[DisID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.InvoicesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [IngID] ASC, [DisID] ASC, [ProductID] ASC, [BatchID] ASC, 
		[UnitPrice] ASC, [Disc1] ASC, [Disc2] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.InvoicesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[InvoicesDetail] ADD CONSTRAINT [DF_InvoicesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[InvoicesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[InvoicesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purInvoicesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purInvoicesDetail_ID_PERIOD_COLUMNS   
   ON his.purInvoicesDetail (ValidFrom, ValidTo, DocID, ProductID, BatchID, UnitPrice, Disc1, Disc2);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvTypes' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[InvTypes]
GO

CREATE TABLE [pur].[InvTypes](
	[InvTypeID] [gen].[InvTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[PanelGroupID] [gen].[PanelGroupID] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.InvTypes] PRIMARY KEY CLUSTERED 
([InvTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pur.InvTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.InvTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[InvTypes] ADD CONSTRAINT [DF_InvTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purLaboratoriesSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purLaboratoriesSupp]'))
	DROP INDEX [IX_purLaboratoriesSupp_ID_PERIOD_COLUMNS] ON [his].[purLaboratoriesSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LaboratoriesSupp' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[LaboratoriesSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[LaboratoriesSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purLaboratoriesSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purLaboratoriesSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LaboratoriesSupp' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[LaboratoriesSupp]
GO

CREATE TABLE [pur].[LaboratoriesSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[SuppPayID] [pur].[SupplierID] NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.LaboratoriesSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [LaboratoryID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.LaboratoriesSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[LaboratoriesSupp] ADD CONSTRAINT [DF_LaboratoriesSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[LaboratoriesSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[LaboratoriesSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purLaboratoriesSupp))   
GO

CREATE NONCLUSTERED INDEX IX_purLaboratoriesSupp_ID_PERIOD_COLUMNS   
   ON his.purLaboratoriesSupp (ValidFrom, ValidTo, SupplierID, LaboratoryID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purLogAgentSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purLogAgentSupp]'))
	DROP INDEX [IX_purLogAgentSupp_ID_PERIOD_COLUMNS] ON [his].[purLogAgentSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LogAgentSupp' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[LogAgentSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[LogAgentSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purLogAgentSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purLogAgentSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LogAgentSupp' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[LogAgentSupp]
GO

CREATE TABLE [pur].[LogAgentSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[LogAgentID] [pur].[SupplierID] NOT NULL,
	[Active] [dbo].[Active],
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.LogAgentSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [LogAgentID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.LogAgentSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[LogAgentSupp] ADD CONSTRAINT [DF_LogAgentSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[LogAgentSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[LogAgentSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purLogAgentSupp))   
GO

CREATE NONCLUSTERED INDEX IX_purLogAgentSupp_ID_PERIOD_COLUMNS   
   ON his.purLogAgentSupp (ValidFrom, ValidTo, SupplierID, LogAgentID);   
GO
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purOrders]'))
	DROP INDEX [IX_purOrders_ID_PERIOD_COLUMNS] ON [his].[purOrders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purOrdersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purOrdersDetail]'))
	DROP INDEX [IX_purOrdersDetail_ID_PERIOD_COLUMNS] ON [his].[purOrdersDetail]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purOrdersCancel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purOrdersCancel]'))
	DROP INDEX [IX_purOrdersCancel_ID_PERIOD_COLUMNS] ON [his].[purOrdersCancel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdersCancel' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[OrdersCancel] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[OrdersCancel]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdersDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[OrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[OrdersDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Orders' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Orders] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Orders]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purOrdersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purOrders]
GO

CREATE TABLE [pur].[Orders](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('OC'),
	[StockID] [sto].[StockID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[SuppPayID] [pur].[SupplierID] NOT NULL,	
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[DaysExp] [int] NOT NULL,
	[DaysFin] [int] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[Priority] [tinyint] NOT NULL DEFAULT(0),
	[Discount1] [smallmoney] NOT NULL DEFAULT(0),
	[Discount2] [smallmoney] NOT NULL DEFAULT(0),
	[DiscFinc] [smallmoney] NOT NULL DEFAULT(0),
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
 CONSTRAINT [PK_pur.Orders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Orders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Orders] ADD CONSTRAINT [DF_Orders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[Orders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Orders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purOrders))   
GO

CREATE NONCLUSTERED INDEX IX_purOrders_ID_PERIOD_COLUMNS   
   ON his.purOrders (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [pur].[OrdersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc0] NOT NULL,
	[Disc2] [gen].[Disc1] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[QtySeg] [int] NOT NULL,
	[QtyRep] [int] NOT NULL,
	[IngSeg] [int] NOT NULL default(0),
	[IngRep] [int] NOT NULL default(0),
	[NoCost] [bit] NOT NULL default(0),
	[Canceled] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.OrdersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.OrdersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[OrdersDetail] ADD CONSTRAINT [DF_OrdersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[OrdersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[OrdersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purOrdersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purOrdersDetail_ID_PERIOD_COLUMNS   
   ON his.purOrdersDetail (ValidFrom, ValidTo, DocID, ProductID);   
GO

CREATE TABLE [pur].[OrdersCancel](
	[OrdID] [gen].[DocID] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[IngSeg] [int] NOT NULL,
	[IngRep] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.OrdersCancel] PRIMARY KEY CLUSTERED 
	([OrdID] ASC, [DocID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.OrdersCancel] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[OrdersCancel] ADD CONSTRAINT [DF_OrdersCancel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[OrdersCancel]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[OrdersCancel]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purOrdersCancel))   
GO

CREATE NONCLUSTERED INDEX IX_purOrdersCancel_ID_PERIOD_COLUMNS   
   ON his.purOrdersCancel (ValidFrom, ValidTo, OrdID, DocID, ProductID);   
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PanelGroups' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[PanelGroups]
GO

CREATE TABLE [pur].[PanelGroups](
	[PanelGroupID] [gen].[PanelGroupID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](40) NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.PanelGroups] PRIMARY KEY CLUSTERED 
([PanelGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.PanelGroups] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[PanelGroups] ADD CONSTRAINT [DF_PanelGroups_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purQuoteRequests_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purQuoteRequests]'))
	DROP INDEX [IX_purQuoteRequests_ID_PERIOD_COLUMNS] ON [his].[purQuoteRequests]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purQuoteRequestsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purQuoteRequestsDetail]'))
	DROP INDEX [IX_purQuoteRequestsDetail_ID_PERIOD_COLUMNS] ON [his].[purQuoteRequestsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'QuoteRequestsDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[QuoteRequestsDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[QuoteRequestsDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'QuoteRequests' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[QuoteRequests] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[QuoteRequests]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purQuoteRequestsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purQuoteRequestsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purQuoteRequests' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purQuoteRequests]
GO

CREATE TABLE [pur].[QuoteRequests](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('PC'),
	[StockID] [sto].[StockID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[Priority] [tinyint] NOT NULL DEFAULT(0),
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[DaysExp] [int] NOT NULL,
	[DaysFin] [int] NOT NULL,
	[DiscFinc] [smallmoney] NOT NULL DEFAULT(0),
	[DecPrice] [tinyint] NOT NULL Default(2),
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
 CONSTRAINT [PK_pur.QuoteRequests] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.QuoteRequests] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[QuoteRequests] ADD CONSTRAINT [DF_QuoteRequests_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[QuoteRequests]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[QuoteRequests]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purQuoteRequests))   
GO

CREATE NONCLUSTERED INDEX IX_purQuoteRequests_ID_PERIOD_COLUMNS   
   ON his.purQuoteRequests (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [pur].[QuoteRequestsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc0] NOT NULL,
	[Disc2] [gen].[Disc1] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[QtyOrd] [int] NOT NULL,
	[QtyCot] [int] NOT NULL default(0),
	[NoCost] [bit] NOT NULL default(0),
	[Canceled] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.QuoteRequestsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.QuoteRequestsDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[QuoteRequestsDetail] ADD CONSTRAINT [DF_QuoteRequestsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[QuoteRequestsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[QuoteRequestsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purQuoteRequestsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purQuoteRequestsDetail_ID_PERIOD_COLUMNS   
   ON his.purQuoteRequestsDetail (ValidFrom, ValidTo, DocID, ProductID);   
GO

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
		DROP TABLE  [pur].[ReceivingsDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Receivings' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Receivings] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Receivings]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purReceivingsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purReceivingsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purReceivings' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purReceivings]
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

CREATE TABLE [pur].[ReceivingsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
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

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purSuppliers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purSuppliers]'))
	DROP INDEX [IX_purSuppliers_ID_PERIOD_COLUMNS] ON [his].[purSuppliers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Suppliers' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Suppliers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Suppliers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purSuppliers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purSuppliers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Suppliers' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Suppliers]
GO

CREATE TABLE [pur].[Suppliers](
	[SupplierID] [pur].[SupplierID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[AdmDoc] [dbo].[Active] NOT NULL,
	[SuppGroupID] [pur].[SuppGroupID] NOT NULL Default(0),
	[SuppTypeID] [pur].[SuppTypeID] NOT NULL,
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[DaysExp] [int] NOT NULL Default(0),
	[DaysFin] [int] NOT NULL Default(0),
	[TaxName] [varchar](50) NOT NULL,
	[CUIT] [acc].[CUIT] NOT NULL,
	[IvaID] [acc].[IvaID] NOT NULL,
	[GciaTypeID] [acc].[GciaTypeID] NOT NULL,
	[GciaInsc] [acc].[GciaInsc] NOT NULL,
	[IngBTypeID] [acc].[IngBTypeID] NOT NULL,
	[IngBInsc] [acc].[IngBInsc] NOT NULL,
	[AccDeuID] [acc].[AccountID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[BankAccount] [fin].[BankAccount] NOT NULL,	
	[CBU] [fin].[CBU] NOT NULL,
	[AddressStreet] [gen].[AddressStreet] NOT NULL,
	[AddressNumber] [gen].[AddressNumber] NOT NULL,
	[AddressFloor] [gen].[AddressFloor] NOT NULL,
	[AddressNote] [gen].[AddressNote] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[Email] [gen].[Email] NOT NULL,
	[Phone] [gen].[Phone] NOT NULL,
	[Fax] [gen].[Fax] NOT NULL,
	[Contact] [gen].[Contact] NOT NULL,
	[Schedule] [gen].[Schedule] NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[Discount1] [smallmoney] NOT NULL Default(0),
	[Discount2] [smallmoney] NOT NULL Default(0),
	[DiscFinc] [smallmoney] NOT NULL Default(0),
	[VacationsDateIni] [date] NULL,
	[VacationsDateEnd] [date] NULL,
	[NoteInv] [gen].[Note] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[InvProd] [bit] NOT NULL Default(0),
	[InvTypeID] [tinyint] NOT NULL Default(0),
	[NoteDoc] [gen].[Note] NOT NULL,
	[ATypeID] [snt].[ATypeID] NOT NULL Default(0),
	[Gln] [snt].[Gln] NOT NULL,
	[GlnActive] [dbo].[Active] NOT NULL,
	[PanelGroupID] [gen].[PanelGroupID] NOT NULL DEFAULT(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.Suppliers] PRIMARY KEY CLUSTERED 
([SupplierID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Suppliers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Suppliers] ADD CONSTRAINT [DF_Suppliers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[Suppliers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Suppliers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purSuppliers))   
GO

CREATE NONCLUSTERED INDEX IX_purSuppliers_ID_PERIOD_COLUMNS   
   ON his.purSuppliers (ValidFrom, ValidTo, SupplierID);   
GO


