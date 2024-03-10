IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purLabPricesListColsDefs_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purLabPricesListColsDefs]'))
	DROP INDEX [IX_purLabPricesListColsDefs_ID_PERIOD_COLUMNS] ON [his].[purLabPricesListColsDefs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabPricesListColsDefs' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[LabPricesListColsDefs] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[LabPricesListColsDefs]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purLabPricesListColsDefs' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purLabPricesListColsDefs]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabPricesListColsDefs' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[LabPricesListColsDefs]
GO

CREATE TABLE [pur].[LabPricesListColsDefs](
	[DocID] [int] NOT NULL,
	[ColID] [tinyint] NOT NULL,
	[ColNro] [tinyint] NOT NULL Default(0),
	[ColOrd] [tinyint] NOT NULL Default(0),
	[LabName] [varchar](50) NOT NULL Default(''),
	[Note] [gen].[Note],
 CONSTRAINT [PK_pur.LabPricesListColsDefs] PRIMARY KEY CLUSTERED 
	([DocID] ASC,[ColID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[LabPricesListColsDefs]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO

ALTER TABLE [pur].[LabPricesListColsDefs]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purLabPricesListColsDefs))   
GO

CREATE NONCLUSTERED INDEX IX_purLabPricesListColsDefs_ID_PERIOD_COLUMNS   
   ON his.purLabPricesListColsDefs (ValidFrom, ValidTo, DocID, ColID);   
GO
