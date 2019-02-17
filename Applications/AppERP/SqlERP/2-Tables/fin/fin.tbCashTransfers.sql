IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finCashTransfers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finCashTransfers]'))
	DROP INDEX [IX_finCashTransfers_ID_PERIOD_COLUMNS] ON [his].[finCashTransfers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CashTransfers' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[CashTransfers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[CashTransfers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finCashTransfers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finCashTransfers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CashTransfers' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[CashTransfers]
GO

CREATE TABLE [fin].[CashTransfers](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('TC'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[CashID] [fin].[CashID] NOT NULL,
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
 CONSTRAINT [PK_fin.CashTransfers] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CashTransfersDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CashTransfers] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[CashTransfers] ADD CONSTRAINT [DF_CashTransfers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[CashTransfers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[CashTransfers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCashTransfers))   
GO

CREATE NONCLUSTERED INDEX IX_finCashTransfers_ID_PERIOD_COLUMNS   
   ON his.finCashTransfers (ValidFrom, ValidTo, DocID);   
GO
