IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salAccounts_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salAccounts]'))
	DROP INDEX [IX_salAccounts_ID_PERIOD_COLUMNS] ON [his].[salAccounts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Accounts' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Accounts] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Accounts]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salAccounts' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salAccounts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Accounts' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Accounts]
GO

CREATE TABLE [sal].[Accounts](
	[DocID] [gen].[DocID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[ExpDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[AmountDoc] [gen].[Amount] NOT NULL,
	[AmountPay] [gen].[Amount] NOT NULL,
	[AmountPan] [gen].[Amount] NOT NULL,
	[State] [gen].[State],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Accounts] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Accounts] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Accounts] ADD CONSTRAINT [DF_Accountsj_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Accounts]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Accounts]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAccounts))   
GO

CREATE NONCLUSTERED INDEX IX_salAccounts_ID_PERIOD_COLUMNS   
   ON his.salAccounts (ValidFrom, ValidTo, DocID);   
GO
