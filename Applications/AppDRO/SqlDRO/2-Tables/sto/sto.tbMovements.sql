IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoMovements_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoMovements]'))
	DROP INDEX [IX_stoMovements_ID_PERIOD_COLUMNS] ON [his].[stoMovements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Movements' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Movements] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Movements]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoMovements' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoMovements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Movements' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[Movements]
GO

CREATE TABLE [sto].[Movements](
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL Default(0),
	[Ing] [gen].[Doc] NOT NULL default(''),
	[IngID] [gen].[DocID] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL Default(0),
	[SNTInf] [bit] NOT NULL Default(0),
	[TransNum] [snt].[TransNum] NOT NULL Default(0),
	[UpdDate] [datetime] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Movements] PRIMARY KEY CLUSTERED 
(	[Doc] ASC, [DocID] ASC, [StockID] ASC, [WareHID] ASC, 
	[ProductID] ASC, [BatchID] ASC, [SerialID] ASC,
	[Ing] ASC, [IngID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Movements] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sto].[Movements] ADD CONSTRAINT [DF_Movements_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Movements]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Movements]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoMovements))   
GO

CREATE NONCLUSTERED INDEX IX_stoMovements_ID_PERIOD_COLUMNS   
   ON his.stoMovements (ValidFrom, ValidTo, Doc, DocID, StockID, WareHID, ProductID, BatchID, SerialID, Ing, IngID);   
GO
