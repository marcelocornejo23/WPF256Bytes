IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purQuoteRequests_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purQuoteRequests]'))
	DROP INDEX [IX_purQuoteRequests_ID_PERIOD_COLUMNS] ON [his].[purQuoteRequests]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purQuoteRequestsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purQuoteRequestsDetail]'))
	DROP INDEX [IX_purQuoteRequestsDetail_ID_PERIOD_COLUMNS] ON [his].[purQuoteRequestsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'QuoteRequestsDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[QuoteRequestsDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[QuoteRequestsDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'QuoteRequests' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[QuoteRequests] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[QuoteRequests]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purQuoteRequestsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purQuoteRequestsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purQuoteRequests' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purQuoteRequests]
GO

CREATE TABLE [pur].[QuoteRequests](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('PC'),
	[StockID] [sto].[StockID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[Priority] [tinyint] NOT NULL DEFAULT(0),
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
	[DesTyp] [gen].[DocTyp] NOT NULL default(''),
	[DesID] [sal].[DesID] NOT NULL Default(0),
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[DaysDue] [int] NOT NULL,
	[PayMethID] [acc].[PayMethID] NOT NULL,
	[DaysVal] [int] NOT NULL Default(0),
	[DiscountG] [smallmoney] NOT NULL Default(0),
	[DecPrice] [tinyint] NOT NULL Default(2),
	[DaysDel] [int] NOT NULL DEFAULT(0),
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
 CONSTRAINT [PK_pur.QuoteRequests] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.QuoteRequests] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[QuoteRequests] ADD CONSTRAINT [DF_QuoteRequests_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[QuoteRequests]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[QuoteRequests]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purQuoteRequests))   
GO

CREATE NONCLUSTERED INDEX IX_purQuoteRequests_ID_PERIOD_COLUMNS   
   ON his.purQuoteRequests (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [pur].[QuoteRequestsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[PriceUnit] [bit] NOT NULL Default(0),
	[QtyOrd] [int] NOT NULL,
	[QtyCot] [int] NOT NULL default(0),
	[Canceled] [bit] NOT NULL default(0),
	[Note] [gen].[Note],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.QuoteRequestsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [ExpDate] ASC,
		[UnitPrice] ASC, [Disc1] ASC, [Disc2] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.QuoteRequestsDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[QuoteRequestsDetail] ADD CONSTRAINT [DF_QuoteRequestsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[QuoteRequestsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[QuoteRequestsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purQuoteRequestsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purQuoteRequestsDetail_ID_PERIOD_COLUMNS   
   ON his.purQuoteRequestsDetail (ValidFrom, ValidTo, DocID, ProductID);   
GO
