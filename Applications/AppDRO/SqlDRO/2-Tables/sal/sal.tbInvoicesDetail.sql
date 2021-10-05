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
	[UnitPCost] [money] NOT NULL,
	[AverageCost] [money] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[Note] [gen].[Note],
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

