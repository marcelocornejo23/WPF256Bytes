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
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DevOrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrders' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DevOrders] SET (SYSTEM_VERSIONING = OFF) 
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
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersCancel' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[DevOrdersCancel]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersDetail' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[DevOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrders' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[DevOrders]
GO

CREATE TABLE [pur].[DevOrders](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('OD'),
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL default(11),
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[DOrdTypeID] [pur].[DOrdTypeID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
	[Priority] [tinyint] NOT NULL,
	[Recall] [bit] NOT NULL default(0),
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

CREATE TABLE [pur].[DevOrdersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[QtyDev] [int] NOT NULL,
	[QtyDes] [int] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.DevOrdersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [WarehID] ASC, [SerialID] ASC)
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

CREATE TABLE [pur].[DevOrdersCancel](
	[OrdID] [gen].[DocID] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.DevOrdersCancel] PRIMARY KEY CLUSTERED 
	([OrdID] ASC, [Doc] ASC, [DocID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [SerialID] ASC)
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


--HISTORY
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
   ON his.purDevOrdersDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, StockID, WarehID, SerialID);   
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
   ON his.purDevOrdersCancel (ValidFrom, ValidTo, OrdID, Doc, DocID, ProductID, BatchID, StockID, SerialID);   
GO
