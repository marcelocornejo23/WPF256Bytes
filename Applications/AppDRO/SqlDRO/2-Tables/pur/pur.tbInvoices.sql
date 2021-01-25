IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purInvoices_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purInvoices]'))
	DROP INDEX [IX_purInvoices_ID_PERIOD_COLUMNS] ON [his].[purInvoices]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Invoices' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Invoices] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Invoices]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purInvoices' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purInvoices]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Invoices' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Invoices]
GO

CREATE TABLE [pur].[Invoices](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('FC'),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL,
	[DocLet] [gen].[DocLet] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[Trans] [tinyint] NOT NULL,	
	[DocDate] [gen].[DocDate] NOT NULL,
	[DueDate] [gen].[DocDate] NOT NULL,
	[DiscDue] [smallmoney] NOT NULL DEFAULT(0),
	[FinDate] [gen].[DocDate] NOT NULL,
	[DiscFin] [smallmoney] NOT NULL DEFAULT(0),
	[RegDate] [gen].[DocDate] NOT NULL,
	[RecDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[SuppPayID] [pur].[SupplierID] NOT NULL,	
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[PayMethID] [acc].[PayMethID] NOT NULL,
	[DaysVal] [int] NOT NULL Default(0),
	[Amount] [gen].[Amount] NOT NULL,
	[AmountGrav] [gen].[Amount] NOT NULL,	
	[AmountNGra] [gen].[Amount] NOT NULL,	
	[AmountIva] [gen].[Amount] NOT NULL,	
	[IvaTasas] [int] NOT NULL,
	[AmountPIva] [gen].[Amount] NOT NULL,	
	[AmountPIBr] [gen].[Amount] NOT NULL,	
	[AmountPMun] [gen].[Amount] NOT NULL,	
	[AmountIInt] [gen].[Amount] NOT NULL,
	[AmountOTri] [gen].[Amount] NOT NULL,	
	[AmountIFac] [gen].[Amount] NOT NULL,		
	[DiscountG] [smallmoney] NOT NULL DEFAULT(0),
	[DiscFinc] [smallmoney] NOT NULL DEFAULT(0),
	[AmountDiscf] [gen].[Amount] NOT NULL,
	[DocIDDiscf] [gen].[DocID] NOT NULL DEFAULT(0),
	[PurchaseOrder] [gen].[DocNum] NOT NULL DEFAULT(0),
	[GciaTypeID] [acc].[GciaTypeID] NOT NULL,
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[StockID] [sto].[StockID] NOT NULL Default(0),
	[AgentID] [snt].[AgentID] NOT NULL Default(0),
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.Invoices] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Invoices] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Invoices] ADD CONSTRAINT [DF_Invoices_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[Invoices]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Invoices]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purInvoices))   
GO

CREATE NONCLUSTERED INDEX IX_purInvoices_ID_PERIOD_COLUMNS   
   ON his.purInvoices (ValidFrom, ValidTo, DocID);   
GO

