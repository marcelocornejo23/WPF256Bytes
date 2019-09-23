IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salCustomers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salCustomers]'))
	DROP INDEX [IX_salCustomers_ID_PERIOD_COLUMNS] ON [his].[salCustomers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Customers' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Customers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Customers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salCustomers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salCustomers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Customers' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Customers]
GO

CREATE TABLE [sal].[Customers](
	[CustomerID] [sal].[CustomerID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[AdmDoc] [dbo].[Active],
	[CustTypeID] [sal].[CustTypeID] NOT NULL,
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[PayMethID] [acc].[PayMethID] NOT NULL,
	[DaysVal] [int] NOT NULL Default(0),
	[DaysExp] [int] NOT NULL Default(0),
	[DiscExp] [smallmoney] NOT NULL Default(0),
	[DaysFin] [int] NOT NULL Default(0),
	[DiscFin] [smallmoney] NOT NULL Default(0),
	[SPersonID] [sal].[SPersonID] NOT NULL default(0),
	[PerSale] [smallmoney] NOT NULL default(0),
	[PerPaid] [smallmoney] NOT NULL default(0),
	[TaxName] [varchar](50) NOT NULL,
	[CUIT] [acc].[CUIT] NOT NULL,
	[IvaID] [acc].[IvaID] NOT NULL,
	[GciaTypeID] [acc].[GciaTypeID] NOT NULL,
	[GciaInsc] [acc].[GciaInsc] NOT NULL,
	[IngBTypeID] [acc].[IngBTypeID] NOT NULL,
	[IngBInsc] [acc].[IngBInsc] NOT NULL,
	[AccDeuID] [acc].[AccountID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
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
	[FDiscount] [bit] NOT NULL Default(0),
	[Discount1] [smallmoney] NOT NULL Default(0),
	[Discount2] [smallmoney] NOT NULL Default(0),
	[DiscountG] [smallmoney] NOT NULL Default(0),
	[LimCredCtr] [bit] NOT NULL Default(0),
	[LimCredInv] [money] NOT NULL Default(0),
	[LimCredVal] [money] NOT NULL Default(0),
	[LimCredDay] [int] NOT NULL Default(0),
	[VacationsDateIni] [date] NULL,
	[VacationsDateEnd] [date] NULL,
	[NoteInv] [gen].[Note] NOT NULL,
	[CustPayID] [sal].[CustomerID] NOT NULL Default(0),
	[OwnChecks] [bit] NOT NULL default(1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[InvProd] [bit] NOT NULL Default(0),
	[InvTypeID] [tinyint] NOT NULL Default(0),
	[SManagerID] [int] NOT NULL Default(0),
	[AManagerID] [int] NOT NULL Default(0),
	[PListID] [tinyint] NOT NULL Default(0),
	[FinPrice] [bit] NOT NULL Default(0),
	[DocTypeID] [tinyint] NOT NULL Default(0),
	[RemCopies] [tinyint] NOT NULL Default(0),
	[InvCopies] [tinyint] NOT NULL Default(0),
	[NoteDoc] [gen].[Note] NOT NULL,
	[NoteDel] [gen].[Note] NOT NULL,
	[ATypeID] [snt].[ATypeID] NOT NULL Default(0),
	[Gln] [snt].[Gln] NOT NULL,
	[GlnActive] [dbo].[Active] NOT NULL,
	[Discount3] [smallmoney] NOT NULL Default(0),
	[Discount4] [smallmoney] NOT NULL Default(0),
	[PanelGroupID] [gen].[PanelGroupID] NOT NULL DEFAULT(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Customers] PRIMARY KEY CLUSTERED 
([CustomerID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Customers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Customers] ADD CONSTRAINT [DF_Customers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Customers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Customers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salCustomers))   
GO

CREATE NONCLUSTERED INDEX IX_salCustomers_ID_PERIOD_COLUMNS   
   ON his.salCustomers (ValidFrom, ValidTo, CustomerID);   
GO

