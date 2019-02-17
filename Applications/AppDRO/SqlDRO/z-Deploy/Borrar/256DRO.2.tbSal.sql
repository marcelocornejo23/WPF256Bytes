IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccountsManagers' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[AccountsManagers]
GO
CREATE TABLE [sal].[AccountsManagers](
	[UserID] [int] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.AccountsManagers] PRIMARY KEY CLUSTERED 
([UserID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AccountsManagers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[AccountsManagers] ADD CONSTRAINT [DF_AccountsManagers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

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
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustInvID] [sal].[CustomerID] NOT NULL,	
	[CustPayID] [sal].[CustomerID] NOT NULL,
	[PurchaseOrder] [varchar](20) NOT NULL Default(''), 	
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
	[DesID] [sal].[DesID] NOT NULL Default(0),
	[LogAgentID] [sal].[CustomerID] NOT NULL,
	[Priority] [tinyint] NOT NULL DEFAULT(0),
	[PayTypeID] [acc].[PayTypeID] NOT NULL Default(0),
	[DaysExp] [int] NOT NULL Default(0),
	[DaysFin] [int] NOT NULL Default(0),
	[Discount1] [smallmoney] NOT NULL DEFAULT(0),
	[Discount2] [smallmoney] NOT NULL DEFAULT(0),
	[DiscFinc] [smallmoney] NOT NULL DEFAULT(0),
	[FixPrice] [tinyint] NOT NULL Default(1),
	[DecPrice] [tinyint] NOT NULL Default(2),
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
	[Disc1] [gen].[Disc0] NOT NULL,
	[Disc2] [gen].[Disc1] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[FixPrice] [bit] NOT NULL Default(0),
	[AverageCost] [money] NOT NULL,
	[LastCost] [money] NOT NULL,
	[Quantity] [int] NOT NULL,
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

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salBusinessAgentCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salBusinessAgentCust]'))
	DROP INDEX [IX_salBusinessAgentCust_ID_PERIOD_COLUMNS] ON [his].[salBusinessAgentCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BusinessAgentCust' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[BusinessAgentCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[BusinessAgentCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salBusinessAgentCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salBusinessAgentCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BusinessAgentCust' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[BusinessAgentCust]
GO

CREATE TABLE [sal].[BusinessAgentCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[BAgentID] [sal].[BAgentID] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[PerSale] [smallmoney] NOT NULL DEFAULT(0),
	[PerPaid] [smallmoney] NOT NULL DEFAULT(0),
	[MinSale] [money] NOT NULL DEFAULT(0),
	[FacTypeID] [gen].[FacTypeID] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.BusinessAgentCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [BAgentID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.BusinessAgentCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[BusinessAgentCust] ADD CONSTRAINT [DF_BusinessAgentCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[BusinessAgentCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[BusinessAgentCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salBusinessAgentCust))   
GO

CREATE NONCLUSTERED INDEX IX_salBusinessAgentCust_ID_PERIOD_COLUMNS   
   ON his.salBusinessAgentCust (ValidFrom, ValidTo, CustomerID, BAgentID);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BusinessAgents' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[BusinessAgents]
GO

CREATE TABLE [sal].[BusinessAgents](
	[BAgentID] [sal].[BAgentID] IDENTITY(1,1) NOT NULL,
	[Name] [char](40) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[BAgentTypeID] [sal].[BAgentTypeID] NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.BusinessAgents] PRIMARY KEY CLUSTERED 
([BAgentID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.BusinessAgents] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[BusinessAgents] ADD CONSTRAINT [DF_BusinessAgents_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BusinessAgentTypes' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[BusinessAgentTypes]
GO

CREATE TABLE [sal].[BusinessAgentTypes](
	[BAgentTypeID] [sal].[BAgentTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.BusinessAgentTypes] PRIMARY KEY CLUSTERED 
([BAgentTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.BusinessAgentTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[BusinessAgentTypes] ADD CONSTRAINT [DF_BusinessAgentTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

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
	[AdmDoc] [dbo].[Active] NOT NULL,
	[CustGroupID] [sal].[CustGroupID] NOT NULL Default(0),
	[CustTypeID] [sal].[CustTypeID] NOT NULL,
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[DaysExp] [int] NOT NULL Default(0),
	[DaysFin] [int] NOT NULL Default(0),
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
	[Discount1] [smallmoney] NOT NULL Default(0),
	[Discount2] [smallmoney] NOT NULL Default(0),
	[DiscFinc] [smallmoney] NOT NULL Default(0),
	[VacationsDateIni] [date] NULL,
	[VacationsDateEnd] [date] NULL,
	[LimCredCtr] [bit] NOT NULL Default(0),
	[LimCredInv] [money] NOT NULL Default(0),
	[LimCredVal] [money] NOT NULL Default(0),
	[LimCredDay] [int] NOT NULL Default(0),
	[NoteInv] [gen].[Note] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[InvProd] [bit] NOT NULL Default(0),
	[InvTypeID] [tinyint] NOT NULL Default(0),
	[SPersonID] [int] NOT NULL Default(0),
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

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevolutions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevolutions]'))
	DROP INDEX [IX_salDevolutions_ID_PERIOD_COLUMNS] ON [his].[salDevolutions]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevolutionsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevolutionsDetail]'))
	DROP INDEX [IX_salDevolutionsDetail_ID_PERIOD_COLUMNS] ON [his].[salDevolutionsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevolutionsDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevolutionsDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DevolutionsDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Devolutions' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Devolutions] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Devolutions]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevolutionsDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevolutionsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Devolutions' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Devolutions]
GO

CREATE TABLE [sal].[Devolutions](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('DV'),
	[OrdID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[DOrdTypeID] [sal].[DOrdTypeID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[LogAgentID] [sal].[CustomerID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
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
 CONSTRAINT [PK_sal.Devolutions] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Devolutions] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Devolutions] ADD CONSTRAINT [DF_Devolutions_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Devolutions]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Devolutions]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevolutions))   
GO

CREATE NONCLUSTERED INDEX IX_salDevolutions_ID_PERIOD_COLUMNS   
   ON his.salDevolutions (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sal].[DevolutionsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[QtyDev] [int] NOT NULL,
	[QtyApp] [int] NOT NULL,
	[QtyRev] [int] NOT NULL,
	[QtyRdv] [int] NOT NULL,
	[SerialPD] [pro].[SerialID] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DevolutionsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevolutionsDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[DevolutionsDetail] ADD CONSTRAINT [DF_DevolutionsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[DevolutionsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevolutionsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevolutionsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salDevolutionsDetail_ID_PERIOD_COLUMNS   
   ON his.salDevolutionsDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, SerialID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevOrders]'))
	DROP INDEX [IX_salDevOrders_ID_PERIOD_COLUMNS] ON [his].[salDevOrders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevOrdersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevOrdersDetail]'))
	DROP INDEX [IX_salDevOrdersDetail_ID_PERIOD_COLUMNS] ON [his].[salDevOrdersDetail]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevOrdersCancel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevOrdersCancel]'))
	DROP INDEX [IX_salDevOrdersCancel_ID_PERIOD_COLUMNS] ON [his].[salDevOrdersCancel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersCancel' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevOrdersCancel] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DevOrdersCancel]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevOrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DevOrdersDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrders' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevOrders] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DevOrders]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersCancel' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevOrdersCancel]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrders' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevOrders]
GO

CREATE TABLE [sal].[DevOrders](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('PD'),
	[DevLet] [gen].[DocLet] NOT NULL,
	[DevID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[DOrdTypeID] [sal].[DOrdTypeID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
	[DocSerial] [bit] NOT NULL DEFAULT(0),
	[FileName] [gen].[FileName] NOT NULL,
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
 CONSTRAINT [PK_sal.DevOrders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevOrders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[DevOrders] ADD CONSTRAINT [DF_DevOrders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[DevOrders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevOrders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevOrders))   
GO

CREATE NONCLUSTERED INDEX IX_salDevOrders_ID_PERIOD_COLUMNS   
   ON his.salDevOrders (ValidFrom, ValidTo, DocID);   
GO


CREATE TABLE [sal].[DevOrdersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[QtyOrd] [int] NOT NULL,
	[QtyRdv] [int] NOT NULL Default(0),
	[QtySnv] [int] NOT NULL Default(0),
	[QtyDev] [int] NOT NULL Default(0),
	[QtyApp] [int] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DevOrdersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevOrdersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[DevOrdersDetail] ADD CONSTRAINT [DF_DevOrdersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[DevOrdersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevOrdersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevOrdersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salDevOrdersDetail_ID_PERIOD_COLUMNS   
   ON his.salDevOrdersDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, SerialID);   
GO

CREATE TABLE [sal].[DevOrdersCancel](
	[OrdID] [gen].[DocID] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[QtyRdv] [int] NOT NULL Default(0),
	[QtySnv] [int] NOT NULL Default(0),
	[QtyDev] [int] NOT NULL Default(0),
	[QtyApp] [int] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DevOrdersCancel] PRIMARY KEY CLUSTERED 
	([OrdID] ASC, [Doc] ASC, [DocID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevOrdersCancel] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[DevOrdersCancel] ADD CONSTRAINT [DF_DevOrdersCancel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[DevOrdersCancel]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevOrdersCancel]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevOrdersCancel))   
GO

CREATE NONCLUSTERED INDEX IX_salDevOrdersCancel_ID_PERIOD_COLUMNS   
   ON his.salDevOrdersCancel (ValidFrom, ValidTo, DocID, ProductID, BatchID, SerialID);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrderTypes' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevOrderTypes]
GO

CREATE TABLE [sal].[DevOrderTypes](
	[DOrdTypeID] [sal].[DOrdTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.DevOrderTypes] PRIMARY KEY CLUSTERED 
([DOrdTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_sal.DevOrderTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.DevOrderTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[DevOrderTypes] ADD CONSTRAINT [DF_DevOrderTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevReceivings_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevReceivings]'))
	DROP INDEX [IX_salDevReceivings_ID_PERIOD_COLUMNS] ON [his].[salDevReceivings]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevReceivingsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevReceivingsDetail]'))
	DROP INDEX [IX_salDevReceivingsDetail_ID_PERIOD_COLUMNS] ON [his].[salDevReceivingsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevReceivingsDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevReceivingsDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DevReceivingsDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevReceivings' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevReceivings] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DevReceivings]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevReceivingsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevReceivingsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevReceivings' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevReceivings]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevReceivingsDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevReceivingsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevReceivings' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevReceivings]
GO

CREATE TABLE [sal].[DevReceivings](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('ID'),
	[OrdID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[DOrdTypeID] [sal].[DOrdTypeID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[LogAgentID] [sal].[CustomerID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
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
 CONSTRAINT [PK_sal.DevReceivings] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevReceivings] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[DevReceivings] ADD CONSTRAINT [DF_DevReceivings_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[DevReceivings]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevReceivings]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevReceivings))   
GO

CREATE NONCLUSTERED INDEX IX_salDevReceivings_ID_PERIOD_COLUMNS   
   ON his.salDevReceivings (ValidFrom, ValidTo, DocID);   
GO


CREATE TABLE [sal].[DevReceivingsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[QtyIng] [int] NOT NULL,
	[QtyRdv] [int] NOT NULL,
	[QtySnv] [int] NOT NULL,
	[QtyDev] [int] NOT NULL,
	[SerialPD] [pro].[SerialID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DevReceivingsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevReceivingsDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[DevReceivingsDetail] ADD CONSTRAINT [DF_DevReceivingsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


ALTER TABLE [sal].[DevReceivingsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevReceivingsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevReceivingsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salDevReceivingsDetail_ID_PERIOD_COLUMNS   
   ON his.salDevReceivingsDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, SerialID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevRejected_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevRejected]'))
	DROP INDEX [IX_salDevRejected_ID_PERIOD_COLUMNS] ON [his].[salDevRejected]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevRejectedDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevRejectedDetail]'))
	DROP INDEX [IX_salDevRejectedDetail_ID_PERIOD_COLUMNS] ON [his].[salDevRejectedDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevRejectedDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevRejectedDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DevRejectedDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevRejected' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevRejected] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DevRejected]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevRejectedDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevRejectedDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevRejected' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevRejected]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevRejectedDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevRejectedDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevRejected' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevRejected]
GO

CREATE TABLE [sal].[DevRejected](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('RD'),
	[DocLet] [gen].[DocLet] NOT NULL default('R'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[OrdID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[DOrdTypeID] [sal].[DOrdTypeID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[LogAgentID] [sal].[CustomerID] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(4),
	[SignDispatchNotes] [bit] NOT NULL DEFAULT(0),
	[DeliveryPayment] [bit] NOT NULL DEFAULT(0),
	[Priority] [tinyint] NOT NULL,
	[NotDispatch] [bit] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[LargeVolume] [bit] NOT NULL,
	[FixCarrier] [bit] NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[PackID] [log].[PackID] NOT NULL DEFAULT(0),
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[ShipDate] [datetime] NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DevRejected] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevRejected] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[DevRejected] ADD CONSTRAINT [DF_DevRejected_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[DevRejected]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevRejected]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevRejected))   
GO

CREATE NONCLUSTERED INDEX IX_salDevRejected_ID_PERIOD_COLUMNS   
   ON his.salDevRejected (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sal].[DevRejectedDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DevRejectedDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevRejectedDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[DevRejectedDetail] ADD CONSTRAINT [DF_DevRejectedDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[DevRejectedDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevRejectedDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevRejectedDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salDevRejectedDetail_ID_PERIOD_COLUMNS   
   ON his.salDevRejectedDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, SerialID);   
GO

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
	[DocTypeID] [gen].[DocTypeID] NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('RV'),
	[DocLet] [gen].[DocLet] NOT NULL default('R'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[Trans] [tinyint] NOT NULL,	
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustInvID] [sal].[CustomerID] NOT NULL,	
	[CustPayID] [sal].[CustomerID] NOT NULL,	
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[DaysExp] [int] NOT NULL Default(0),
	[DaysFin] [int] NOT NULL Default(0),
	[WorkID] [gen].[WorkID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL Default(1),
	[EventTypeID] [snt].[EventTypeID] NOT NULL default(1),
	[LogAgentID] [sal].[CustomerID] NOT NULL,
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
	[FixPrice] [tinyint] NOT NULL Default(1),
	[DecPrice] [tinyint] NOT NULL Default(2),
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
	[DesID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[FixPrice] [bit] NOT NULL Default(0),
	[AverageCost] [money] NOT NULL,
	[LastCost] [money] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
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

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salFacTypes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salFacTypes]'))
	DROP INDEX [IX_salFacTypes_ID_PERIOD_COLUMNS] ON [his].[salFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[FacTypes] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[FacTypes]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salFacTypes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[FacTypes]
GO

CREATE TABLE [sal].[FacTypes](
	[FacTypeID] [gen].[FacTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[DatDefault] [dbo].[Active] NOT NULL,
	[CustInvID] [sal].[CustomerID] NOT NULL Default(0),
	[CustPayID] [sal].[CustomerID] NOT NULL Default(0),
	[DocTypeID] [gen].[DocTypeID] NOT NULL Default(0),
	[StockID] [sto].[StockID] NOT NULL Default(1),
	[NoteInv] [gen].[Note] NOT NULL,
	[NoteDoc] [gen].[Note] NOT NULL,
	[RemCopies] [tinyint] NOT NULL Default(0),
	[InvCopies] [tinyint] NOT NULL Default(0),
	[RemCopDif] [tinyint] NOT NULL Default(0),
	[InvCopDif] [tinyint] NOT NULL Default(0),
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
	[PayTypeID] [acc].[PayTypeID] NOT NULL Default(0),
	[DaysExp] [int] NOT NULL Default(0),
	[DaysFin] [int] NOT NULL Default(0),
	[Discount1] [smallmoney] NOT NULL Default(0),
	[Discount2] [smallmoney] NOT NULL Default(0),
	[DiscFinc] [smallmoney] NOT NULL Default(0),
	[PListID] [tinyint] NOT NULL Default(0),
	[FinPrice] [bit] NOT NULL Default(0),
	[FixPrice] [tinyint] NOT NULL Default(1),
	[DecPrice] [tinyint] NOT NULL Default(2),
	[DruPrice] [bit] NOT NULL Default(0),
	[UniPrice] [bit] NOT NULL Default(0),
	[UtiPrice] [bit] NOT NULL Default(0),
	[EnabledPBase] [bit] NOT NULL Default(0),
	[EnabledDisc1] [bit] NOT NULL Default(0),
	[EnabledDisc2] [bit] NOT NULL Default(1),
	[EnabledPrice] [bit] NOT NULL Default(0),
	[EnabledPCost] [bit] NOT NULL Default(0),
	[EnabledPUtil] [bit] NOT NULL Default(1),
	[LimCredCtr] [bit] NOT NULL Default(0),
	[SignDispatchNotes] [bit] NOT NULL DEFAULT(0),
	[PurTypeID] [gen].[FacTypeID] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.FacTypes] PRIMARY KEY CLUSTERED 
([FacTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_sal.FacTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.FacTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[FacTypes] ADD CONSTRAINT [DF_FacTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[FacTypes]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[FacTypes]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacTypes))   
GO

CREATE NONCLUSTERED INDEX IX_salFacTypes_ID_PERIOD_COLUMNS   
   ON his.salFacTypes (ValidFrom, ValidTo, FacTypeID);   
GO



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
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[DocTypeID] [gen].[DocTypeID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('FV'),
	[DocLet] [gen].[DocLet] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[Trans] [tinyint] NOT NULL,	
	[DocDate] [gen].[DocDate] NOT NULL,
	[ExpDate] [gen].[DocDate] NOT NULL,
	[FinDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustPayID] [sal].[CustomerID] NOT NULL,	
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[WorkID] [gen].[WorkID] NOT NULL Default(0),
	[StockID] [sto].[StockID] NOT NULL Default(0),
	[EventTypeID] [snt].[EventTypeID] NOT NULL Default(0),
	[LogAgentID] [sal].[CustomerID] NOT NULL Default(0),
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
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
	[Discount1] [smallmoney] NOT NULL DEFAULT(0),
	[Discount2] [smallmoney] NOT NULL DEFAULT(0),
	[DiscFinc] [smallmoney] NOT NULL DEFAULT(0),
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Copies] [tinyint] NOT NULL DEFAULT(0),
	[SignInvoices] [bit] NOT NULL DEFAULT(0),
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Invoices] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.InvoicesDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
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

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salInvoicesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salInvoicesDetail]'))
	DROP INDEX [IX_salInvoicesDetail_ID_PERIOD_COLUMNS] ON [his].[salInvoicesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvoicesDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[InvoicesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[InvoicesDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salInvoicesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salInvoicesDetail]
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvoicesDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[InvoicesDetail]
GO

CREATE TABLE [sal].[InvoicesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[DisID] [gen].[DocID] NOT NULL,
	[OrdID] [gen].[DocID] NOT NULL,
	[DesID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[AverageCost] [money] NOT NULL,
	[LastCost] [money] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.InvoicesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [DisID] ASC, 
		[PackID] ASC,[ProductID] ASC, [BatchID] ASC, [SerialID] ASC,
		[UnitPrice] ASC, [Disc1] ASC, [Disc2] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.InvoicesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[InvoicesDetail] ADD CONSTRAINT [DF_InvoicesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO
ALTER TABLE [sal].[InvoicesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[InvoicesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salInvoicesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salInvoicesDetail_ID_PERIOD_COLUMNS   
   ON his.salInvoicesDetail (ValidFrom, ValidTo, DocID, ProductID);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvTypes' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[InvTypes]
GO

CREATE TABLE [sal].[InvTypes](
	[InvTypeID] [gen].[InvTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[PanelGroupID] [gen].[PanelGroupID] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.InvTypes] PRIMARY KEY CLUSTERED 
([InvTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_sal.InvTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.InvTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[InvTypes] ADD CONSTRAINT [DF_InvTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salLogAgentCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salLogAgentCust]'))
	DROP INDEX [IX_salLogAgentCust_ID_PERIOD_COLUMNS] ON [his].[salLogAgentCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LogAgentCust' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[LogAgentCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[LogAgentCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salLogAgentCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salLogAgentCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LogAgentCust' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[LogAgentCust]
GO

CREATE TABLE [sal].[LogAgentCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[LogAgentID] [sal].[CustomerID] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.LogAgentCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [LogAgentID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.LogAgentCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[LogAgentCust] ADD CONSTRAINT [DF_LogAgentCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[LogAgentCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[LogAgentCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salLogAgentCust))   
GO

CREATE NONCLUSTERED INDEX IX_salLogAgentCust_ID_PERIOD_COLUMNS   
   ON his.salLogAgentCust (ValidFrom, ValidTo, CustomerID, LogAgentID);   
GO


IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salOrders]'))
	DROP INDEX [IX_salOrders_ID_PERIOD_COLUMNS] ON [his].[salOrders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salOrdersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salOrdersDetail]'))
	DROP INDEX [IX_salOrdersDetail_ID_PERIOD_COLUMNS] ON [his].[salOrdersDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdersProcess' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[OrdersProcess]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdersReserve' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[OrdersReserve]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'OrdersDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[OrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[OrdersDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Orders' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Orders] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Orders]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salOrdersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salOrders]
GO

CREATE TABLE [sal].[Orders](
	[DocID] [gen].[DocID] IDENTITY(1,1) NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[DocTypeID] [gen].[DocTypeID] NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('PV'),
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustInvID] [sal].[CustomerID] NOT NULL,	
	[CustPayID] [sal].[CustomerID] NOT NULL,	
	[StockID] [sto].[StockID] NOT NULL default(1),
	[EventTypeID] [snt].[EventTypeID] NOT NULL default(1),
	[LogAgentID] [sal].[CustomerID] NOT NULL,
	[PurchaseOrder] [varchar](20) NOT NULL Default(''), 
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
	[DesID] [sal].[DesID] NOT NULL Default(0),
	[PayTypeID] [acc].[PayTypeID] NOT NULL Default(0),
	[DaysExp] [int] NOT NULL Default(0),
	[DaysFin] [int] NOT NULL Default(0),
	[FixPrice] [tinyint] NOT NULL Default(1),
	[DecPrice] [tinyint] NOT NULL Default(2),
	[Fragile] [pro].[Fragile] NOT NULL,
	[SignDispatchNotes] [bit] NOT NULL DEFAULT(0),
	[DeliveryPayment] [bit] NOT NULL DEFAULT(0),
	[Priority] [tinyint] NOT NULL,
	[NotDispatch] [bit] NOT NULL DEFAULT(0),
	[ColdType] [gen].[ColdType] NOT NULL DEFAULT(1),
	[LargeVolume] [bit] NOT NULL DEFAULT(0),
	[FixCarrier] [bit] NOT NULL DEFAULT(0),
	[CarrierID] [log].[CarrierID] NOT NULL,
	[PrepType] [gen].[PrepType] NOT NULL,
	[PrepMan] [bit] NOT NULL DEFAULT(0),
	[POrdMan] [bit] NOT NULL DEFAULT(0),
	[ResID] [sal].[ResID] NOT NULL DEFAULT(0),
	[WorkID] [gen].[WorkID] NOT NULL DEFAULT(0),
	[FileName] [gen].[FileName] NOT NULL,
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
 CONSTRAINT [PK_sal.Orders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Orders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Orders] ADD CONSTRAINT [DF_Orders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Orders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Orders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salOrders))   
GO

CREATE NONCLUSTERED INDEX IX_salOrders_ID_PERIOD_COLUMNS   
   ON his.salOrders (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sal].[OrdersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[Item] [int] NOT NULL DEFAULT(0),
	[QtyOrd] [int] NOT NULL,
	[QtyRes] [int] NOT NULL DEFAULT(0),
	[QtyPro] [int] NOT NULL DEFAULT(0),
	[QtyInv] [int] NOT NULL DEFAULT(0),
	[UnitPrice] [money] NOT NULL DEFAULT(0),
	[Disc1] [gen].[Disc1] NOT NULL DEFAULT(0),
	[Disc2] [gen].[Disc2] NOT NULL DEFAULT(0),
	[DecPrice] [tinyint] NOT NULL Default(2),
	[FixPrice] [bit] NOT NULL Default(0),
	[AverageCost] [money] NOT NULL DEFAULT(0),
	[LastCost] [money] NOT NULL DEFAULT(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.OrdersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.OrdersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[OrdersDetail] ADD CONSTRAINT [DF_OrdersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[OrdersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[OrdersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salOrdersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salOrdersDetail_ID_PERIOD_COLUMNS   
   ON his.salOrdersDetail (ValidFrom, ValidTo, DocID, ProductID);   
GO

CREATE TABLE [sal].[OrdersReserve](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.OrdersReserve] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [ExpDate] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.OrdersReserve] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[OrdersReserve] ADD CONSTRAINT [DF_OrdersReserve_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [sal].[OrdersProcess](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[Automated] [bit] NOT NULL DEFAULT(0),
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.OrdersProcess] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [ExpDate] ASC, [Automated] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.OrdersProcess] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[OrdersProcess] ADD CONSTRAINT [DF_OrdersProcess_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PanelGroups' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[PanelGroups]
GO

CREATE TABLE [sal].[PanelGroups](
	[PanelGroupID] [gen].[PanelGroupID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](40) NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.PanelGroups] PRIMARY KEY CLUSTERED 
([PanelGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.PanelGroups] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[PanelGroups] ADD CONSTRAINT [DF_PanelGroups_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salPriceList_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salPriceList]'))
	DROP INDEX [IX_salPriceList_ID_PERIOD_COLUMNS] ON [his].[salPriceList]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PriceList' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[PriceList] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[PriceList]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salPriceList' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salPriceList]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PriceList' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[PriceList]
GO

CREATE TABLE [sal].[PriceList](
	[PListID] [sal].[PListID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.PriceList] PRIMARY KEY CLUSTERED 
([PListID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.PriceList] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[PriceList] ADD CONSTRAINT [DF_PriceList_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[PriceList]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[PriceList]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salPriceList))   
GO

CREATE NONCLUSTERED INDEX IX_salPriceList_ID_PERIOD_COLUMNS   
   ON his.salPriceList (ValidFrom, ValidTo, PListID);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SalesManagers' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[SalesManagers]
GO
CREATE TABLE [sal].[SalesManagers](
	[UserID] [int] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.SalesManagers] PRIMARY KEY CLUSTERED 
([UserID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.SalesManagers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[SalesManagers] ADD CONSTRAINT [DF_SalesManagers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SalesPersons' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[SalesPersons]
GO
CREATE TABLE [sal].[SalesPersons](
	[UserID] [int] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.SalesPersons] PRIMARY KEY CLUSTERED 
([UserID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.SalesPersons] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[SalesPersons] ADD CONSTRAINT [DF_SalesPersons_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salSegOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salSegOrders]'))
	DROP INDEX [IX_salSegOrders_ID_PERIOD_COLUMNS] ON [his].[salSegOrders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salSegOrdersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salSegOrdersDetail]'))
	DROP INDEX [IX_salSegOrdersDetail_ID_PERIOD_COLUMNS] ON [his].[salSegOrdersDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SegOrdersDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[SegOrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[SegOrdersDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SegOrders' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[SegOrders] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[SegOrders]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salSegOrdersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salSegOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salSegOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salSegOrders]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SegOrdersDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[SegOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SegOrders' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[SegOrders]
GO

CREATE TABLE [sal].[SegOrders](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('SG'),
	[StockID] [sto].[StockID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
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
 CONSTRAINT [PK_sal.SegOrders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.SegOrders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[SegOrders] ADD CONSTRAINT [DF_SegOrders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[SegOrders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[SegOrders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salSegOrders))   
GO

CREATE NONCLUSTERED INDEX IX_salSegOrders_ID_PERIOD_COLUMNS   
   ON his.salSegOrders (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sal].[SegOrdersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[QtyOrd] [int] NOT NULL,
	[QtySeg] [int] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.SegOrdersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.SegOrdersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[SegOrdersDetail] ADD CONSTRAINT [DF_SegOrdersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


ALTER TABLE [sal].[SegOrdersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[SegOrdersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salSegOrdersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salSegOrdersDetail_ID_PERIOD_COLUMNS   
   ON his.salSegOrdersDetail (ValidFrom, ValidTo, DocID, ProductID);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Templates' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Templates]
GO

CREATE TABLE [sal].[Templates](
	[TemplateID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Templates] PRIMARY KEY CLUSTERED 
([TemplateID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Templates] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Templates] ADD CONSTRAINT [DF_Templates_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TenderTypes' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[TenderTypes]
GO

CREATE TABLE [sal].[TenderTypes](
	[TenderTypeID] [sal].[TenderTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.TenderTypes] PRIMARY KEY CLUSTERED 
([TenderTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_sal.TenderTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.TenderTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[TenderTypes] ADD CONSTRAINT [DF_TenderTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WorkOrders' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[WorkOrders]
GO

CREATE TABLE [sal].[WorkOrders](
	[WorkID] [gen].[WorkID] IDENTITY(1,1)NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
    [LogAgentID] [sal].[CustomerID] NOT NULL,	
	[PrepType] [gen].[PrepType] NOT NULL,
	[Fragile] [pro].[Fragile] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(1),
	[SignDispatchNotes] [bit] NOT NULL,
	[DeliveryPayment] [bit] NOT NULL,
	[Priority] [tinyint] NOT NULL,
	[NotDispatch] [bit] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[LargeVolume] [bit] NOT NULL,
	[FixCarrier] [bit] NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[PackID] [log].[PackID] NOT NULL DEFAULT(0),
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[ShipDate] [datetime] NULL,
	[ResID] [sal].[ResID] NOT NULL DEFAULT(0),
	[ResUser] [dbo].[UpdUser],
	[ResDate] [dbo].[UpdDate],
	[PrnID] [sal].[PrnID] NOT NULL DEFAULT(0),
	[PrnUser] [dbo].[UpdUser],
	[PrnDate] [dbo].[UpdDate],
	[PreUser] [dbo].[UpdUser],
	[PreDate] [dbo].[UpdDate],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.WorkOrders] PRIMARY KEY CLUSTERED 
	([WorkID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.WorkOrders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[WorkOrders] ADD CONSTRAINT [DF_WorkOrders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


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
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustInvID] [sal].[CustomerID] NOT NULL,	
	[CustPayID] [sal].[CustomerID] NOT NULL,	
	[TemplateID] [sal].[TemplateID] NOT NULL Default(3),
	[TenderTypeID] [sal].[TenderTypeID] NOT NULL,	
	[TenderNum] [varchar](20) NOT NULL,
	[TenDate] [date] NOT NULL,
	[PriceUnit] [bit] NOT NULL Default(1),
	[DecPrice] [tinyint] NOT NULL Default(3),
	[OpeDate] [date] NOT NULL,
	[OpeHour] [char](5) NOT NULL,
	[DaysBid] [int] NOT NULL,
	[DaysDis] [int] NOT NULL,
	[PayTypeID] [acc].[PayTypeID] NOT NULL Default(0),
	[DaysExp] [int] NOT NULL Default(0),
	[Expediente] [varchar](20) NOT NULL Default(''),
	[PurchaseOrder] [varchar](20) NOT NULL Default(''),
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
	[SubItem] [int] NOT NULL default(0),
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc0] NOT NULL,
	[Disc2] [gen].[Disc1] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.TendersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [Item] ASC, [ProductID] ASC)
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

