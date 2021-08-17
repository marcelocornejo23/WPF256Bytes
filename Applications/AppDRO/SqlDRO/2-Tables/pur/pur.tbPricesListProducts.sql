IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purPricesListProducts_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purPricesListProducts]'))
	DROP INDEX [IX_purPricesListProducts_ID_PERIOD_COLUMNS] ON [his].[purPricesListProducts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PricesListProducts' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[PricesListProducts] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[PricesListProducts]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purPricesListProducts' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purPricesListProducts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PricesListProducts' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[PricesListProducts]
GO

CREATE TABLE [pur].[PricesListProducts](
	[PListID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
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
	[PTope] [money] NOT NULL Default(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.PricesListProducts] PRIMARY KEY CLUSTERED 
	([PListID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.PricesListProducts] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[PricesListProducts] ADD CONSTRAINT [DF_PPricesListProducts_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[PricesListProducts]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[PricesListProducts]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purPricesListProducts))   
GO
