IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_medDiagnoses_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[medDiagnoses]'))
	DROP INDEX [IX_medInsuraces_ID_PERIOD_COLUMNS] ON [his].[medDiagnoses]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Diagnoses' AND TABLE_SCHEMA = 'med')
	BEGIN
		ALTER TABLE [med].[Diagnoses] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'medDiagnoses' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[medDiagnoses]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Diagnoses' AND TABLE_SCHEMA = 'med')
    DROP TABLE  [med].[Diagnoses]
GO

CREATE TABLE [med].[Diagnoses](
	[DiagnoseID] [med].[DiagnoseID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_med.Diagnoses] PRIMARY KEY CLUSTERED 
([DiagnoseID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


ALTER TABLE [med].[Diagnoses]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [med].[Diagnoses]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.medDiagnoses))   
GO

