IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WorkOrdersDev' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[WorkOrdersDev]
GO

CREATE TABLE [pur].[WorkOrdersDev](
	[WorkID] [gen].[WorkID] IDENTITY(1,1)NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
    [AgentID] [snt].[AgentID] NOT NULL ,	
	[CarrierID] [log].[CarrierID] NOT NULL,
	[Priority] [tinyint] NOT NULL,
	[NotDispatch] [bit] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[Fragile] [pro].[Fragile] NOT NULL,
	[LargeVolumes] [bit] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(2),
	[PackID] [log].[PackID] NOT NULL DEFAULT(0),
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[ShipDate] [datetime] NULL,
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.WorkOrdersDev] PRIMARY KEY CLUSTERED 
	([WorkID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.WorkOrdersDev] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[WorkOrdersDev] ADD CONSTRAINT [DF_WorkOrdersDev_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO
