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
	WHERE TABLE_NAME = 'purOrdersCancel' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purOrdersCancel]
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
	[FacItemID] [gen].[FacItemID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[SuppPayID] [pur].[SupplierID] NOT NULL,	
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
	[DesTyp] [gen].[DocTyp] NOT NULL default(''),
	[DesID] [sal].[DesID] NOT NULL Default(0),
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[DaysDue] [int] NOT NULL,
	[PayMethID] [acc].[PayMethID] NOT NULL,
	[DaysVal] [int] NOT NULL Default(0),
	[DecPrice] [tinyint] NOT NULL Default(2),
	[DiscountG] [smallmoney] NOT NULL Default(0),
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[Priority] [tinyint] NOT NULL DEFAULT(0),
	[DaysDel] [int] NOT NULL DEFAULT(0),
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
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[PriceUnit] [bit] NOT NULL Default(0),
	[QtySeg] [int] NOT NULL,
	[QtyRep] [int] NOT NULL,
	[IngSeg] [int] NOT NULL default(0),
	[IngRep] [int] NOT NULL default(0),
	[NoCost] [bit] NOT NULL default(0),
	[Canceled] [bit] NOT NULL default(0),
	[Note] [gen].[Note],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.OrdersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [ExpDate] ASC,
		[UnitPrice] ASC, [Disc1] ASC, [Disc2] ASC)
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
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[IngSeg] [int] NOT NULL,
	[IngRep] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.OrdersCancel] PRIMARY KEY CLUSTERED 
	([OrdID] ASC, [DocID] ASC, [ProductID] ASC, [ExpDate] ASC)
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
