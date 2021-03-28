IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WorkOrders' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[WorkOrders]
GO

CREATE TABLE [sal].[WorkOrders](
	[WorkID] [gen].[WorkID] IDENTITY(1,1)NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
    [AgentID] [snt].[AgentID] NOT NULL ,	
	[PrepType] [gen].[PrepType] NOT NULL,
	[Fragile] [pro].[Fragile] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(1),
	[SignDispatchNotes] [bit] NOT NULL,
	[DeliveryPayment] [bit] NOT NULL,
	[Priority] [tinyint] NOT NULL,
	[NotDispatch] [bit] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[LargeVolumes] [bit] NOT NULL,
	[FixCarrier] [bit] NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[PackID] [log].[PackID] NOT NULL DEFAULT(0),
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[ShipDate] [datetime] NULL,
	[ResID] [sal].[ResID] NOT NULL DEFAULT(0),
	[ResUser] [dbo].[UpdUser],
	[ResDate] [dbo].[UpdDate],
	[PrnID] [sal].[PrnID] NOT NULL DEFAULT(0),
	[PrnUser] [dbo].[UpdUser],
	[PrnDate] [dbo].[UpdDate],
	[PreUser] [dbo].[UpdUser],
	[PreDate] [dbo].[UpdDate],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.WorkOrders] PRIMARY KEY CLUSTERED 
	([WorkID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.WorkOrders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[WorkOrders] ADD CONSTRAINT [DF_WorkOrders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WorkOrdersReEnt' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[WorkOrdersReEnt]
GO

CREATE TABLE [sal].[WorkOrdersReEnt](
	[WorkID] [gen].[WorkID] IDENTITY(1,1)NOT NULL,
	[Item] [int] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.WorkOrdersReEnt] PRIMARY KEY CLUSTERED 
	([WorkID] ASC, [Item] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.WorkOrdersReEnt] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[WorkOrdersReEnt] ADD CONSTRAINT [DF_WorkOrdersReEnt_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO
