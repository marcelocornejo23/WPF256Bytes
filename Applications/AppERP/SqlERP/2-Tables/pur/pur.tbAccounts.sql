IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purAccounts_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purAccounts]'))
	DROP INDEX [IX_purAccounts_ID_PERIOD_COLUMNS] ON [his].[purAccounts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Accounts' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Accounts] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Accounts]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purAccounts' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purAccounts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Accounts' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Accounts]
GO

CREATE TABLE [pur].[Accounts](
	[DocID] [gen].[DocID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[ExpDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[AmountDoc] [gen].[Amount] NOT NULL,
	[AmountPay] [gen].[Amount] NOT NULL,
	[AmountPan] [gen].[Amount] NOT NULL,
	[State] [gen].[State],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.Accounts] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Accounts] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Accounts] ADD CONSTRAINT [DF_Accountsj_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[Accounts]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Accounts]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAccounts))   
GO

CREATE NONCLUSTERED INDEX IX_purAccounts_ID_PERIOD_COLUMNS   
   ON his.purAccounts (ValidFrom, ValidTo, DocID);   
GO

