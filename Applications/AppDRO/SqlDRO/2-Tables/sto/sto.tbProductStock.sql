IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoProductStock_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoProductStock]'))
	DROP INDEX [IX_stoProductStock_ID_PERIOD_COLUMNS] ON [his].[stoProductStock]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductStock' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[ProductStock] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoProductStock' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoProductStock]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductStock' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[ProductStock]
GO

CREATE TABLE [sto].[ProductStock](
	[StockID] [sto].[StockID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[Units] [int] NOT NULL Default(0),
	[Automated] [bit] NOT NULL DEFAULT(0),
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
	[QtyPOrd] [int] NOT NULL Default(0),
	[QtySOrd] [int] NOT NULL Default(0),
	[QtySMin] [int] NOT NULL Default(0),
	[QtySFal] [int] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.ProductStock] PRIMARY KEY CLUSTERED 
([StockID] ASC, [ProductID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.ProductStock] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[ProductStock] ADD CONSTRAINT [DF_ProductStock_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[ProductStock]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[ProductStock]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoProductStock))   
GO

CREATE NONCLUSTERED INDEX IX_stoProductStock_ID_PERIOD_COLUMNS   
   ON his.stoProductStock (ValidFrom, ValidTo, StockID, ProductID);   
GO

