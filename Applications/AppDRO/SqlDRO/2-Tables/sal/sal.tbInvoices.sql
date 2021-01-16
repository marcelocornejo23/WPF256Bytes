IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salInvoices_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salInvoices]'))
	DROP INDEX [IX_salInvoices_ID_PERIOD_COLUMNS] ON [his].[salInvoices]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Invoices' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Invoices] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Invoices]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salInvoices' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salInvoices]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Invoices' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Invoices]
GO

CREATE TABLE [sal].[Invoices](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('FV'),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL,
	[DocTypeID] [gen].[DocTypeID] NOT NULL,
	[DocLet] [gen].[DocLet] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[Trans] [tinyint] NOT NULL DEFAULT(0),	
	[DocDate] [gen].[DocDate] NOT NULL,
	[DueDate] [gen].[DocDate] NOT NULL,
	[DiscDue] [smallmoney] NOT NULL DEFAULT(0),
	[FinDate] [gen].[DocDate] NOT NULL,
	[DiscFin] [smallmoney] NOT NULL DEFAULT(0),
	[Concepto] [tinyint] NULL,	
	[PerSerIni] [gen].[DocDate] NULL,
	[PerSerEnd] [gen].[DocDate] NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustPayID] [sal].[CustomerID] NOT NULL,	
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[PayMethID] [acc].[PayMethID] NOT NULL,
	[DaysVal] [int] NOT NULL Default(0),
	[SPersonID] [sal].[SPersonID] NOT NULL default(0),
	[PerSale] [smallmoney] NOT NULL default(0),
	[PerPaid] [smallmoney] NOT NULL default(0),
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
	[CbteTipo] [acc].[CbteTipo] NOT NULL DEFAULT(0),
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[StdDocID] [gen].[DocID] NOT NULL Default(0),
	[Note] [gen].[Note],
	[NoteHeader] [varchar](250) NULL,
	[NoteFooter] [varchar](250) NULL,
	[AsocDocID] [gen].[DocID] NOT NULL Default(0),
	[Copies] [tinyint] NOT NULL DEFAULT(0),
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[WorkID] [gen].[WorkID] NOT NULL Default(0),
	[StockID] [sto].[StockID] NOT NULL Default(0),
	[EventTypeID] [snt].[EventTypeID] NOT NULL Default(0),
	[AgentID] [snt].[AgentID] NOT NULL Default(0),
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
	[PurchaseOrder] [varchar](20) NOT NULL Default(''),
	[SignInvoices] [bit] NOT NULL DEFAULT(0),
	[Printed] [bit] NOT NULL DEFAULT(0),
	[TmpPto] [gen].[DocPto] NOT NULL DEFAULT(0),
	[TmpNum] [gen].[DocNum] NOT NULL DEFAULT(0),
	[AmountCost] [gen].[Amount] NOT NULL DEFAULT(0),	
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Invoices] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.InvoicesDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [Doc] ASC, [CbteTipo] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Invoices] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Invoices] ADD CONSTRAINT [DF_Invoices_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Invoices]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Invoices]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salInvoices))   
GO

CREATE NONCLUSTERED INDEX IX_salInvoices_ID_PERIOD_COLUMNS   
   ON his.salInvoices (ValidFrom, ValidTo, DocID);   
GO
