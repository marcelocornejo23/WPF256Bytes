IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.CarrierZonesDetail_CarrierZones')
	ALTER TABLE [log].[CarrierZonesDetail] DROP CONSTRAINT [FK_log.CarrierZonesDetail_CarrierZones]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CarrierZonesDetail' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[CarrierZonesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CarrierZones' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[CarrierZones]
GO

CREATE TABLE [log].[CarrierZones](
	[CarrierZoneID] [log].[CarrierZoneID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[Active] [dbo].[Active],
	[DeliveryHour] [tinyint] NOT NULL,
	[PickupTime] [gen].[Hour] NOT NULL,
	[ZonDefault] [bit] NOT NULL DEFAULT(0),
	[Consolidado] [bit] NOT NULL DEFAULT(0),
	[Note] [gen].[Note] NOT NULL,
	[InvTypeID] [int] NOT NULL DEFAULT(0),
	[CustomerID] [int] NOT NULL DEFAULT(0),
	[DMon] [bit] NOT NULL DEFAULT (1),
	[DTue] [bit] NOT NULL DEFAULT (1),
	[DWed] [bit] NOT NULL DEFAULT (1),
	[DThu] [bit] NOT NULL DEFAULT (1),
	[DFri] [bit] NOT NULL DEFAULT (1),
	[DSat] [bit] NOT NULL DEFAULT (1),
	[CDay] [bit] NOT NULL DEFAULT (1),
	[CFri] [bit] NOT NULL DEFAULT (0),
	[CSat] [bit] NOT NULL DEFAULT (0),
	[DeliveryPayment] [bit] NOT NULL DEFAULT (0),
	[LargeVolumes] [bit] NOT NULL DEFAULT(0),
	[HighValue] [bit] NOT NULL DEFAULT (0),
	[Fragile] [bit] NOT NULL DEFAULT(0),
	[DevOrders] [bit] NOT NULL DEFAULT (0),
	[Documents] [bit] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.CarrierZones] PRIMARY KEY CLUSTERED 
([CarrierZoneID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.CarrierZonesName] UNIQUE NONCLUSTERED 
(	[CarrierZoneID] ASC, [Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.CarrierZones] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[CarrierZones] ADD CONSTRAINT [DF_CarrierZones_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [log].[CarrierZonesDetail](
	[CarrierZoneID] [log].[CarrierZoneID] NOT NULL,
	[ProvinceID] [tinyint] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[LogType] [log].[LogType] NOT NULL,
	[LogAgentID] [int] NOT NULL,
	[RouteOrd] [tinyint] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.CarrierZonesDetail] PRIMARY KEY CLUSTERED 
([CarrierZoneID] ASC, [ProvinceID] ASC, [CityID] ASC, [LogType] ASC, [LogAgentID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.CarrierZonesDetail] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[CarrierZonesDetail] ADD CONSTRAINT [DF_CarrierZonesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Alter Table [log].[CarrierZonesDetail] With Check
	Add Constraint [FK_log.CarrierZonesDetail_CarrierZones] Foreign Key ([CarrierZoneID])
	References [log].[CarrierZones] ([CarrierZoneID])
	On Delete Cascade
GO