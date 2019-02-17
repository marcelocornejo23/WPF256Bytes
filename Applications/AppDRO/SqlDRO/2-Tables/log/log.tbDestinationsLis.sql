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
	[DestinationID] [log].[DestinationID] IDENTITY(1,1) NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[DSat] [bit] NOT NULL,
	[CDay] [bit] NOT NULL,
	[CFri] [bit] NOT NULL,
	[CSat] [bit] NOT NULL,
	[DeliveryHour] [tinyint] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.DestinationsLis] PRIMARY KEY CLUSTERED 
([DestinationID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.DestinationsLisCityCarrier] UNIQUE NONCLUSTERED 
(	[CityID] ASC, [CarrierID] ASC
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

CREATE TABLE [log].[DestinationsExc](
	[CarrierID] [log].[CarrierID] NOT NULL,
	[ProvinceID] [gen].[ProvinceID] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[LogType] [log].[LogType] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[EntityID] [int] NOT NULL,
	[LogAgentID] [int] NOT NULL,
	[Priority] [tinyint] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[Active] [dbo].[Active],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.DestinationsExc] PRIMARY KEY CLUSTERED 
([CarrierID] ASC, [ProvinceID] ASC, [CityID] ASC, 
	[LogType] ASC, [InvTypeID] ASC, [LogAgentID] ASC, 
	[Priority] ASC, [ColdType] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.DestinationsExc] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[DestinationsExc] ADD CONSTRAINT [DF_DestinationsExc_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [log].[DestinationsExc]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [log].[DestinationsExc]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logDestinationsExc))   
GO

CREATE NONCLUSTERED INDEX IX_logDestinationsExc_ID_PERIOD_COLUMNS   
   ON his.logDestinationsExc (ValidFrom, ValidTo, CarrierID, ProvinceID, CityID, LogType, InvTypeID, LogAgentID, Priority, ColdType);   
GO
