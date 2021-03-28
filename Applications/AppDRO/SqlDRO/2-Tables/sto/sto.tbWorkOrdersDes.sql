IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WorkOrdersDes' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[WorkOrdersDes]
GO

CREATE TABLE [sto].[WorkOrdersDes](
	[WorkID] [gen].[WorkID] IDENTITY(1,1)NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
    [AgentID] [snt].[AgentID] NOT NULL ,	
	[CarrierID] [log].[CarrierID] NOT NULL,
	[Priority] [tinyint] NOT NULL,
	[NotDispatch] [bit] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[Fragile] [pro].[Fragile] NOT NULL,
	[LargeVolumes] [bit] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(3),
	[PackID] [log].[PackID] NOT NULL DEFAULT(0),
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[ShipDate] [datetime] NULL,
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.WorkOrdersDes] PRIMARY KEY CLUSTERED 
	([WorkID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.WorkOrdersDes] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[WorkOrdersDes] ADD CONSTRAINT [DF_WorkOrdersDes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WorkOrdersDesReEnt' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[WorkOrdersDesReEnt]
GO

CREATE TABLE [sto].[WorkOrdersDesReEnt](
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
 CONSTRAINT [PK_sto.WorkOrdersDesReEnt] PRIMARY KEY CLUSTERED 
	([WorkID] ASC, [Item] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.WorkOrdersDesReEnt] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[WorkOrdersDesReEnt] ADD CONSTRAINT [DF_WorkOrdersDesReEnt_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO
