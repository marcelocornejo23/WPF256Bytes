IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finBankStatements_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finBankStatements]'))
	DROP INDEX [IX_finBankStatements_ID_PERIOD_COLUMNS] ON [his].[finBankStatements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankStatements' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[BankStatements] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[BankStatements]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finBankStatements' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finBankStatements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankStatements' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[BankStatements]
GO

CREATE TABLE [fin].[BankStatements](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('CB'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[AmountSRB] [gen].[Amount] NOT NULL,
	[AmountSIB] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.BankStatements] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankStatementDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankStatements] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankStatements] ADD CONSTRAINT [DF_BankStatements_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[BankStatements]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[BankStatements]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finBankStatements))   
GO

CREATE NONCLUSTERED INDEX IX_finBankStatements_ID_PERIOD_COLUMNS   
   ON his.finBankStatements (ValidFrom, ValidTo, DocID);   
GO
