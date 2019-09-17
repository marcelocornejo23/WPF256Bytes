IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finPaymentsVarIDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finPaymentsVarIDetail]'))
	DROP INDEX [IX_finPaymentsVarIDetail_ID_PERIOD_COLUMNS] ON [his].[finPaymentsVarIDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarIDetail' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[PaymentsVarIDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[PaymentsVarIDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finPaymentsVarIDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finPaymentsVarIDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarIDetail' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[PaymentsVarIDetail]
GO
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finPaymentsVarI_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finPaymentsVarI]'))
	DROP INDEX [IX_finPaymentsVarI_ID_PERIOD_COLUMNS] ON [his].[finPaymentsVarI]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarI' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[PaymentsVarI] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[PaymentsVarI]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finPaymentsVarI' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finPaymentsVarI]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarI' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[PaymentsVarI]
GO

CREATE TABLE [fin].[PaymentsVarI](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('IV'),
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
 CONSTRAINT [PK_fin.PaymentsVarI] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarIDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarI] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[PaymentsVarI] ADD CONSTRAINT [DF_PaymentsVarI_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[PaymentsVarI]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[PaymentsVarI]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarI))   
GO

CREATE NONCLUSTERED INDEX IX_finPaymentsVarI_ID_PERIOD_COLUMNS   
   ON his.finPaymentsVarI (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [fin].[PaymentsVarIDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[Item] [gen].[Item] NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.PaymentsVarIDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [Item] ASC, [AccountID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarIDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[PaymentsVarIDetail] ADD CONSTRAINT [DF_PaymentsVarIDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[PaymentsVarIDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[PaymentsVarIDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarIDetail))   
GO

CREATE NONCLUSTERED INDEX IX_finPaymentsVarIDetail_ID_PERIOD_COLUMNS   
   ON his.finPaymentsVarIDetail (ValidFrom, ValidTo, DocID, AccountID);   
GO
