IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_logSchedulesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[logSchedulesDetail]'))
	DROP INDEX [IX_logSchedulesDetail_ID_PERIOD_COLUMNS] ON [his].[logSchedulesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SchedulesDetail' AND TABLE_SCHEMA = 'log')
	BEGIN
		ALTER TABLE [log].[SchedulesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [log].[SchedulesDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'logSchedulesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[logSchedulesDetail]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_logSchedules_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[logSchedules]'))
	DROP INDEX [IX_logSchedules_ID_PERIOD_COLUMNS] ON [his].[logSchedules]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Schedules' AND TABLE_SCHEMA = 'log')
	BEGIN
		ALTER TABLE [log].[Schedules] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [log].[Schedules]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'logSchedules' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[logSchedules]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SchedulesDetail' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[SchedulesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Schedules' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[Schedules]
GO

CREATE TABLE [log].[Schedules](
	[ScheduleID] [log].[ScheduleID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[DMon] [bit] NOT NULL,
	[DTue] [bit] NOT NULL,
	[DWed] [bit] NOT NULL,
	[DThu] [bit] NOT NULL,
	[DFri] [bit] NOT NULL,
	[DSat] [bit] NOT NULL,
	[HourIni] [gen].[Hour] NOT NULL,
	[HourEnd] [gen].[Hour] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.Schedules] PRIMARY KEY CLUSTERED 
([ScheduleID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.Schedules] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[Schedules] ADD CONSTRAINT [DF_Schedules_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [log].[Schedules]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [log].[Schedules]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logSchedules))   
GO

CREATE NONCLUSTERED INDEX IX_logSchedules_ID_PERIOD_COLUMNS   
   ON his.logSchedules (ValidFrom, ValidTo, ScheduleID);   
GO


CREATE TABLE [log].[SchedulesDetail](
	[ScheduleID] [log].[ScheduleID] NOT NULL,
	[CarrierZoneID] [log].[CarrierZoneID] NOT NULL,
	[Cold] [bit] NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.SchedulesDetail] PRIMARY KEY CLUSTERED 
([ScheduleID] ASC, [CarrierZoneID] ASC, [Cold] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.SchedulesDetail] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[SchedulesDetail] ADD CONSTRAINT [DF_SchedulesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [log].[SchedulesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [log].[SchedulesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logSchedulesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_logSchedulesDetail_ID_PERIOD_COLUMNS   
   ON his.logSchedulesDetail (ValidFrom, ValidTo, ScheduleID, CarrierZoneID, Cold);   
GO
