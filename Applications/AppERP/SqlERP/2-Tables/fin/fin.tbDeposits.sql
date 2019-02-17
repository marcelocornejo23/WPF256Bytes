IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finDeposits_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finDeposits]'))
	DROP INDEX [IX_finDeposits_ID_PERIOD_COLUMNS] ON [his].[finDeposits]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Deposits' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[Deposits] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[Deposits]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finDeposits' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finDeposits]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Deposits' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[Deposits]
GO

CREATE TABLE [fin].[Deposits](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('DP'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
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
 CONSTRAINT [PK_fin.Deposits] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.DepositsDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.Deposits] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[Deposits] ADD CONSTRAINT [DF_Deposits_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[Deposits]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[Deposits]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finDeposits))   
GO

CREATE NONCLUSTERED INDEX IX_finDeposits_ID_PERIOD_COLUMNS   
   ON his.finDeposits (ValidFrom, ValidTo, DocID);   
GO
