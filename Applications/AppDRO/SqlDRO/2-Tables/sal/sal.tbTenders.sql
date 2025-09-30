IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salTenders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salTenders]'))
	DROP INDEX [IX_salTenders_ID_PERIOD_COLUMNS] ON [his].[salTenders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salTendersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salTendersDetail]'))
	DROP INDEX [IX_salTendersDetail_ID_PERIOD_COLUMNS] ON [his].[salTendersDetail]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salTendersDatAdc_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salTendersDatAdc]'))
	DROP INDEX [IX_salTendersDatAdc_ID_PERIOD_COLUMNS] ON [his].[salTendersDatAdc]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salTendersDatCos_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salTendersDatCos]'))
	DROP INDEX [IX_salTendersDatCos_ID_PERIOD_COLUMNS] ON [his].[salTendersDatCos]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TendersDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[TendersDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[TendersDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TendersDatAdc' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[TendersDatAdc] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[TendersDatAdc]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TendersDatCos' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[TendersDatCos] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[TendersDatCos]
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
	WHERE TABLE_NAME = 'salTendersDatAdc' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salTendersDatAdc]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salTendersDatCos' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salTendersDatCos]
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
	[QtyItems] [int] NOT NULL Default(0),
	[FDiscount] [bit] NOT NULL Default(0),
	[DiscountG] [smallmoney] NOT NULL Default(0),
	[TemplateID] [sal].[TemplateID] NOT NULL Default(3),
	[TenderTypeID] [sal].[TenderTypeID] NOT NULL,	
	[TenderNum] [varchar](20) NOT NULL,
	[TenDate] [date] NOT NULL,
	[TenHour] [char](5) NOT NULL DEFAULT(''),
	[PriceQPed] [bit] NOT NULL Default(0),
	[PriceUnit] [bit] NOT NULL Default(1),
	[DaysBid] [int] NOT NULL DEFAULT(0),
	[DaysDis] [int] NOT NULL DEFAULT(0),
	[Expediente] [varchar](20) NOT NULL Default(''),
	[PurchaseOrder] [varchar](20) NOT NULL Default(''),
	[Priority] [tinyint] NOT NULL DEFAULT(0),
	[PerUtiMin] [smallmoney] NOT NULL DEFAULT(0),
	[PerUtiSug] [gen].[Disc1] NOT NULL DEFAULT(0),
	[PerUtiVar] [gen].[Disc1] NOT NULL DEFAULT(0),
	[PerUtiApl] [bit] NOT NULL DEFAULT(0),
	[AmountGar] [money] NOT NULL DEFAULT(0),
	[AmountSel] [money] NOT NULL DEFAULT(0),
	[AmountPli] [money] NOT NULL DEFAULT(0),
	[NoteHeader] [gen].[Note],
	[NoteFooter] [gen].[Note],
	[NoteDispatch] [gen].[Note],
	[NoteInvoice] [gen].[Note],
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Clipper] [bit] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_sal.Tenders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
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
	[ItemAlt] [char](1) NOT NULL default(''),
	[ItemSup] [bit] NOT NULL default(0),
	[ItemCos] [bit] NOT NULL default(0),
	[ItemGan] [bit] NOT NULL default(0),
	[DrugID] [alf].[DrugID] NOT NULL,
	[DosageID] [alf].[DosageID] NOT NULL,
	[MUnitID] [alf].[MunitID] NOT NULL,
	[Power] [alf].[Power] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[Units] [int] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL Default(''),
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc1] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[PriceUnit] [bit] NOT NULL Default(0),
	[FixPrice] [bit] NOT NULL Default(0),
	[PerUti] [gen].[Disc1] NOT NULL,
	[UnitPCost] [money] NOT NULL,
	[QtyOrd] [int] NOT NULL,
	[QtyTen] [int] NOT NULL,
	[QtyPur] [int] NOT NULL Default(0),
	[Note] [gen].[Note],
	[ProdCliID] [pro].[ProductID] NOT NULL,
	[ProdCliName] [varchar](30) NOT NULL default(''),
 CONSTRAINT [PK_sal.TendersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [DrugID] ASC, [Power] ASC,
		[MUnitID] ASC, [DosageID] ASC, [ProductID] ASC, [Item]  ASC, [ItemAlt] ASC, [ProdCliID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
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


CREATE TABLE [sal].[TendersDatAdc](
	[DocID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[ItemAlt] [char](1) NOT NULL default(''),
	[ProductID] [pro].[ProductID] NOT NULL,
	[AlfPre] [money] NOT NULL,
	[AlfFec] [date] NULL,
	[AlfUpd] [char](1) NOT NULL default(''),
	[AlfLab] [char](1) NOT NULL default(''),
	[LabPre] [money] NOT NULL,
	[LabFec] [date] NULL,
	[PurDe1] [gen].[Disc1] NOT NULL,
	[PurDe2] [gen].[Disc1] NOT NULL,
	[PurDe3] [gen].[Disc1] NOT NULL,
	[PurFec] [date] NULL,
	[FecCos] [date] NULL,
	[ErpCos] [char](1) NOT NULL default(''),
	[ErpFec] [date] NULL,
	[BasCoc] [money] NOT NULL,
	[ActCoc] [char](1) NOT NULL default(''),
	[FecCoc] [date] NULL,
	[CtrlNo] [bit] NOT NULL default(0),
	[AdjPre] [gen].[Disc1] NOT NULL,
	[PreBas] [money] NOT NULL,
	[PreFec] [date] NULL,
	[LicCos] [money] NOT NULL,
	[SugCos] [money] NOT NULL,
	[SugUti] [gen].[Disc1] NOT NULL,
	[SugPre] [money] NOT NULL,
 CONSTRAINT [PK_sal.TendersDatAdc] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [Item] ASC, [ItemAlt] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[TendersDatAdc]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[TendersDatAdc]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salTendersDatAdc))   
GO

CREATE NONCLUSTERED INDEX IX_salTendersDatAdc_ID_PERIOD_COLUMNS   
   ON his.salTendersDatAdc (ValidFrom, ValidTo, DocID, Item, ItemAlt, ProductID);   
GO

CREATE TABLE [sal].[TendersDatCos](
	[DocID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[ItemAlt] [char](1) NOT NULL default(''),
	[ProductID] [pro].[ProductID] NOT NULL,
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc1] NOT NULL,
	[AlfPre] [money] NOT NULL,
	[AlfFec] [date] NULL,
	[AlfUpd] [char](1) NOT NULL default(''),
	[AlfLab] [char](1) NOT NULL default(''),
	[LabPre] [money] NOT NULL,
	[LabFec] [date] NULL,
	[PurDe1] [gen].[Disc1] NOT NULL,
	[PurDe2] [gen].[Disc1] NOT NULL,
	[PurDe3] [gen].[Disc1] NOT NULL,
	[PurFec] [date] NULL,
	[FecCos] [date] NULL,
	[ErpCos] [char](1) NOT NULL default(''),
	[ErpFec] [date] NULL,
	[BasCoc] [money] NOT NULL,
	[ActCoc] [char](1) NOT NULL default(''),
	[FecCoc] [date] NULL,
	[PreBas] [money] NOT NULL,
	[PreFec] [date] NULL,
	[LicCos] [money] NOT NULL,
	[SugCos] [money] NOT NULL,
 CONSTRAINT [PK_sal.TendersDatCos] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [Item] ASC, [ItemAlt] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[TendersDatCos]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[TendersDatCos]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salTendersDatCos))   
GO

CREATE NONCLUSTERED INDEX IX_salTendersDatCos_ID_PERIOD_COLUMNS   
   ON his.salTendersDatCos (ValidFrom, ValidTo, DocID, Item, ItemAlt, ProductID);   
GO

Create Or Alter Trigger [sal].[fdTenders] On [sal].[Tenders] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[TendersDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[TendersDatAdc] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[TendersDatCos] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
