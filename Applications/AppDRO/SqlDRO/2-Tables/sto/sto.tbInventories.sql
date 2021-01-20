IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoInventories_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoInventories]'))
	DROP INDEX [IX_stoInventories_ID_PERIOD_COLUMNS] ON [his].[stoInventories]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoInventoriesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoInventoriesDetail]'))
	DROP INDEX [IX_stoInventoriesDetail_ID_PERIOD_COLUMNS] ON [his].[stoInventoriesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InventoriesDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[InventoriesDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Inventories' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Inventories] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoInventoriesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoInventoriesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoInventories' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoInventories]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InventoriesDetail' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[InventoriesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Inventories' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[Inventories]
GO

CREATE TABLE [sto].[Inventories](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('IN'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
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
 CONSTRAINT [PK_sto.Inventories] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Inventories] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Inventories] ADD CONSTRAINT [DF_Inventories_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [sto].[InventoriesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[QtyInv] [int] NOT NULL,
	[QtySer] [int] NOT NULL default(0),
	[QtySnt] [int] NOT NULL default(0),
	[Controlled] [bit] NOT NULL default(0),
	[Retained] [bit] NOT NULL default(0),
	[Serialized] [bit] NOT NULL default(0),
	[Labelled] [bit] NOT NULL default(0),
	[SNTInf] [bit] NOT NULL default(0),
	[ConUser] [dbo].[UserName] NOT NULL,
	[ConDate] [datetime] NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.InventoriesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [BatchID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.InventoriesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[InventoriesDetail] ADD CONSTRAINT [DF_InventoriesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


--HISTORY
ALTER TABLE [sto].[Inventories]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Inventories]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoInventories))   
GO

CREATE NONCLUSTERED INDEX IX_stoInventories_ID_PERIOD_COLUMNS   
   ON his.stoInventories (ValidFrom, ValidTo, DocID);   
GO 

ALTER TABLE [sto].[InventoriesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[InventoriesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoInventoriesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoInventoriesDetail_ID_PERIOD_COLUMNS   
   ON his.stoInventoriesDetail (ValidFrom, ValidTo, DocID, ProductID, BatchID);   
GO
