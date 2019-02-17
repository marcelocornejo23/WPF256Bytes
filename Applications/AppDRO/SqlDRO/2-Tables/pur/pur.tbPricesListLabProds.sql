IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purPricesListLabProds_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purPricesListLabProds]'))
	DROP INDEX [IX_purPricesListLabProds_ID_PERIOD_COLUMNS] ON [his].[purPricesListLabProds]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PricesListLabProds' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[PricesListLabProds] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[PricesListLabProds]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purPricesListLabProds' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purPricesListLabProds]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PricesListLabProds' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[PricesListLabProds]
GO

CREATE TABLE [pur].[PricesListLabProds](
	[LaboratoryID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[AlfaBetaID] [int] NOT NULL Default(0),
	[LabCode] [varchar](20) Default(''),
	[DisCode] [varchar](20) Default(''),
	[BarCode] [varchar](13) Default(''),
	[Troquel] [varchar](8) Default(''),
	[Gtin] [varchar](14) Default(''),
	[LabProduct] [varchar](100) Default(''),
	[LabDetail] [varchar](100) Default(''),
	[DatAdic] [varchar](100) Default(''),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.PricesListLabProds] PRIMARY KEY CLUSTERED 
	([LaboratoryID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.PricesListLabProds] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[PricesListLabProds] ADD CONSTRAINT [DF_PPricesListLabProds_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[PricesListLabProds]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[PricesListLabProds]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purPricesListLabProds))   
GO

CREATE NONCLUSTERED INDEX IX_purPricesListLabProds_ID_PERIOD_COLUMNS   
   ON his.purPricesListLabProds (ValidFrom, ValidTo, LaboratoryID, ProductID);   
GO
