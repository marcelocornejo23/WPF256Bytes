IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purLaboratoriesSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purLaboratoriesSupp]'))
	DROP INDEX [IX_purLaboratoriesSupp_ID_PERIOD_COLUMNS] ON [his].[purLaboratoriesSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LaboratoriesSupp' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[LaboratoriesSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[LaboratoriesSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purLaboratoriesSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purLaboratoriesSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LaboratoriesSupp' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[LaboratoriesSupp]
GO

CREATE TABLE [pur].[LaboratoriesSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[SuppPayID] [pur].[SupplierID] NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.LaboratoriesSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [LaboratoryID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.LaboratoriesSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[LaboratoriesSupp] ADD CONSTRAINT [DF_LaboratoriesSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[LaboratoriesSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[LaboratoriesSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purLaboratoriesSupp))   
GO

CREATE NONCLUSTERED INDEX IX_purLaboratoriesSupp_ID_PERIOD_COLUMNS   
   ON his.purLaboratoriesSupp (ValidFrom, ValidTo, SupplierID, LaboratoryID);   
GO
