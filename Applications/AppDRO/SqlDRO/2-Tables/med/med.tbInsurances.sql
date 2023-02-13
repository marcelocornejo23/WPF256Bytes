IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_medInsurances_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[medInsurances]'))
	DROP INDEX [IX_medInsurances_ID_PERIOD_COLUMNS] ON [his].[medInsurances]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Insurances' AND TABLE_SCHEMA = 'med')
	BEGIN
		ALTER TABLE [med].[Insurances] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'medInsurances' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[medInsurances]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Insurances' AND TABLE_SCHEMA = 'med')
    DROP TABLE  [med].[Insurances]
GO

CREATE TABLE [med].[Insurances](
	[MedInsID] [med].[MedInsID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Description] [varchar](200) NOT NULL,
	[RNOS] [varchar](10) NOT NULL,
	[AdmID] [med].[AdmID] NOT NULL default(0),
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_med.Insurances] PRIMARY KEY CLUSTERED 
([MedInsID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UQ_med.Insurances] UNIQUE NONCLUSTERED 
([RNOS] ASC,[Active] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


ALTER TABLE [med].[Insurances]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [med].[Insurances]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.medInsurances))   
GO

