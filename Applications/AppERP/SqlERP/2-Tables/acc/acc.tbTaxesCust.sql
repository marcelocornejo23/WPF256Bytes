IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accTaxesCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accTaxesCust]'))
	DROP INDEX [IX_accTaxesCust_ID_PERIOD_COLUMNS] ON [his].[accTaxesCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesCust' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[TaxesCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[TaxesCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accTaxesCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accTaxesCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesCust' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[TaxesCust]
GO

CREATE TABLE [acc].[TaxesCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.TaxesCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [TaxID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.TaxesCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[TaxesCust] ADD CONSTRAINT [DF_TaxesCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[TaxesCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[TaxesCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxesCust))   
GO

CREATE NONCLUSTERED INDEX IX_accTaxesCust_ID_PERIOD_COLUMNS   
   ON his.accTaxesCust (ValidFrom, ValidTo, CustomerID, TaxID);   
GO
