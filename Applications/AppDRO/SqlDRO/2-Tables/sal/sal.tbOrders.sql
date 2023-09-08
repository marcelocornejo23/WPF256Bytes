IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salOrders]'))
	DROP INDEX [IX_salOrders_ID_PERIOD_COLUMNS] ON [his].[salOrders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salOrdersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salOrdersDetail]'))
	DROP INDEX [IX_salOrdersDetail_ID_PERIOD_COLUMNS] ON [his].[salOrdersDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdersProcess' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[OrdersProcess]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdersReserve' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[OrdersReserve]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdersDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[OrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Orders' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Orders] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salOrdersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salOrders]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdersDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[OrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Orders' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Orders]
GO


CREATE TABLE [sal].[Orders](
	[DocID] [gen].[DocID] IDENTITY(1,1) NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL,
	[DocTypeID] [gen].[DocTypeID] NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('PV'),
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustInvID] [sal].[CustomerID] NOT NULL,	
	[CustPayID] [sal].[CustomerID] NOT NULL,	
	[SPersonID] [sal].[SPersonID] NOT NULL default(0),
	[StockID] [sto].[StockID] NOT NULL default(1),
	[EventTypeID] [snt].[EventTypeID] NOT NULL default(1),
	[AgentID] [snt].[AgentID] NOT NULL, 
	[PurchaseOrder] [varchar](20) NOT NULL Default(''), 
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
	[DesTyp] [gen].[DocTyp] NOT NULL default(''),
	[DesID] [sal].[DesID] NOT NULL Default(0),
	[PayTypeID] [acc].[PayTypeID] NOT NULL Default(0),
	[DaysDue] [int] NOT NULL Default(0),
	[PayMethID] [acc].[PayMethID] NOT NULL,
	[DaysVal] [int] NOT NULL Default(0),
	[FixPrice] [tinyint] NOT NULL Default(1),
	[DecPrice] [tinyint] NOT NULL Default(2),
	[FDiscount] [bit] NOT NULL Default(0),
	[DiscountG] [smallmoney] NOT NULL Default(0),
	[Fragile] [pro].[Fragile] NOT NULL,
	[HighValue] [bit] NOT NULL DEFAULT(0),
	[DeliveryPayment] [bit] NOT NULL DEFAULT(0),
	[Priority] [tinyint] NOT NULL,
	[PerUtiMin] [smallmoney] NOT NULL DEFAULT(0),
	[PerUtiSug] [smallmoney] NOT NULL DEFAULT(0),
	[NotDispatch] [bit] NOT NULL DEFAULT(0),
	[ColdType] [gen].[ColdType] NOT NULL DEFAULT(1),
	[LargeVolumes] [bit] NOT NULL DEFAULT(0),
	[FixCarrier] [bit] NOT NULL DEFAULT(0),
	[CarrierID] [log].[CarrierID] NOT NULL,
	[ShipNote] [gen].[Note],
	[PrepType] [gen].[PrepType] NOT NULL,
	[PrepMan] [bit] NOT NULL DEFAULT(0),
	[POrdMan] [bit] NOT NULL DEFAULT(0),
	[Reservar] [bit] NOT NULL DEFAULT(0),
	[Facturar] [bit] NOT NULL DEFAULT(0),
	[ResNum] [int] NOT NULL DEFAULT(0),
	[WorkID] [gen].[WorkID] NOT NULL DEFAULT(0),
	[SisCauseID] [gen].[StdCauseID],
	[FileName] [gen].[FileName] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[InvDate] [date] NULL,
	[ResUser] [dbo].[UpdUser],
	[ResDate] [dbo].[UpdDate],
	[ProUser] [dbo].[UpdUser],
	[ProDate] [dbo].[UpdDate],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Orders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Orders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Orders] ADD CONSTRAINT [DF_Orders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


CREATE TABLE [sal].[OrdersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[Item] [int] NOT NULL DEFAULT(0),
	[QtyOrd] [int] NOT NULL,
	[QtyRes] [int] NOT NULL DEFAULT(0),
	[QtyPro] [int] NOT NULL DEFAULT(0),
	[QtyInv] [int] NOT NULL DEFAULT(0),
	[UnitPrice] [money] NOT NULL DEFAULT(0),
	[Disc1] [gen].[Disc1] NOT NULL DEFAULT(0),
	[Disc2] [gen].[Disc2] NOT NULL DEFAULT(0),
	[DecPrice] [tinyint] NOT NULL Default(2),
	[PriceUnit] [bit] NOT NULL Default(0),
	[FixPrice] [bit] NOT NULL Default(0),
	[UnitPCost] [money] NOT NULL DEFAULT(0),
	[AverageCost] [money] NOT NULL DEFAULT(0),
	[Note] [gen].[Note],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.OrdersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.OrdersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[OrdersDetail] ADD CONSTRAINT [DF_OrdersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


CREATE TABLE [sal].[OrdersReserve](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.OrdersReserve] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [ExpDate] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.OrdersReserve] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[OrdersReserve] ADD CONSTRAINT [DF_OrdersReserve_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [sal].[OrdersProcess](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[Automated] [bit] NOT NULL DEFAULT(0),
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.OrdersProcess] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [ExpDate] ASC, [Automated] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.OrdersProcess] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[OrdersProcess] ADD CONSTRAINT [DF_OrdersProcess_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


--HISTORY
ALTER TABLE [sal].[Orders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Orders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salOrders))   
GO

CREATE NONCLUSTERED INDEX IX_salOrders_ID_PERIOD_COLUMNS   
   ON his.salOrders (ValidFrom, ValidTo, DocID);   
GO

ALTER TABLE [sal].[OrdersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[OrdersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salOrdersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salOrdersDetail_ID_PERIOD_COLUMNS   
   ON his.salOrdersDetail (ValidFrom, ValidTo, DocID, ProductID);   
GO