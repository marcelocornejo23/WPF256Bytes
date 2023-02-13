IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_medAdmAgreements_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[medAdmAgreements]'))
	DROP INDEX [IX_medInsuraces_ID_PERIOD_COLUMNS] ON [his].[medAdmAgreements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmAgreements' AND TABLE_SCHEMA = 'med')
	BEGIN
		ALTER TABLE [med].[AdmAgreements] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'medAdmAgreements' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[medAdmAgreements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmAgreements' AND TABLE_SCHEMA = 'med')
    DROP TABLE  [med].[AdmAgreements]
GO

CREATE TABLE [med].[AdmAgreements](
	[AdmID] [med].[AdmID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_med.AdmAgreements] PRIMARY KEY CLUSTERED 
([AdmID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


ALTER TABLE [med].[AdmAgreements]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [med].[AdmAgreements]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.medAdmAgreements))   
GO

