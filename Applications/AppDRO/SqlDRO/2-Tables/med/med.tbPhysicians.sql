IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_medPhysicians_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[medPhysicians]'))
	DROP INDEX [IX_medInsuraces_ID_PERIOD_COLUMNS] ON [his].[medPhysicians]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Physicians' AND TABLE_SCHEMA = 'med')
	BEGIN
		ALTER TABLE [med].[Physicians] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'medPhysicians' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[medPhysicians]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Physicians' AND TABLE_SCHEMA = 'med')
    DROP TABLE  [med].[Physicians]
GO

CREATE TABLE [med].[Physicians](
	[PhysicianID] [med].[PhysicianID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[MatriculaProvincial] [med].[Matricula] NOT NULL,
	[MatriculaNacional] [med].[Matricula] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_med.Physicians] PRIMARY KEY CLUSTERED 
([PhysicianID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


ALTER TABLE [med].[Physicians]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [med].[Physicians]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.medPhysicians))   
GO

