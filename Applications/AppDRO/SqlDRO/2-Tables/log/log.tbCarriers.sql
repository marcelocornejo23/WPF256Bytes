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
	[Incomes] [tinyint] NOT NULL default(1),
	[PickupTime] [gen].[Hour] NOT NULL,
	[PickupRequest] [bit] NOT NULL,
	[PickupTimeStop] [bit] NOT NULL default(0),
	[DCarrierZoneID] [log].[CarrierZoneID] NOT NULL,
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