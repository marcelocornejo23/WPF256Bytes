IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_proProdPackSerials_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[proProdPackSerials]'))
	DROP INDEX [IX_proProdPackSerials_ID_PERIOD_COLUMNS] ON [his].[proProdPackSerials]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdPackSerials' AND TABLE_SCHEMA = 'pro')
	BEGIN
		ALTER TABLE [pro].[ProdPackSerials] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pro].[ProdPackSerials]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'proProdPackSerials' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[proProdPackSerials]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_proProdPacks_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[proProdPacks]'))
	DROP INDEX [IX_proProdPacks_ID_PERIOD_COLUMNS] ON [his].[proProdPacks]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdPacks' AND TABLE_SCHEMA = 'pro')
	BEGIN
		ALTER TABLE [pro].[ProdPacks] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pro].[ProdPacks]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'proProdPacks' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[proProdPacks]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdPackSerials' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProdPackSerials]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdPacks' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProdPacks]
GO

CREATE TABLE [pro].[ProdPacks](
	[PackID] [pro].[PackID] IDENTITY(1,1) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[Cancel] bit NOT NULL DEFAULT(0),
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,	
	[WarehID] [sto].[WarehID] NOT NULL,	
	[UnitPack] [pro].[UnitPack] NOT NULL,
	[LabelCode] [pro].[LabelCode] NOT NULL Default(''),	
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProdPacks] PRIMARY KEY CLUSTERED 
([PackID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProdPacks] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[ProdPacks] ADD CONSTRAINT [DF_ProdPacks_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pro].[ProdPacks]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pro].[ProdPacks]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.proProdPacks))   
GO

CREATE NONCLUSTERED INDEX IX_proProdPacks_ID_PERIOD_COLUMNS   
   ON his.proProdPacks (ValidFrom, ValidTo, PackID);   
GO

CREATE TABLE [pro].[ProdPackSerials](
	[PackID] [pro].[PackID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProdPackSerials] PRIMARY KEY CLUSTERED 
( [PackID] ASC, [SerialID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProdPackSerials] UNIQUE NONCLUSTERED 
( [rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[ProdPackSerials] ADD CONSTRAINT [DF_ProdPackSerials_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pro].[ProdPackSerials]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pro].[ProdPackSerials]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.proProdPackSerials))   
GO

CREATE NONCLUSTERED INDEX IX_proProdPackSerials_ID_PERIOD_COLUMNS   
   ON his.proProdPackSerials (ValidFrom, ValidTo, PackID, SerialID);   
GO


