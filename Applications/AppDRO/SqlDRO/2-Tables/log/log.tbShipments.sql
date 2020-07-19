IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.ShipmentsBoxes_Shipments')
	ALTER TABLE [log].[ShipmentsBoxes] DROP CONSTRAINT [FK_log.ShipmentsBoxes_Shipments]
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.ShipmentsReEnt_Shipments')
	ALTER TABLE [log].[ShipmentsReEnt] DROP CONSTRAINT [FK_log.ShipmentsReEnt_Shipments]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ShipmentsReEnt' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[ShipmentsReEnt]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ShipmentsBoxes' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[ShipmentsBoxes]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Shipments' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[Shipments]
GO

CREATE TABLE [log].[Shipments](
	[ShipID] [log].[ShipID] IDENTITY(1,1) NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[CarrierZoneID] [log].[CarrierZoneID] NOT NULL,
	[DPersonID] [log].[DPersonID] NOT NULL,
	[DCarrierZoneID] [log].[CarrierZoneID] NOT NULL,
	[PackID] [log].[PackID] NOT NULL,
	[FilUser] [dbo].[UpdUser],
	[FilDate] [dbo].[UpdDate],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.Shipments] PRIMARY KEY CLUSTERED 
([ShipID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.Shipments] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[Shipments] ADD CONSTRAINT [DF_Shipments_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [log].[ShipmentsBoxes](
	[ShipID] [log].[ShipID] NOT NULL,
	[PackCode] [char](13) NOT NULL,
	[ShipTypeID] As Convert(tinyint,substring(PackCode,1,1)) PERSISTED,
	[PackID] As Convert(int,substring(PackCode,2,9)) PERSISTED,
	[BoxNum] As Convert(int,substring(PackCode,11,3)) PERSISTED,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.ShipmentsBoxes] PRIMARY KEY CLUSTERED 
([ShipID] ASC, [PackCode] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ShipmentsBoxes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[ShipmentsBoxes] ADD CONSTRAINT [DF_ShipmentsBoxes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Alter Table [log].[ShipmentsBoxes] With Check
	Add Constraint [FK_log.ShipmentsBoxes_Shipments] Foreign Key ([ShipID])
	References [log].[Shipments] ([ShipID])
	On Delete Cascade
GO

CREATE TABLE [log].[ShipmentsReEnt](
	[ShipID] [log].[ShipID] NOT NULL,
	[PackCode] [char](13) NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.ShipmentsReEnt] PRIMARY KEY CLUSTERED 
([ShipID] ASC, [PackCode] ASC, [Note] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ShipmentsReEnt] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[ShipmentsReEnt] ADD CONSTRAINT [DF_ShipmentsReEnt_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Alter Table [log].[ShipmentsReEnt] With Check
	Add Constraint [FK_log.ShipmentsReEnt_Shipments] Foreign Key ([ShipID])
	References [log].[Shipments] ([ShipID])
	On Delete Cascade
GO