IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purLabPriceDocsColumns_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purLabPriceDocsColumns]'))
	DROP INDEX [IX_purLabPriceDocsColumns_ID_PERIOD_COLUMNS] ON [his].[purLabPriceDocsColumns]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabPriceDocsColumns' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[LabPriceDocsColumns] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[LabPriceDocsColumns]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purLabPriceDocsColumns' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purLabPriceDocsColumns]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabPriceDocsColumns' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[LabPriceDocsColumns]
GO

CREATE TABLE [pur].[LabPriceDocsColumns](
	[DocID] [int] NOT NULL,
	[ColID] [tinyint] NOT NULL,
	[ColNro] [tinyint] NOT NULL Default(0),
	[ColOrd] [tinyint] NOT NULL Default(0),
	[LabName] [varchar](50) NOT NULL Default(''),
	[Note] [gen].[Note],
 CONSTRAINT [PK_pur.LabPriceDocsColumns] PRIMARY KEY CLUSTERED 
	([DocID] ASC,[ColID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[LabPriceDocsColumns]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO

ALTER TABLE [pur].[LabPriceDocsColumns]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purLabPriceDocsColumns))   
GO

CREATE NONCLUSTERED INDEX IX_purLabPriceDocsColumns_ID_PERIOD_COLUMNS   
   ON his.purLabPriceDocsColumns (ValidFrom, ValidTo, DocID, ColID);   
GO


