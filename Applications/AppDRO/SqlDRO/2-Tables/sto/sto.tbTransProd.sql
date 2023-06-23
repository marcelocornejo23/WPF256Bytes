IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoTransProd_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoTransProd]'))
	DROP INDEX [IX_stoTransProd_ID_PERIOD_COLUMNS] ON [his].[stoTransProd]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoTransProdDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoTransProdDetail]'))
	DROP INDEX [IX_stoTransProdDetail_ID_PERIOD_COLUMNS] ON [his].[stoTransProdDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransProdDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[TransProdDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransProd' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[TransProd] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoTransProdDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoTransProdDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoTransProd' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoTransProd]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransProdDetail' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[TransProdDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransProd' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[TransProd]
GO

CREATE TABLE [sto].[TransProd](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('TP'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[ProductID1] [pro].[ProductID] NOT NULL,
	[ProductID2] [pro].[ProductID] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_sto.TransProd] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [sto].[TransProdDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
 CONSTRAINT [PK_sto.TransProdDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [WarehID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]) ON [PRIMARY]
GO

--HISTORY
ALTER TABLE [sto].[TransProd]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[TransProd]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoTransProd))   
GO

CREATE NONCLUSTERED INDEX IX_stoTransProd_ID_PERIOD_COLUMNS   
   ON his.stoTransProd (ValidFrom, ValidTo, DocID);   
GO

ALTER TABLE [sto].[TransProdDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[TransProdDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoTransProdDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoTransProdDetail_ID_PERIOD_COLUMNS   
   ON his.stoTransProdDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WarehID, SerialID);   
GO
