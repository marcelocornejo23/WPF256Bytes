IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsNeg_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsNeg]'))
	DROP INDEX [IX_stoAdjustmentsNeg_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsNegDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsNegDetail]'))
	DROP INDEX [IX_stoAdjustmentsNegDetail_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsNegDetail]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsNegCancel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsNegCancel]'))
	DROP INDEX [IX_stoAdjustmentsNegCancel_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsNegCancel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNegCancel' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsNegCancel] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNegDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsNegDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNeg' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsNeg] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsNegCancel' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsNegCancel]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsNegDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsNegDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsNeg' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsNeg]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNegCancel' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[AdjustmentsNegCancel]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNegDetail' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[AdjustmentsNegDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNeg' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[AdjustmentsNeg]
GO

CREATE TABLE [sto].[AdjustmentsNeg](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('AN'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL default(13),
	[DocCauseID] [gen].[StdCauseID],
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
 CONSTRAINT [PK_sto.AdjustmentsNeg] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsNeg] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[AdjustmentsNeg] ADD CONSTRAINT [DF_AdjustmentsNeg_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [sto].[AdjustmentsNegDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[QtyNeg] [int] NOT NULL,
	[QtyPos] [int] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.AdjustmentsNegDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [WarehID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsNegDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[AdjustmentsNegDetail] ADD CONSTRAINT [DF_AdjustmentsNegDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


CREATE TABLE [sto].[AdjustmentsNegCancel](
	[OrdID] [gen].[DocID] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.AdjustmentsNegCancel] PRIMARY KEY CLUSTERED 
	([OrdID] ASC, [Doc] ASC, [DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsNegCancel] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[AdjustmentsNegCancel] ADD CONSTRAINT [DF_AdjustmentsNegCancel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


--HISTORY
ALTER TABLE [sto].[AdjustmentsNeg]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsNeg]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsNeg))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsNeg_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsNeg (ValidFrom, ValidTo, DocID);   
GO 

ALTER TABLE [sto].[AdjustmentsNegDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsNegDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsNegDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsNegDetail_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsNegDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, StockID, WarehID, SerialID);   
GO

ALTER TABLE [sto].[AdjustmentsNegCancel]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsNegCancel]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsNegCancel))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsNegCancel_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsNegCancel (ValidFrom, ValidTo, OrdID, Doc, DocID, PackID, ProductID, BatchID, StockID, SerialID);   
GO 