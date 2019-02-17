IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accTaxesSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accTaxesSupp]'))
	DROP INDEX [IX_accTaxesSupp_ID_PERIOD_COLUMNS] ON [his].[accTaxesSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesSupp' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[TaxesSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[TaxesSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accTaxesSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accTaxesSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesSupp' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[TaxesSupp]
GO

CREATE TABLE [acc].[TaxesSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.TaxesSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [TaxID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.TaxesSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[TaxesSupp] ADD CONSTRAINT [DF_TaxesSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[TaxesSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[TaxesSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxesSupp))   
GO

CREATE NONCLUSTERED INDEX IX_accTaxesSupp_ID_PERIOD_COLUMNS   
   ON his.accTaxesSupp (ValidFrom, ValidTo, SupplierID, TaxID);   
GO
