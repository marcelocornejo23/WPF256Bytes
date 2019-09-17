IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finPaymentsVarEDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finPaymentsVarEDetail]'))
	DROP INDEX [IX_finPaymentsVarEDetail_ID_PERIOD_COLUMNS] ON [his].[finPaymentsVarEDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarEDetail' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[PaymentsVarEDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[PaymentsVarEDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finPaymentsVarEDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finPaymentsVarEDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarEDetail' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[PaymentsVarEDetail]
GO
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finPaymentsVarE_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finPaymentsVarE]'))
	DROP INDEX [IX_finPaymentsVarE_ID_PERIOD_COLUMNS] ON [his].[finPaymentsVarE]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarE' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[PaymentsVarE] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[PaymentsVarE]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finPaymentsVarE' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finPaymentsVarE]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarE' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[PaymentsVarE]
GO

CREATE TABLE [fin].[PaymentsVarE](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('PG'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[Description] [gen].[Note],
	[Amount] [gen].[Amount] NOT NULL,
	[AmountVar] [gen].[Amount] NOT NULL,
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
 CONSTRAINT [PK_fin.PaymentsVarE] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarEDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarE] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[PaymentsVarE] ADD CONSTRAINT [DF_PaymentsVarE_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[PaymentsVarE]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[PaymentsVarE]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarE))   
GO

CREATE NONCLUSTERED INDEX IX_finPaymentsVarE_ID_PERIOD_COLUMNS   
   ON his.finPaymentsVarE (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [fin].[PaymentsVarEDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[Item] [gen].[Item] NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.PaymentsVarEDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [Item] ASC, [AccountID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarEDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[PaymentsVarEDetail] ADD CONSTRAINT [DF_PaymentsVarEDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[PaymentsVarEDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[PaymentsVarEDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarEDetail))   
GO

CREATE NONCLUSTERED INDEX IX_finPaymentsVarEDetail_ID_PERIOD_COLUMNS   
   ON his.finPaymentsVarEDetail (ValidFrom, ValidTo, DocID, AccountID);   
GO
