IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accTaxBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accTaxBook]'))
	DROP INDEX [IX_accTaxBook_ID_PERIOD_COLUMNS] ON [his].[accTaxBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxBook' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[TaxBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[TaxBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accTaxBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accTaxBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxBook' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[TaxBook]
GO

CREATE TABLE [acc].[TaxBook](
	[DocID] [gen].[DocID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Tasa] [smallmoney] NOT NULL,
	[AmountGrav] [gen].[Amount] NOT NULL,
	[AmountTax] [gen].[Amount] NOT NULL,
	[Coeficiente] [smallmoney] NOT NULL DEFAULT(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.TaxBook] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [TaxID] ASC, [Tasa] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.TaxBook] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[TaxBook] ADD CONSTRAINT [DF_TaxBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[TaxBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[TaxBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxBook))   
GO

CREATE NONCLUSTERED INDEX IX_accTaxBook_ID_PERIOD_COLUMNS   
   ON his.accTaxBook (ValidFrom, ValidTo, DocID, TaxID, Tasa);   
GO
