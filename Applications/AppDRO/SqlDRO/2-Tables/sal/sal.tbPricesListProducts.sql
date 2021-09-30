IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salPricesListProducts_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salPricesListProducts]'))
	DROP INDEX [IX_salPricesListProducts_ID_PERIOD_COLUMNS] ON [his].[salPricesListProducts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PricesListProducts' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[PricesListProducts] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[PricesListProducts]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salPricesListProducts' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salPricesListProducts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PricesListProducts' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[PricesListProducts]
GO

CREATE TABLE [sal].[PricesListProducts](
	[PListID] [sal].[PListID] NOT NULL,
	[ProductID] [int] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[PBase] [money] NOT NULL Default(0),
	[PTope] [money] NOT NULL Default(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.PricesListProducts] PRIMARY KEY CLUSTERED 
	([PListID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.PricesListProducts] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[PricesListProducts] ADD CONSTRAINT [DF_PPricesListProducts_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[PricesListProducts]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[PricesListProducts]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salPricesListProducts))   
GO
