IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purInvoicesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purInvoicesDetail]'))
	DROP INDEX [IX_purInvoicesDetail_ID_PERIOD_COLUMNS] ON [his].[purInvoicesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvoicesDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[InvoicesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[InvoicesDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purInvoicesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purInvoicesDetail]
GO

CREATE TABLE [pur].[InvoicesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[IngID] [gen].[DocID] NOT NULL,
	[DisID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[UnitPrice] [money] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[PriceUnit] [bit] NOT NULL Default(0),
	[Item] [int] NOT NULL default(0),
	[OrdID] [gen].[DocID] NOT NULL,
	[DesTyp] [gen].[DocTyp] NOT NULL default(''),
	[DesID] [gen].[DocID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[Note] [gen].[Note],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.InvoicesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [IngID] ASC, [DisID] ASC, [ProductID] ASC, [BatchID] ASC, 
		[UnitPrice] ASC, [Disc1] ASC, [Disc2] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.InvoicesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[InvoicesDetail] ADD CONSTRAINT [DF_InvoicesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[InvoicesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[InvoicesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purInvoicesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purInvoicesDetail_ID_PERIOD_COLUMNS   
   ON his.purInvoicesDetail (ValidFrom, ValidTo, DocID, ProductID, BatchID, UnitPrice, Disc1, Disc2);   
GO
