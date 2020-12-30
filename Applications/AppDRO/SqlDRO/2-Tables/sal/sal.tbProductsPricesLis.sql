IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salProductsPricesLis_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salProductsPricesLis]'))
	DROP INDEX [IX_salProductsPricesLis_ID_PERIOD_COLUMNS] ON [his].[salProductsPricesLis]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductsPricesLis' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[ProductsPricesLis] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[ProductsPricesLis]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salProductsPricesLis' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salProductsPricesLis]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductsPricesLis' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[ProductsPricesLis]
GO

CREATE TABLE [sal].[ProductsPricesLis](
	[PListID] [sal].[PListID] NOT NULL,
	[ProductID] [int] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[PBase] [money] NOT NULL Default(0),
	[PTope] [money] NOT NULL Default(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.ProductsPricesLis] PRIMARY KEY CLUSTERED 
	([PListID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.ProductsPricesLis] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[ProductsPricesLis] ADD CONSTRAINT [DF_PProductsPricesLis_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[ProductsPricesLis]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[ProductsPricesLis]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salProductsPricesLis))   
GO
