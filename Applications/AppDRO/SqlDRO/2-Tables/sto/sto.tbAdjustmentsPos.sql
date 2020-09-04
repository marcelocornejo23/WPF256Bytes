IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsPos_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsPos]'))
	DROP INDEX [IX_stoAdjustmentsPos_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsPos]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsPosDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsPosDetail]'))
	DROP INDEX [IX_stoAdjustmentsPosDetail_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsPosDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsPosDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsPosDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsPos' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsPos] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsPosDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsPosDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsPos' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsPos]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsPosDetail' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[AdjustmentsPosDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsPos' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[AdjustmentsPos]
GO

CREATE TABLE [sto].[AdjustmentsPos](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('AP'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL default(7),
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
 CONSTRAINT [PK_sto.AdjustmentsPos] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsPos] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[AdjustmentsPos] ADD CONSTRAINT [DF_AdjustmentsPos_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


CREATE TABLE [sto].[AdjustmentsPosDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.AdjustmentsPosDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [WarehID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsPosDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[AdjustmentsPosDetail] ADD CONSTRAINT [DF_AdjustmentsPosDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[AdjustmentsPos]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsPos]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsPos))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsPos_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsPos (ValidFrom, ValidTo, DocID);   
GO 

ALTER TABLE [sto].[AdjustmentsPosDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsPosDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsPosDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsPosDetail_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsPosDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, StockID, WarehID, SerialID);   
GO 
