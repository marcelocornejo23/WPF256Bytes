IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoTransfers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoTransfers]'))
	DROP INDEX [IX_stoTransfers_ID_PERIOD_COLUMNS] ON [his].[stoTransfers]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoTransfersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoTransfersDetail]'))
	DROP INDEX [IX_stoTransfersDetail_ID_PERIOD_COLUMNS] ON [his].[stoTransfersDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransfersDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[TransfersDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Transfers' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Transfers] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoTransfersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoTransfersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoTransfers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoTransfers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransfersDetail' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[TransfersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Transfers' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[Transfers]
GO

CREATE TABLE [sto].[Transfers](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('TR'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
	[StockProdID] [sto].[StockID] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Transfers] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Transfers] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Transfers] ADD CONSTRAINT [DF_Transfers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


CREATE TABLE [sto].[TransfersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.TransfersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [WarehID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.TransfersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[TransfersDetail] ADD CONSTRAINT [DF_TransfersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

--HISTORY
ALTER TABLE [sto].[Transfers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Transfers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoTransfers))   
GO

CREATE NONCLUSTERED INDEX IX_stoTransfers_ID_PERIOD_COLUMNS   
   ON his.stoTransfers (ValidFrom, ValidTo, DocID);   
GO

ALTER TABLE [sto].[TransfersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[TransfersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoTransfersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoTransfersDetail_ID_PERIOD_COLUMNS   
   ON his.stoTransfersDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WarehID, SerialID);   
GO
