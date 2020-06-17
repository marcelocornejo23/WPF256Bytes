IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_logCarrierCoverage_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[logCarrierCoverage]'))
	DROP INDEX [IX_logCarrierCoverage_ID_PERIOD_COLUMNS] ON [his].[logCarrierCoverage]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CarrierCoverage' AND TABLE_SCHEMA = 'log')
	BEGIN
		ALTER TABLE [log].[CarrierCoverage] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [log].[CarrierCoverage]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'logCarrierCoverage' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[logCarrierCoverage]
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CarrierCoverage' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[CarrierCoverage]
GO

CREATE TABLE [log].[CarrierCoverage](
	[CarrierID] [log].[CarrierID] NOT NULL,
	[CarrierZoneID] [log].[CarrierZoneID] NOT NULL,
	[EntityType] [char](1) NOT NULL,
	[EntityID] [int] NOT NULL,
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
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.CarrierCoverage] PRIMARY KEY CLUSTERED 
(	[CarrierID] ASC, [CarrierZoneID] ASC, [EntityType] ASC, [EntityID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.CarrierCoverage] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[CarrierCoverage] ADD CONSTRAINT [DF_CarrierCoverage_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [log].[CarrierCoverage]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [log].[CarrierCoverage]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logCarrierCoverage))   
GO

CREATE NONCLUSTERED INDEX IX_logCarrierCoverage_ID_PERIOD_COLUMNS   
   ON his.logCarrierCoverage (ValidFrom, ValidTo, CarrierID, CarrierZoneID, EntityType, EntityID);   
GO
