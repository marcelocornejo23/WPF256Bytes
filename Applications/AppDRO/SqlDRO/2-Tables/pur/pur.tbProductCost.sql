IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoProductCost_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoProductCost]'))
	DROP INDEX [IX_stoProductCost_ID_PERIOD_COLUMNS] ON [his].[stoProductCost]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductCost' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [pur].[ProductCost] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[ProductCost]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoProductCost' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoProductCost]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductCost' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [pur].[ProductCost]
GO

CREATE TABLE [pur].[ProductCost](
	[CostID] [pur].[CostID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[PriceLisFix] [bit] NOT NULL Default(0),
	[PriceLis] [money] NOT NULL Default(0),
	[Disc1] [gen].[DiscP] NOT NULL Default(0),
	[Disc2] [gen].[DiscP] NOT NULL Default(0),
	[Disc3] [gen].[DiscP] NOT NULL Default(0),
	[Disc4] [gen].[DiscP] NOT NULL Default(0),
	[QtyIng] [int] NOT NULL Default(0),
	[QtyPay] [int] NOT NULL Default(0),
	[PriceFix] [money] NOT NULL Default(0),
	[Note] [gen].[Note] NOT NULL,
	[UpdTypeID] [tinyint] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.ProductCost] PRIMARY KEY CLUSTERED 
([CostID] ASC, [ProductID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.ProductCost] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[ProductCost] ADD CONSTRAINT [DF_ProductCost_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[ProductCost]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[ProductCost]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoProductCost))   
GO

CREATE NONCLUSTERED INDEX IX_stoProductCost_ID_PERIOD_COLUMNS   
   ON his.stoProductCost (ValidFrom, ValidTo, CostID, ProductID);   
GO

