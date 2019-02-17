IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoProdExpBatchs_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoProdExpBatchs]'))
	DROP INDEX [IX_stoProdExpBatchs_ID_PERIOD_COLUMNS] ON [his].[stoProdExpBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdExpBatchs' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[ProdExpBatchs] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[ProdExpBatchs]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoProdExpBatchs' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoProdExpBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdExpBatchs' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[ProdExpBatchs]
GO

CREATE TABLE [sto].[ProdExpBatchs](
	[StockID] [sto].[StockID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[Units] [int] NOT NULL Default(0),
	[WStoCon] [int] NOT NULL Default(0),
	[WStoEti] [int] NOT NULL Default(0),
	[WStoSer] [int] NOT NULL Default(0),
	[WStoSnt] [int] NOT NULL Default(0),
	[WStoRep] [int] NOT NULL Default(0),
	[WStoRev] [int] NOT NULL Default(0),
	[WStoAut] [int] NOT NULL Default(0),
	[WRetDev] [int] NOT NULL Default(0),
	[WRetSnv] [int] NOT NULL Default(0),
	[WRetDec] [int] NOT NULL Default(0),
	[WRetDes] [int] NOT NULL Default(0),
	[WRetFal] [int] NOT NULL Default(0),
	[WRetIng] [int] NOT NULL Default(0),
	[WRetRdv] [int] NOT NULL Default(0),
	[WRetSnt] [int] NOT NULL Default(0),	
	[WStoMan] As (Units-(WStoCon+WStoEti+WStoSer+WStoSnt+WStoRep+WStoRev+WStoAut+
		WRetDev+WRetSnv+WRetDec+WRetDes+WRetFal+WRetIng+WRetRdv+WRetSnt)) PERSISTED,
	[QtySRes] [int] NOT NULL Default(0),
	[QtySSeg] [int] NOT NULL Default(0),
	[QtySAdj] [int] NOT NULL Default(0),
	[QtyPMan] [int] NOT NULL Default(0),
	[QtyPAut] [int] NOT NULL Default(0),
	[QtyDisp] As (Units-(QtySRes+QtySSeg+QtySAdj+
		WRetDev+WRetSnv+WRetDec+WRetDes+WRetFal+WRetIng+WRetRdv+WRetSnt)) PERSISTED,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.ProdExpBatchs] PRIMARY KEY CLUSTERED 
([StockID] ASC, [ProductID] ASC, [ExpDate] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.ProdExpBatchs] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sto].[ProdExpBatchs] ADD CONSTRAINT [DF_ProdExpBatchs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[ProdExpBatchs]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[ProdExpBatchs]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoProdExpBatchs))   
GO

CREATE NONCLUSTERED INDEX IX_stoProdExpBatchs_ID_PERIOD_COLUMNS   
   ON his.stoProdExpBatchs (ValidFrom, ValidTo, StockID, ProductID, ExpDate);   
GO

