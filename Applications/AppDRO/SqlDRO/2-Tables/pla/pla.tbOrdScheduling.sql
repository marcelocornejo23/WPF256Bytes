IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_plaOrdSchedulingDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[plaOrdSchedulingDetail]'))
	DROP INDEX [IX_plaOrdSchedulingDetail_ID_PERIOD_COLUMNS] ON [his].[plaOrdSchedulingDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdSchedulingDetail' AND TABLE_SCHEMA = 'pla')
	BEGIN
		ALTER TABLE [pla].[OrdSchedulingDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pla].[OrdSchedulingDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'plaOrdSchedulingDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[plaOrdSchedulingDetail]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_plaOrdScheduling_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[plaOrdScheduling]'))
	DROP INDEX [IX_plaOrdScheduling_ID_PERIOD_COLUMNS] ON [his].[plaOrdScheduling]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdScheduling' AND TABLE_SCHEMA = 'pla')
	BEGIN
		ALTER TABLE [pla].[OrdScheduling] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pla].[OrdScheduling]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'plaOrdScheduling' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[plaOrdScheduling]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdSchedulingDetail' AND TABLE_SCHEMA = 'pla')
    DROP TABLE  [pla].[OrdSchedulingDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdScheduling' AND TABLE_SCHEMA = 'pla')
    DROP TABLE  [pla].[OrdScheduling]
GO

CREATE TABLE [pla].[OrdScheduling](
	[ScheduleID] [pla].[ScheduleID] IDENTITY(1,1) NOT NULL,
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
 CONSTRAINT [PK_pla.OrdScheduling] PRIMARY KEY CLUSTERED 
([ScheduleID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pla.OrdScheduling] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pla].[OrdScheduling] ADD CONSTRAINT [DF_OrdScheduling_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pla].[OrdScheduling]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pla].[OrdScheduling]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.plaOrdScheduling))   
GO

CREATE NONCLUSTERED INDEX IX_plaOrdScheduling_ID_PERIOD_COLUMNS   
   ON his.plaOrdScheduling (ValidFrom, ValidTo, ScheduleID);   
GO


CREATE TABLE [pla].[OrdSchedulingDetail](
	[ScheduleID] [pla].[ScheduleID] NOT NULL,
	[OrdPrioID] [pla].[OrdPrioID] NOT NULL,
	[Cold] [bit] NOT NULL,
	[CarrierZoneID] [log].[CarrierZoneID] NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pla.OrdSchedulingDetail] PRIMARY KEY CLUSTERED 
([ScheduleID] ASC, [OrdPrioID] ASC, [Cold] ASC, [CarrierZoneID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pla.OrdSchedulingDetail] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pla].[OrdSchedulingDetail] ADD CONSTRAINT [DF_OrdSchedulingDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pla].[OrdSchedulingDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pla].[OrdSchedulingDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.plaOrdSchedulingDetail))   
GO

CREATE NONCLUSTERED INDEX IX_plaOrdSchedulingDetail_ID_PERIOD_COLUMNS   
   ON his.plaOrdSchedulingDetail (ValidFrom, ValidTo, ScheduleID, OrdPrioID, Cold, CarrierZoneID);   
GO
