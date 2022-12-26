IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salTenders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salTenders]'))
	DROP INDEX [IX_salTenders_ID_PERIOD_COLUMNS] ON [his].[salTenders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salTendersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salTendersDetail]'))
	DROP INDEX [IX_salTendersDetail_ID_PERIOD_COLUMNS] ON [his].[salTendersDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TendersDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[TendersDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[TendersDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Tenders' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Tenders] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Tenders]
	END
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salTendersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salTendersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salTenders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salTenders]
GO

CREATE TABLE [sal].[Tenders](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('LI'),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustInvID] [sal].[CustomerID] NOT NULL,	
	[CustPayID] [sal].[CustomerID] NOT NULL,	
	[SPersonID] [sal].[SPersonID] NOT NULL default(0),
	[StockID] [sto].[StockID] NOT NULL default(1),
	[PayTypeID] [acc].[PayTypeID] NOT NULL Default(0),
	[DaysDue] [int] NOT NULL Default(0),
	[PayMethID] [acc].[PayMethID] NOT NULL,
	[DaysVal] [int] NOT NULL Default(0),
	[FixPrice] [tinyint] NOT NULL Default(1),
	[DecPrice] [tinyint] NOT NULL Default(2),
	[QtyFracc] [tinyint] NOT NULL Default(1),
	[FDiscount] [bit] NOT NULL Default(0),
	[DiscountG] [smallmoney] NOT NULL Default(0),
	[TemplateID] [sal].[TemplateID] NOT NULL Default(3),
	[TenderTypeID] [sal].[TenderTypeID] NOT NULL,	
	[TenderNum] [varchar](20) NOT NULL,
	[TenDate] [date] NOT NULL,
	[PriceUnit] [bit] NOT NULL Default(1),
	[OpeDate] [date] NOT NULL,
	[OpeHour] [char](5) NOT NULL,
	[DaysBid] [int] NOT NULL,
	[DaysDis] [int] NOT NULL,
	[Expediente] [varchar](20) NOT NULL Default(''),
	[PurchaseOrder] [varchar](20) NOT NULL Default(''),
	[Priority] [tinyint] NOT NULL DEFAULT(0),
	[AmountGar] [money] NOT NULL,
	[AmountSel] [money] NOT NULL,
	[AmountPli] [money] NOT NULL,
	[NoteHeader] [gen].[Note],
	[NoteFooter] [gen].[Note],
	[NoteDispatch] [gen].[Note],
	[NoteInvoice] [gen].[Note],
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
 CONSTRAINT [PK_sal.Tenders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Tenders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Tenders] ADD CONSTRAINT [DF_Tenders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Tenders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Tenders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salTenders))   
GO

CREATE NONCLUSTERED INDEX IX_salTenders_ID_PERIOD_COLUMNS   
   ON his.salTenders (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sal].[TendersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[DrugID] [alf].[DrugID] NOT NULL,
	[DosageID] [alf].[DosageID] NOT NULL,
	[MUnitID] [alf].[MunitID] NOT NULL,
	[Power] [alf].[Power] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL Default(''),
	[SubItem] [int] NOT NULL default(0),
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[PriceUnit] [bit] NOT NULL Default(0),
	[FixPrice] [bit] NOT NULL Default(0),
	[UnitPCost] [money] NOT NULL,
	[AverageCost] [money] NOT NULL,
	[QtyOrd] [int] NOT NULL,
	[QtyTen] [int] NOT NULL,
	[Note] [gen].[Note],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.TendersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [DrugID] ASC, [Power] ASC,
		[MUnitID] ASC, [DosageID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.TendersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[TendersDetail] ADD CONSTRAINT [DF_TendersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[TendersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[TendersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salTendersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salTendersDetail_ID_PERIOD_COLUMNS   
   ON his.salTendersDetail (ValidFrom, ValidTo, DocID, Item, ProductID);   
GO
