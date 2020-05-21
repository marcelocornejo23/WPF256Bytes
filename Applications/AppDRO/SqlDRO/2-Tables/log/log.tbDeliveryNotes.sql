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
	[LargeVolumes] [bit] NOT NULL DEFAULT(0),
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
