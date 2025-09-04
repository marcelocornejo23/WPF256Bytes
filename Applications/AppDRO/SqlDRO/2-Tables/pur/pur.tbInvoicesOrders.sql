IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purInvoicesOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purInvoicesOrders]'))
	DROP INDEX [IX_purInvoicesOrders_ID_PERIOD_COLUMNS] ON [his].[purInvoicesOrders]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvoicesOrders' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[InvoicesOrders] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[InvoicesOrders]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purInvoicesOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purInvoicesOrders]
GO

CREATE TABLE [pur].[InvoicesOrders](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[OrdID] [gen].[DocID] NOT NULL,
	[QtyInv] [int] NOT NULL,
	[QtyFin] [int] NOT NULL,
 CONSTRAINT [PK_pur.InvoicesOrders] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [ExpDate] ASC, [OrdID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[InvoicesOrders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[InvoicesOrders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purInvoicesOrders))   
GO

CREATE NONCLUSTERED INDEX IX_purInvoicesOrders_ID_PERIOD_COLUMNS   
   ON his.purInvoicesOrders (ValidFrom, ValidTo, DocID, ProductID, ExpDate, OrdID);   
GO

Create or Alter View [pur].[vInvoicesOrders]
As
Select OrdID,ProductID,ExpDate,Quantity=sum(QtyInv+QtyFin)
	From [pur].[InvoicesOrders]
	Group By OrdID,ProductID,ExpDate
GO
