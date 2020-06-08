IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_logCarriers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[logCarrierZones]'))
	DROP INDEX [IX_logCarriers_ID_PERIOD_COLUMNS] ON [his].[logCarriers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CarrierZones' AND TABLE_SCHEMA = 'log')
	BEGIN
		ALTER TABLE [log].[CarrierZones] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [log].[CarrierZones]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'logCarrierZones' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[logCarrierZones]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CarrierZones' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[CarrierZones]
GO

CREATE TABLE [log].[CarrierZones](
	[CarrierZoneID] [log].[CarrierZoneID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[Active] [dbo].[Active],
	[OrdNum] [tinyint] NOT NULL DEFAULT(0),
	[DeliveryHour] [tinyint] NOT NULL DEFAULT(0),
	[PickupTime] [gen].[Hour] NOT NULL DEFAULT(''),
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

ALTER TABLE [log].[CarrierZones]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [log].[CarrierZones]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logCarrierZones))   
GO

CREATE NONCLUSTERED INDEX IX_logCarrierZones_ID_PERIOD_COLUMNS   
   ON his.logCarrierZones (ValidFrom, ValidTo, CarrierZoneID);   
GO
