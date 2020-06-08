IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_logDestinationsExc_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[logDestinationsExc]'))
	DROP INDEX [IX_logDestinationsExc_ID_PERIOD_COLUMNS] ON [his].[logDestinationsExc]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DestinationsExc' AND TABLE_SCHEMA = 'log')
	BEGIN
		ALTER TABLE [log].[DestinationsExc] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [log].[DestinationsExc]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'logDestinationsExc' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[logDestinationsExc]
GO


IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_logDestinationsLis_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[logDestinationsLis]'))
	DROP INDEX [IX_logDestinationsLis_ID_PERIOD_COLUMNS] ON [his].[logDestinationsLis]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DestinationsLis' AND TABLE_SCHEMA = 'log')
	BEGIN
		ALTER TABLE [log].[DestinationsLis] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [log].[DestinationsLis]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'logDestinationsLis' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[logDestinationsLis]
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DestinationsExc' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[DestinationsExc]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DestinationsLis' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[DestinationsLis]
GO

CREATE TABLE [log].[DestinationsLis](
	[CarrierID] [log].[CarrierID] NOT NULL,
	[CarrierZoneID] [log].[CarrierZoneID] NOT NULL,
	[ProvinceID] [gen].[ProvinceID] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[LogAgentID] [int] NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[Active] [dbo].[Active],
	[DeliveryHour] [tinyint] NOT NULL,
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
	[IsCustom] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.DestinationsLis] PRIMARY KEY CLUSTERED 
(	[CarrierID] ASC, [CarrierZoneID] ASC, [ProvinceID] ASC, [CityID] ASC, [LogAgentID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.DestinationsLis] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[DestinationsLis] ADD CONSTRAINT [DF_DestinationsLis_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [log].[DestinationsLis]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [log].[DestinationsLis]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logDestinationsLis))   
GO

CREATE NONCLUSTERED INDEX IX_logDestinationsLis_ID_PERIOD_COLUMNS   
   ON his.logDestinationsLis (ValidFrom, ValidTo, DestinationID);   
GO

