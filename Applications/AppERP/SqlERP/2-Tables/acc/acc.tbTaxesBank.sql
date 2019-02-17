IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accTaxesBank_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accTaxesBank]'))
	DROP INDEX [IX_accTaxesBank_ID_PERIOD_COLUMNS] ON [his].[accTaxesBank]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesBank' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[TaxesBank] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[TaxesBank]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accTaxesBank' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accTaxesBank]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesBank' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[TaxesBank]
GO

CREATE TABLE [acc].[TaxesBank](
	[BankID] [fin].[BankID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.TaxesBank] PRIMARY KEY CLUSTERED 
	([BankID] ASC, [TaxID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.TaxesBank] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[TaxesBank] ADD CONSTRAINT [DF_TaxesBank_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[TaxesBank]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[TaxesBank]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxesBank))   
GO

CREATE NONCLUSTERED INDEX IX_accTaxesBank_ID_PERIOD_COLUMNS   
   ON his.accTaxesBank (ValidFrom, ValidTo, BankID, TaxID);   
GO
