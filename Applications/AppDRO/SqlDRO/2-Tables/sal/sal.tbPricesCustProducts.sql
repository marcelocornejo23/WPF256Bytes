IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salPricesCustProducts_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salPricesCustProducts]'))
	DROP INDEX [IX_salPricesCustProducts_ID_PERIOD_COLUMNS] ON [his].[salPricesCustProducts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PricesCustProducts' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[PricesCustProducts] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[PricesCustProducts]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salPricesCustProducts' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salPricesCustProducts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PricesCustProducts' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[PricesCustProducts]
GO

CREATE TABLE [sal].[PricesCustProducts](
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[ProductID] [int] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[PTope] [money] NOT NULL Default(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.PricesCustProducts] PRIMARY KEY CLUSTERED 
	([InvTypeID] ASC, [CustomerID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.PricesCustProducts] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[PricesCustProducts] ADD CONSTRAINT [DF_PPricesCustProducts_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[PricesCustProducts]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[PricesCustProducts]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salPricesCustProducts))   
GO

