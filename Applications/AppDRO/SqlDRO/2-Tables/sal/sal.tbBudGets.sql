IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salBudGets_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salBudGets]'))
	DROP INDEX [IX_salBudGets_ID_PERIOD_COLUMNS] ON [his].[salBudGets]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salBudGetsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salBudGetsDetail]'))
	DROP INDEX [IX_salBudGetsDetail_ID_PERIOD_COLUMNS] ON [his].[salBudGetsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BudGetsDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[BudGetsDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[BudGetsDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BudGets' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[BudGets] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[BudGets]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salBudGetsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salBudGetsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salBudGets' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salBudGets]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BudGetsDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[BudGetsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BudGets' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[BudGets]
GO

CREATE TABLE [sal].[BudGets](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('PR'),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustInvID] [sal].[CustomerID] NOT NULL,	
	[CustPayID] [sal].[CustomerID] NOT NULL,
	[SPersonID] [sal].[SPersonID] NOT NULL default(0),
	[StockID] [sto].[StockID] NOT NULL default(1),
	[PurchaseOrder] [varchar](20) NOT NULL Default(''), 	
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
	[DesTyp] [gen].[DocTyp] NOT NULL default(''),
	[DesID] [sal].[DesID] NOT NULL Default(0),
	[AgentID] [snt].[AgentID] NOT NULL,
	[Priority] [tinyint] NOT NULL DEFAULT(0),
	[PerUtiMin] [smallmoney] NOT NULL DEFAULT(0),
	[PerUtiSug] [smallmoney] NOT NULL DEFAULT(0),
	[PayTypeID] [acc].[PayTypeID] NOT NULL Default(0),
	[DaysDue] [int] NOT NULL Default(0),
	[PayMethID] [acc].[PayMethID] NOT NULL,
	[DaysVal] [int] NOT NULL Default(0),
	[FixPrice] [tinyint] NOT NULL Default(1),
	[DecPrice] [tinyint] NOT NULL Default(2),
	[FDiscount] [bit] NOT NULL Default(0),
	[DiscountG] [smallmoney] NOT NULL Default(0),
	[DaysBud] [int] NOT NULL Default(3),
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
 CONSTRAINT [PK_sal.BudGets] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.BudGets] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[BudGets] ADD CONSTRAINT [DF_BudGets_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[BudGets]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[BudGets]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salBudGets))   
GO

CREATE NONCLUSTERED INDEX IX_salBudGets_ID_PERIOD_COLUMNS   
   ON his.salBudGets (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sal].[BudGetsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[PriceUnit] [bit] NOT NULL Default(0),
	[FixPrice] [bit] NOT NULL Default(0),
	[UnitPCost] [money] NOT NULL,
	[AverageCost] [money] NOT NULL,
	[Quantity] [int] NOT NULL,
	[Note] [gen].[Note],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.BudGetsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.BudGetsDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[BudGetsDetail] ADD CONSTRAINT [DF_BudGetsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


ALTER TABLE [sal].[BudGetsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[BudGetsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salBudGetsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salBudGetsDetail_ID_PERIOD_COLUMNS   
   ON his.salBudGetsDetail (ValidFrom, ValidTo, DocID, ProductID);   
GO

