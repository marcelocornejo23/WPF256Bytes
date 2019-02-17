IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Boxes' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[Boxes]
GO

CREATE TABLE [log].[Boxes](
	[BoxID] [log].[BoxID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](30) NOT NULL,
	[BoxTypeID] [log].[BoxTypeID] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[Cold] [bit] NOT NULL,
	[SizeHeight] [int] NOT NULL DEFAULT (0),
	[SizeLength] [int] NOT NULL DEFAULT (0),
	[SizeWeight] [int] NOT NULL DEFAULT (0),
	[SizeWidth] [int] NOT NULL DEFAULT (0),
	[ProductID] [pro].[ProductID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.Boxes] PRIMARY KEY CLUSTERED 
([BoxID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.Boxes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[Boxes] ADD CONSTRAINT [DF_Boxes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BoxTypes' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[BoxTypes]
GO

CREATE TABLE [log].[BoxTypes](
	[BoxTypeID] [log].[BoxTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.BoxTypes] PRIMARY KEY CLUSTERED 
([BoxTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.BoxTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[BoxTypes] ADD CONSTRAINT [DF_BoxTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_logCarriers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[logCarriers]'))
	DROP INDEX [IX_logCarriers_ID_PERIOD_COLUMNS] ON [his].[logCarriers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Carriers' AND TABLE_SCHEMA = 'log')
	BEGIN
		ALTER TABLE [log].[Carriers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [log].[Carriers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'logCarriers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[logCarriers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Carriers' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[Carriers]
GO

CREATE TABLE [log].[Carriers](
	[CarrierID] [log].[CarrierID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[ShortName] [varchar](20) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[OwnCarrier] [bit] NOT NULL,
	[DirDispatch] [bit] NOT NULL,
	[DCarrierID] [log].[CarrierID] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[AddressStreet] [gen].[AddressStreet] NOT NULL,
	[AddressNumber] [gen].[AddressNumber] NOT NULL,
	[AddressFloor] [gen].[AddressFloor] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[Email] [gen].[Email] NOT NULL,
	[Phone] [gen].[Phone] NOT NULL,
	[Fax] [gen].[Fax] NOT NULL,
	[Contact] [gen].[Contact] NOT NULL,
	[Schedule] [gen].[Schedule] NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[DeliveryHour] [tinyint] NOT NULL,
	[PickupTime] [gen].[Hour] NOT NULL,
	[PickupRequest] [bit] NOT NULL,
	[DeliveryPayment] [bit] NOT NULL DEFAULT (0),
	[DMon] [bit] NOT NULL DEFAULT (1),
	[DTue] [bit] NOT NULL DEFAULT (1),
	[DWed] [bit] NOT NULL DEFAULT (1),
	[DThu] [bit] NOT NULL DEFAULT (1),
	[DFri] [bit] NOT NULL DEFAULT (1),
	[DSat] [bit] NOT NULL DEFAULT (1),
	[CDay] [bit] NOT NULL DEFAULT (1),
	[CFri] [bit] NOT NULL DEFAULT (0),
	[CSat] [bit] NOT NULL DEFAULT (0),
	[CBox] [bit] NOT NULL DEFAULT (1),
	[SignDispatchNotes] [bit] NOT NULL DEFAULT(1),
	[LargeVolumes] [bit] NOT NULL DEFAULT(0),
	[ShipFileEmail] [varchar](250),
	[ShipFileEsp] [bit] NOT NULL DEFAULT (0),
	[ShipFileTxt] [bit] NOT NULL DEFAULT (0),
	[ShipFileXls] [bit] NOT NULL DEFAULT (0),
	[ShipFilePdf] [bit] NOT NULL DEFAULT (0),
	[ShipFileZip] [bit] NOT NULL DEFAULT (0),
	[ShipTxtHeader] [bit] NOT NULL DEFAULT (0),
	[ShipTxtSchema] [bit] NOT NULL DEFAULT (0),
	[ShipTxtFixed] [bit] NOT NULL DEFAULT (0),
	[ShipTxtSeparator] [char](1) NOT NULL DEFAULT (''),
	[PanelGroupID] [gen].[PanelGroupID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.Carriers] PRIMARY KEY CLUSTERED 
([CarrierID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_log.Carriers] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.Carriers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[Carriers] ADD CONSTRAINT [DF_Carriers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [log].[Carriers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [log].[Carriers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logCarriers))   
GO

CREATE NONCLUSTERED INDEX IX_logCarriers_ID_PERIOD_COLUMNS   
   ON his.logCarriers (ValidFrom, ValidTo, CarrierID);   
GO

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
	[ZonDefault] [bit] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[PickupTime] [gen].[Hour] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.CarrierZones] PRIMARY KEY CLUSTERED 
([CarrierZoneID] ASC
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
	[ProvinceID] [gen].[ProvinceID] NOT NULL,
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

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_logDeliveryNotesDocs_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[logDeliveryNotesDocs]'))
	DROP INDEX [IX_logDeliveryNotesDocs_ID_PERIOD_COLUMNS] ON [his].[logDeliveryNotesDocs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DeliveryNotesDocs' AND TABLE_SCHEMA = 'log')
	BEGIN
		ALTER TABLE [log].[DeliveryNotesDocs] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [log].[DeliveryNotesDocs]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'logDeliveryNotesDocs' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[logDeliveryNotesDocs]
GO
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_logDeliveryNotes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[logDeliveryNotes]'))
	DROP INDEX [IX_logDeliveryNotes_ID_PERIOD_COLUMNS] ON [his].[logDeliveryNotes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DeliveryNotes' AND TABLE_SCHEMA = 'log')
	BEGIN
		ALTER TABLE [log].[DeliveryNotes] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [log].[DeliveryNotes]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'logDeliveryNotes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[logDeliveryNotes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DeliveryNotesDocs' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[DeliveryNotesDocs]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DeliveryNotes' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[DeliveryNotes]
GO

CREATE TABLE [log].[DeliveryNotes](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[Doc] [gen].[Doc] NOT NULL default('DN'),
	[Destination] [varchar](100) NOT NULL,
	[AddressStreet] [gen].[AddressStreet] NOT NULL,
	[AddressNumber] [gen].[AddressNumber] NOT NULL,
	[AddressFloor] [gen].[AddressFloor] NOT NULL,
	[AddressNote] [gen].[AddressNote] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(5),
	[SignDispatchNotes] [bit] NOT NULL DEFAULT(0),
	[DeliveryPayment] [bit] NOT NULL DEFAULT(0),
	[Priority] [tinyint] NOT NULL,
	[NotDispatch] [bit] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL DEFAULT(1),
	[LargeVolume] [bit] NOT NULL DEFAULT(0),
	[FixCarrier] [bit] NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[PackID] [log].[PackID] NOT NULL DEFAULT(0),
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[ShipDate] [datetime] NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.DeliveryNotes] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.DeliveryNotes] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[DeliveryNotes] ADD CONSTRAINT [DF_DeliveryNotes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [log].[DeliveryNotes]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [log].[DeliveryNotes]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logDeliveryNotes))   
GO

CREATE NONCLUSTERED INDEX IX_logDeliveryNotes_ID_PERIOD_COLUMNS   
   ON his.logDeliveryNotes (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [log].[DeliveryNotesDocs](
	[DocID] [gen].[DocID],
	[Doc] [gen].[Doc] NOT NULL,
	[OrdID] [gen].[DocID],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.DeliveryNotesDocs] PRIMARY KEY CLUSTERED 
([DocID] ASC, [OrdID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.DeliveryNotesDocs] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[DeliveryNotesDocs] ADD CONSTRAINT [DF_DeliveryNotesDocs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [log].[DeliveryNotesDocs]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [log].[DeliveryNotesDocs]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.logDeliveryNotesDocs))   
GO

CREATE NONCLUSTERED INDEX IX_logDeliveryNotesDocs_ID_PERIOD_COLUMNS   
   ON his.logDeliveryNotesDocs (ValidFrom, ValidTo, DocID, OrdID);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DeliveryPersons' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[DeliveryPersons]
GO

CREATE TABLE [log].[DeliveryPerson](
	[DPersonID] [log].[DPersonID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.DeliveryPerson] PRIMARY KEY CLUSTERED 
([DPersonID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_log.DeliveryPerson] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.DeliveryPerson] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[DeliveryPerson] ADD CONSTRAINT [DF_DeliveryPerson_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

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

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.PreDispatchsBoxes_Packages')
	ALTER TABLE [log].[PreDispatchsBoxes] DROP CONSTRAINT [FK_log.PreDispatchsBoxes_Packages]
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.PreDispatchsReEnt_Packages')
	ALTER TABLE [log].[PreDispatchsReEnt] DROP CONSTRAINT [FK_log.PreDispatchsReEnt_Packages]
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.PackagesBoxes_Packages')
	ALTER TABLE [log].[PackagesBoxes] DROP CONSTRAINT [FK_log.PackagesBoxes_Packages]
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.PackagesDetail_Packages')
	ALTER TABLE [log].[PackagesDetail] DROP CONSTRAINT [FK_log.PackagesDetail_Packages]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PackagesBoxes' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[PackagesBoxes]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PackagesDetail' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[PackagesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Packages' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[Packages]
GO

CREATE TABLE [log].[Packages](
	[PackID] [log].[PackID] IDENTITY(1,1) NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[ServiceTypeID] [log].[ServiceTypeID] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL,
	[Boxes] [log].[Boxes] NOT NULL,
	[BoxGeneric] [bit] NOT NULL DEFAULT(0),
	[EntityName] [varchar](60) NOT NULL,
	[LogAgentID] [int] NOT NULL,
	[LogAgentName] [varchar](60) NOT NULL,
	[Address] [varchar](100) NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[AddressNote] [gen].[AddressNote] NOT NULL,
	[Priority] [tinyint] NOT NULL,
	[DeliveryPayment] [bit] NOT NULL,
	[NotDispatch] [bit] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[LargeVolume] [bit] NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[State] [gen].[State] NOT NULL,
	[ReEntry] [tinyint] NOT NULL Default(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.Packages] PRIMARY KEY CLUSTERED 
([PackID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.Packages] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[Packages] ADD CONSTRAINT [DF_Packages_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [log].[PackagesDetail](
	[PackID] [log].[PackID] NOT NULL,
	[SendID] [gen].[DocID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.PackagesDetail] PRIMARY KEY CLUSTERED 
([PackID] ASC, [SendID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.PackagesDetail] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[PackagesDetail] ADD CONSTRAINT [DF_PackagesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Alter Table [log].[PackagesDetail] With Check
	Add Constraint [FK_log.PackagesDetail_Packages] Foreign Key ([PackID])
	References [log].[Packages] ([PackID])
	On Delete Cascade
GO

CREATE TABLE [log].[PackagesBoxes](
	[PackID] [log].[PackID] NOT NULL,
	[BoxNum] [log].[BoxNum] NOT NULL,
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[BoxID] [log].[BoxID] NOT NULL DEFAULT(0),
	[Weight] [int] NOT NULL DEFAULT (0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.PackagesBoxes] PRIMARY KEY CLUSTERED 
([PackID] ASC, [BoxNum] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.PackagesBoxes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[PackagesBoxes] ADD CONSTRAINT [DF_PackagesBoxes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Alter Table [log].[PackagesBoxes] With Check
	Add Constraint [FK_log.PackagesBoxes_Packages] Foreign Key ([PackID])
	References [log].[Packages] ([PackID])
	On Delete Cascade
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PanelGroups' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[PanelGroups]
GO

CREATE TABLE [log].[PanelGroups](
	[PanelGroupID] [gen].[PanelGroupID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](40) NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.PanelGroups] PRIMARY KEY CLUSTERED 
([PanelGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.PanelGroups] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[PanelGroups] ADD CONSTRAINT [DF_PanelGroups_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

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

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.ReEntriesBoxes_ReEntries')
	ALTER TABLE [log].[ReEntriesBoxes] DROP CONSTRAINT [FK_log.ReEntriesBoxes_ReEntries]
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_log.ReEntriesReEnt_ReEntries')
	ALTER TABLE [log].[ReEntriesReEnt] DROP CONSTRAINT [FK_log.ReEntriesReEnt_ReEntries]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ReEntriesBoxes' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[ReEntriesBoxes]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ReEntriesReEnt' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[ReEntriesReEnt]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ReEntries' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[ReEntries]
GO

CREATE TABLE [log].[ReEntries](
	[REntID] [log].[REntID] IDENTITY(1,1) NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.ReEntries] PRIMARY KEY CLUSTERED 
([RentID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ReEntries] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[ReEntries] ADD CONSTRAINT [DF_ReEntries_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [log].[ReEntriesBoxes](
	[REntID] [log].[REntID] NOT NULL,
	[PackCode] [char](13) NOT NULL,
	[ShipID] [log].[ShipID] NOT NULL,
	[ShipDate] [datetime] NOT NULL,
	[PackID] As Convert(int,substring(PackCode,2,9)) PERSISTED,
	[BoxNum] As Convert(int,substring(PackCode,11,3)) PERSISTED,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.ReEntriesBoxes] PRIMARY KEY CLUSTERED 
([REntID] ASC, [PackCode] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ReEntriesBoxes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[ReEntriesBoxes] ADD CONSTRAINT [DF_ReEntriesBoxes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Alter Table [log].[ReEntriesBoxes] With Check
	Add Constraint [FK_log.ReEntriesBoxes_Packages] Foreign Key ([REntID])
	References [log].[ReEntries] ([REntID])
	On Delete Cascade
GO

CREATE TABLE [log].[ReEntriesReEnt](
	[REntID] [log].[REntID] NOT NULL,
	[PackCode] [char](13) NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.ReEntriesReEnt] PRIMARY KEY CLUSTERED 
([REntID] ASC, [PackCode] ASC, [Note] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ReEntriesReEnt] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[ReEntriesReEnt] ADD CONSTRAINT [DF_ReEntriesReEnt_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Alter Table [log].[ReEntriesReEnt] With Check
	Add Constraint [FK_log.ReEntriesReEnt_Packages] Foreign Key ([REntID])
	References [log].[ReEntries] ([REntID])
	On Delete Cascade
GO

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

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ServiceTypesCarr' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[ServiceTypesCarr]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ServiceTypes' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[ServiceTypes]
GO

CREATE TABLE [log].[ServiceTypes](
	[ServiceTypeID] [log].[ServiceTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[ServiceCode] [varchar](10) NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[Urgent] [bit] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.ServiceTypes] PRIMARY KEY CLUSTERED 
([ServiceTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ServiceTypes_ServiceCode] UNIQUE NONCLUSTERED 
(	[ServiceCode] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ServiceTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[ServiceTypes] ADD CONSTRAINT [DF_ServiceTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [log].[ServiceTypesCarr](
	[CarrierID] [log].[CarrierID] NOT NULL,
	[ServiceTypeID] [log].[ServiceTypeID] NOT NULL,
	[ServiceCode] [varchar](10) NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.ServiceTypesCarr] PRIMARY KEY CLUSTERED 
([CarrierID] ASC ,[ServiceTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ServiceTypesCarr] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[ServiceTypesCarr] ADD CONSTRAINT [DF_ServiceTypesCarr_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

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

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ShipTypes' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [log].[ShipTypes]
GO

CREATE TABLE [log].[ShipTypes](
	[ShipTypeID] [log].[ShipTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](40) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.ShipTypes] PRIMARY KEY CLUSTERED 
([ShipTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_log.ShipTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [log].[ShipTypes] ADD CONSTRAINT [DF_ShipTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

