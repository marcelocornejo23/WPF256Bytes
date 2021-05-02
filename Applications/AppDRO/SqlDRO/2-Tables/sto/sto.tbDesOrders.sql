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
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DesOrders' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[DesOrders] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDesOrdersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDesOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDesOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDesOrders]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DesOrdersDetail' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[DesOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DesOrders' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[DesOrders]
GO


CREATE TABLE [sto].[DesOrders](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('OT'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL default(12),
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
	[Priority] [tinyint] NOT NULL DEFAULT(5),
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

CREATE TABLE [sto].[DesOrdersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[OrdID] [gen].[DocID] NOT NULL default(0),
	[Item] [int] NOT NULL default(0),
	[QtyRet] [int] NOT NULL,
	[QtyDes] [int] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.DesOrdersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [WarehID] ASC, [SerialID] ASC, [OrdID] ASC)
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
   ON his.stoDesOrdersDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, StockID, WarehID, SerialID);   
GO
