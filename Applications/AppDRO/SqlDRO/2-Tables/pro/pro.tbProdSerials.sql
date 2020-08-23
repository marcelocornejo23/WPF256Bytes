IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_proProdSerials_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[proProdSerials]'))
	DROP INDEX [IX_proProdSerials_ID_PERIOD_COLUMNS] ON [his].[proProdSerials]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdSerials' AND TABLE_SCHEMA = 'pro')
	BEGIN
		ALTER TABLE [pro].[ProdSerials] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pro].[ProdSerials]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'proProdSerials' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[proProdSerials]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdSerials' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProdSerials]
GO

CREATE TABLE [pro].[ProdSerials](
	[SerialID] [pro].[SerialID] IDENTITY(1,1) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,	
	[WarehID] [sto].[WarehID] NOT NULL,	
	[Doc] [gen].[Doc] NOT NULL,
	[IngID] [gen].[DocID] NOT NULL,	
	[SerieLength] [tinyint] NOT NULL,
	[TraceCode] [pro].[TraceCode] NOT NULL,	
	[LabelCode] [pro].[LabelCode] NOT NULL,	
	[UnitItem] [pro].[UnitItem] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL DEFAULT (0),
	[Labelled] [bit] NOT NULL DEFAULT (0),
	[SNTInf] [snt].[SNTInf] NOT NULL,	
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProdSerials] PRIMARY KEY CLUSTERED 
([SerialID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pro.ProdSerials_TraceCode] UNIQUE NONCLUSTERED 
(	[TraceCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pro.ProdSerials_LabelCode] UNIQUE NONCLUSTERED 
(	[LabelCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProdSerials] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[ProdSerials] ADD CONSTRAINT [DF_ProdSerials_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pro].[ProdSerials]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pro].[ProdSerials]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.proProdSerials))   
GO

CREATE NONCLUSTERED INDEX IX_proProdSerials_ID_PERIOD_COLUMNS   
   ON his.proProdSerials (ValidFrom, ValidTo, SerialID);   
GO
