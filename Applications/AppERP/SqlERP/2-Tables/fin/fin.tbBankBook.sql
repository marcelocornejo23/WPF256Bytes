IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finBankBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finBankBook]'))
	DROP INDEX [IX_finBankBook_ID_PERIOD_COLUMNS] ON [his].[finBankBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[BankBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[BankBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finBankBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finBankBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankBook' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [fin].[BankBook]
GO

CREATE TABLE [fin].[BankBook](
	[DocID] [gen].[DocID] NOT NULL,
	[TypeID] [tinyint] NOT NULL,
	[TBankID] [fin].[TBankID] NOT NULL,
	[IsDebit] [bit] NOT NULL,
	[BankDate] [date] NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.BankBook] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [TypeID] ASC, [TBankID] ASC, [IsDebit] ASC, [BankDate] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.BankBook] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankBook] ADD CONSTRAINT [DF_BankBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[BankBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[BankBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finBankBook))   
GO

CREATE NONCLUSTERED INDEX IX_finBankBook_ID_PERIOD_COLUMNS   
   ON his.finBankBook (ValidFrom, ValidTo, DocID, TypeID, TBankID, IsDebit, BankDate);   
GO
