IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDispatchNotes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDispatchNotes]'))
	DROP INDEX [IX_salDispatchNotes_ID_PERIOD_COLUMNS] ON [his].[salDispatchNotes]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDispatchNotesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDispatchNotesDetail]'))
	DROP INDEX [IX_salDispatchNotesDetail_ID_PERIOD_COLUMNS] ON [his].[salDispatchNotesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DispatchNotesDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DispatchNotesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DispatchNotesDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DispatchNotes' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DispatchNotes] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DispatchNotes]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDispatchNotesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDispatchNotesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDispatchNotes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDispatchNotes]
GO

CREATE TABLE [sal].[DispatchNotes](
	[DocID] [gen].[DocID] IDENTITY(1,1) NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL,
	[DocTypeID] [gen].[DocTypeID] NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('RV'),
	[DocLet] [gen].[DocLet] NOT NULL default('R'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[Trans] [tinyint] NOT NULL default(0),	
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustInvID] [sal].[CustomerID] NOT NULL,	
	[CustPayID] [sal].[CustomerID] NOT NULL,	
	[SPersonID] [sal].[SPersonID] NOT NULL default(0),
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[DaysDue] [int] NOT NULL Default(0),
	[PayMethID] [acc].[PayMethID] NOT NULL,
	[DaysVal] [int] NOT NULL Default(0),
	[FDiscount] [bit] NOT NULL Default(0),
	[DiscountG] [smallmoney] NOT NULL Default(0),
	[FixPrice] [tinyint] NOT NULL Default(1),
	[DecPrice] [tinyint] NOT NULL Default(2),
	[WorkID] [gen].[WorkID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL Default(1),
	[EventTypeID] [snt].[EventTypeID] NOT NULL default(1),
	[AgentID] [snt].[AgentID] NOT NULL,
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
	[PurchaseOrder] [varchar](20) NOT NULL Default(''),
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Copies] [tinyint] NOT NULL DEFAULT(0),
	[SignDispatchNotes] [bit] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DispatchNotes] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DispatchNotesDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DispatchNotes] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[DispatchNotes] ADD CONSTRAINT [DF_DispatchNotes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[DispatchNotes]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DispatchNotes]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDispatchNotes))   
GO

CREATE NONCLUSTERED INDEX IX_salDispatchNotes_ID_PERIOD_COLUMNS   
   ON his.salDispatchNotes (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sal].[DispatchNotesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[OrdID] [gen].[DocID] NOT NULL,
	[DesTyp] [gen].[DocTyp] NOT NULL default(''),
	[DesID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[PriceUnit] [bit] NOT NULL Default(0),
	[FixPrice] [bit] NOT NULL Default(0),
	[UnitPCost] [money] NOT NULL DEFAULT(0),
	[AverageCost] [money] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[Note] [gen].[Note],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DispatchNotesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [Item] ASC, [OrdID] ASC, 
		[PackID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC,
		[UnitPrice] ASC, [Disc1] ASC, [Disc2] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DispatchNotesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[DispatchNotesDetail] ADD CONSTRAINT [DF_DispatchNotesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[DispatchNotesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DispatchNotesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDispatchNotesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salDispatchNotesDetail_ID_PERIOD_COLUMNS   
   ON his.salDispatchNotesDetail (ValidFrom, ValidTo, DocID, ProductID);   
GO
