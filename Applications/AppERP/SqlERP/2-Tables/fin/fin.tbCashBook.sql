IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finCashBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finCashBook]'))
	DROP INDEX [IX_finCashBook_ID_PERIOD_COLUMNS] ON [his].[finCashBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CashBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[CashBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[CashBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finCashBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finCashBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CashBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[CashBook]
GO

CREATE TABLE [fin].[CashBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[CashID] [fin].[CashID] NOT NULL,
	[BankDate] [date] NULL,
	[Amount] [money] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[DocDate] [date] NOT NULL,
	[DocIDB] [int] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.CashBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CashBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[CashBook] ADD CONSTRAINT [DF_CashBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[CashBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[CashBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCashBook))   
GO

CREATE NONCLUSTERED INDEX IX_finCashBook_ID_PERIOD_COLUMNS   
   ON his.finCashBook (ValidFrom, ValidTo, TBankID);   
GO