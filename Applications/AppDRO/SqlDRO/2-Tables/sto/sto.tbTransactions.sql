IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoTransactions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoTransactions]'))
	DROP INDEX [IX_stoTransactions_ID_PERIOD_COLUMNS] ON [his].[stoTransactions]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Transactions' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Transactions] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Transactions]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoTransactions' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoTransactions]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Transactions' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[Transactions]
GO

CREATE TABLE [sto].[Transactions](
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL Default(0),
	[DocTyp] [gen].[Doc] NOT NULL default(''),
	[DocTypID] [gen].[DocID] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL Default(0),
	[SNTInf] [bit] NOT NULL default(0),
	[TransNum] [snt].[TransNum] NOT NULL Default(0),
	[UpdDate] [datetime] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Transactions] PRIMARY KEY CLUSTERED 
(	[Doc] ASC, [DocID] ASC, [StockID] ASC, [WarehID] ASC, 
	[ProductID] ASC, [BatchID] ASC, [SerialID] ASC,
	[DocTyp] ASC, [DocTypID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Transactions] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sto].[Transactions] ADD CONSTRAINT [DF_Transactions_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Transactions]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Transactions]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoTransactions))   
GO

CREATE NONCLUSTERED INDEX IX_stoTransactions_ID_PERIOD_COLUMNS   
   ON his.stoTransactions (ValidFrom, ValidTo, Doc, DocID, StockID, WarehID, ProductID, BatchID, SerialID, DocTyp, DocTypID);   
GO
