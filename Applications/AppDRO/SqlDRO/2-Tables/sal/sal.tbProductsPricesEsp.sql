IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salProductsPricesEsp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salProductsPricesEsp]'))
	DROP INDEX [IX_salProductsPricesEsp_ID_PERIOD_COLUMNS] ON [his].[salProductsPricesEsp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductsPricesEsp' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[ProductsPricesEsp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[ProductsPricesEsp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salProductsPricesEsp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salProductsPricesEsp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductsPricesEsp' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[ProductsPricesEsp]
GO

CREATE TABLE [sal].[ProductsPricesEsp](
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[ProductID] [int] NOT NULL,
	[Disc1] [gen].[Disc1] NOT NULL,
	[Disc2] [gen].[Disc2] NOT NULL,
	[PTope] [money] NOT NULL Default(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.ProductsPricesEsp] PRIMARY KEY CLUSTERED 
	([InvTypeID] ASC, [CustomerID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.ProductsPricesEsp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[ProductsPricesEsp] ADD CONSTRAINT [DF_PProductsPricesEsp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[ProductsPricesEsp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[ProductsPricesEsp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salProductsPricesEsp))   
GO

