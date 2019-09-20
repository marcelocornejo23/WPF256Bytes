IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purSuppliers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purSuppliers]'))
	DROP INDEX [IX_purSuppliers_ID_PERIOD_COLUMNS] ON [his].[purSuppliers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Suppliers' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Suppliers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Suppliers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purSuppliers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purSuppliers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Suppliers' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Suppliers]
GO

CREATE TABLE [pur].[Suppliers](
	[SupplierID] [pur].[SupplierID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[AdmDoc] [dbo].[Active] NOT NULL,
	[SuppTypeID] [pur].[SuppTypeID] NOT NULL,
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[PayMethID] [acc].[PayMethID] NOT NULL,
	[DaysVal] [int] NOT NULL Default(0),
	[DaysExp] [int] NOT NULL Default(0),
	[DiscExp] [smallmoney] NOT NULL Default(0),
	[DaysFin] [int] NOT NULL Default(0),
	[DiscFin] [smallmoney] NOT NULL Default(0),
	[TaxName] [varchar](50) NOT NULL,
	[CUIT] [acc].[CUIT] NOT NULL,
	[IvaID] [acc].[IvaID] NOT NULL,
	[GciaTypeID] [acc].[GciaTypeID] NOT NULL,
	[GciaInscID] [acc].[GciaInscID] NOT NULL,
	[GciaInsc] [acc].[GciaInsc] NOT NULL,
	[GciaComm] [acc].[GciaComm] NOT NULL,
	[GciaIvaE] [smallmoney] NOT NULL Default(0),
	[GciaIvaM] [smallmoney] NOT NULL Default(0),
	[GciaExcIni] [date] NULL,
	[GciaExcEnd] [date] NULL,
	[GciaExcPer] [smallmoney] NOT NULL Default(0),
	[IngBTypeID] [acc].[IngBTypeID] NOT NULL,
	[IngBInsc] [acc].[IngBInsc] NOT NULL,
	[IngBExcIni] [date] NULL,
	[IngBExcEnd] [date] NULL,
	[IngBExcPer] [smallmoney] NOT NULL Default(0),
	[AccDeuID] [acc].[AccountID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[BankAccount] [fin].[BankAccount] NOT NULL,	
	[CBU] [fin].[CBU] NOT NULL,
	[AddressStreet] [gen].[AddressStreet] NOT NULL,
	[AddressNumber] [gen].[AddressNumber] NOT NULL,
	[AddressFloor] [gen].[AddressFloor] NOT NULL,
	[AddressNote] [gen].[AddressNote] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[Email] [gen].[Email] NOT NULL,
	[Phone] [gen].[Phone] NOT NULL,
	[Fax] [gen].[Fax] NOT NULL,
	[Contact] [gen].[Contact] NOT NULL,
	[Schedule] [gen].[Schedule] NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[Discount1] [smallmoney] NOT NULL Default(0),
	[Discount2] [smallmoney] NOT NULL Default(0),
	[DiscountG] [smallmoney] NOT NULL Default(0),
	[VacationsDateIni] [date] NULL,
	[VacationsDateEnd] [date] NULL,
	[NoteInv] [gen].[Note] NOT NULL,
	[SuppPayID] [pur].[SupplierID] NOT NULL Default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[InvProd] [bit] NOT NULL Default(0),
	[InvTypeID] [tinyint] NOT NULL Default(0),
	[NoteDoc] [gen].[Note] NOT NULL,
	[ATypeID] [snt].[ATypeID] NOT NULL Default(0),
	[Gln] [snt].[Gln] NOT NULL,
	[GlnActive] [dbo].[Active] NOT NULL,
	[Discount3] [smallmoney] NOT NULL Default(0),
	[Discount4] [smallmoney] NOT NULL Default(0),
	[PanelGroupID] [gen].[PanelGroupID] NOT NULL DEFAULT(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.Suppliers] PRIMARY KEY CLUSTERED 
([SupplierID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Suppliers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Suppliers] ADD CONSTRAINT [DF_Suppliers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[Suppliers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Suppliers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purSuppliers))   
GO

CREATE NONCLUSTERED INDEX IX_purSuppliers_ID_PERIOD_COLUMNS   
   ON his.purSuppliers (ValidFrom, ValidTo, SupplierID);   
GO
