IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purInvoicesReceivings_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purInvoicesReceivings]'))
	DROP INDEX [IX_purInvoicesReceivings_ID_PERIOD_COLUMNS] ON [his].[purInvoicesReceivings]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvoicesReceivings' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[InvoicesReceivings] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[InvoicesReceivings]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purInvoicesReceivings' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purInvoicesReceivings]
GO

CREATE TABLE [pur].[InvoicesReceivings](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[IngID] [gen].[DocID] NOT NULL,
	[QtyInv] [int] NOT NULL,
	[QtyFin] [int] NOT NULL,
 CONSTRAINT [PK_pur.InvoicesReceivings] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [BatchID] ASC, [IngID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[InvoicesReceivings]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[InvoicesReceivings]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purInvoicesReceivings))   
GO

CREATE NONCLUSTERED INDEX IX_purInvoicesReceivings_ID_PERIOD_COLUMNS   
   ON his.purInvoicesReceivings (ValidFrom, ValidTo, DocID, ProductID, BatchID, IngID);   
GO

Create or Alter View [pur].[vInvoicesReceivings]
As
Select IngID,ProductID,BatchID,Quantity=sum(QtyInv+QtyFin)
	From [pur].[InvoicesReceivings]
	Group By IngID,ProductID,BatchID
GO
