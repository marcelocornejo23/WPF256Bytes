IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoSerOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoSerOrders]'))
	DROP INDEX [IX_stoSerOrders_ID_PERIOD_COLUMNS] ON [his].[stoSerOrders]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SerOrders' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[SerOrders] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[SerOrders]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoSerOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoSerOrders]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SerOrders' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[SerOrders]
GO

CREATE TABLE [sto].[SerOrders](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('OS'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL default(3),
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[Ing] [gen].[Doc] NOT NULL,
	[IngID] [gen].[DocID] NOT NULL,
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
 CONSTRAINT [PK_sto.SerOrders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.SerOrders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[SerOrders] ADD CONSTRAINT [DF_SerOrders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[SerOrders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[SerOrders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoSerOrders))   
GO

CREATE NONCLUSTERED INDEX IX_stoSerOrders_ID_PERIOD_COLUMNS   
   ON his.stoSerOrders (ValidFrom, ValidTo, DocID);   
GO
