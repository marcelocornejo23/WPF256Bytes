IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.PreDispatchsBoxes_Packages')
	ALTER TABLE [log].[PreDispatchsBoxes] DROP CONSTRAINT [FK_log.PreDispatchsBoxes_Packages]
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.PreDispatchsReEnt_Packages')
	ALTER TABLE [log].[PreDispatchsReEnt] DROP CONSTRAINT [FK_log.PreDispatchsReEnt_Packages]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PreDispatchsBoxes' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[PreDispatchsBoxes]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PreDispatchsReEnt' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[PreDispatchsReEnt]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PreShipments' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[PreShipments]
GO

CREATE TABLE [log].[PreShipments](
	[PackID] [log].[PackID] NOT NULL,
	[DCarrierID] [log].[CarrierID] NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[CarrierZoneID] [log].[CarrierZoneID] NOT NULL,
	[FilUser] [dbo].[UpdUser],
	[FilDate] [dbo].[UpdDate],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.PreShipments] PRIMARY KEY CLUSTERED 
([PackID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.PreShipments] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[PreShipments] ADD CONSTRAINT [DF_PreShipments_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [log].[PreDispatchsBoxes](
	[PackID] [log].[PackID] NOT NULL,
	[PackCode] [char](13) NOT NULL,
	[SendID] As Convert(int,substring(PackCode,2,9)) PERSISTED,
	[BoxNum] As Convert(int,substring(PackCode,11,3)) PERSISTED,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.PreDispatchsBoxes] PRIMARY KEY CLUSTERED 
([PackID] ASC, [PackCode] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.PreDispatchsBoxes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[PreDispatchsBoxes] ADD CONSTRAINT [DF_PreDispatchsBoxes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Alter Table [log].[PreDispatchsBoxes] With Check
	Add Constraint [FK_log.PreDispatchsBoxes_Packages] Foreign Key ([PackID])
	References [log].[Packages] ([PackID])
	On Delete Cascade
GO

CREATE TABLE [log].[PreDispatchsReEnt](
	[PackID] [log].[PackID] NOT NULL,
	[PackCode] [char](13) NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.PreDispatchsReEnt] PRIMARY KEY CLUSTERED 
([PackID] ASC, [PackCode] ASC, [Note] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.PreDispatchsReEnt] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[PreDispatchsReEnt] ADD CONSTRAINT [DF_PreDispatchsReEnt_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Alter Table [log].[PreDispatchsReEnt] With Check
	Add Constraint [FK_log.PreDispatchsReEnt_Packages] Foreign Key ([PackID])
	References [log].[Packages] ([PackID])
	On Delete Cascade
GO
