IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoStockControl_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoStockControl]'))
	DROP INDEX [IX_stoStockControl_ID_PERIOD_COLUMNS] ON [his].[stoStockControl]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoStockControlDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoStockControlDetail]'))
	DROP INDEX [IX_stoStockControlDetail_ID_PERIOD_COLUMNS] ON [his].[stoStockControlDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StockControlDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[StockControlDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StockControl' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[StockControl] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoStockControlDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoStockControlDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoStockControl' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoStockControl]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StockControlDetail' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[StockControlDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StockControl' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[StockControl]
GO

CREATE TABLE [sto].[StockControl](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('SC'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[CTempID] [pro].[CTempID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_sto.StockControl] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [sto].[StockControlDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[LabelCode] [pro].[LabelCode] NOT NULL,
	[Quantity] [int] NOT NULL,
	[Active] [bit] NOT NULL default(0),
	[Incidence] [bit] NOT NULL default(0),
	[Loss] [bit] NOT NULL default(0),
 CONSTRAINT [PK_sto.StockControlDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [WarehID] ASC, [SerialID] ASC, [LabelCode] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

--HISTORY
ALTER TABLE [sto].[StockControl]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[StockControl]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoStockControl))   
GO

CREATE NONCLUSTERED INDEX IX_stoStockControl_ID_PERIOD_COLUMNS   
   ON his.stoStockControl (ValidFrom, ValidTo, DocID);   
GO

ALTER TABLE [sto].[StockControlDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[StockControlDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoStockControlDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoStockControlDetail_ID_PERIOD_COLUMNS   
   ON his.stoStockControlDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, StockID, WarehID, SerialID, LabelCode);   
GO
