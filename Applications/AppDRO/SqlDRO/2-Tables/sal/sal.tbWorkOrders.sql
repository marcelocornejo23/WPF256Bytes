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
	[CarrierID] [log].[CarrierID] NOT NULL,
	[PrepType] [gen].[PrepType] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[Priority] [tinyint] NOT NULL,
	[DeliveryPayment] [bit] NOT NULL DEFAULT(0),
	[ShipNote] [gen].[Note] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(1),
	[PackID] [log].[PackID] NOT NULL DEFAULT(0),
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[ShipDate] [datetime] NULL,
	[PrnNum] [int] NOT NULL DEFAULT(0),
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
	[WorkID] [gen].[WorkID] NOT NULL,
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

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WorkOrdersInProcess' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[WorkOrdersInProcess]
GO

CREATE TABLE [sal].[WorkOrdersInProcess](
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[WorkID] [gen].[WorkID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.WorkOrdersInProcess] PRIMARY KEY CLUSTERED 
	([CreDate] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.WorkOrdersInProcess] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[WorkOrdersInProcess] ADD CONSTRAINT [DF_WorkOrdersInProcess_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO