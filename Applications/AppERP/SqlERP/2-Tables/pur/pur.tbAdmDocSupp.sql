IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purAdmDocSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purAdmDocSupp]'))
	DROP INDEX [IX_purAdmDocSupp_ID_PERIOD_COLUMNS] ON [his].[purAdmDocSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocSupp' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[AdmDocSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[AdmDocSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purAdmDocSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purAdmDocSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocSupp' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[AdmDocSupp]
GO

CREATE TABLE [pur].[AdmDocSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[AdmDocID] [gen].[AdmDocID] NOT NULL,
	[Active] [dbo].[Active],
	[ExpDate] [smalldatetime] NULL,
	[FileID] [int] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.AdmDocSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [AdmDocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.AdmDocSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[AdmDocSupp] ADD CONSTRAINT [DF_AdmDocSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[AdmDocSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[AdmDocSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAdmDocSupp))   
GO

CREATE NONCLUSTERED INDEX IX_purAdmDocSupp_ID_PERIOD_COLUMNS   
   ON his.purAdmDocSupp (ValidFrom, ValidTo, SupplierID, AdmDocID);   
GO

