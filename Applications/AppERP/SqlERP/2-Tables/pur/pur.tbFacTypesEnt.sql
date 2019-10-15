IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purFacTypesEnt_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purFacTypesEnt]'))
	DROP INDEX [IX_purFacTypesEnt_ID_PERIOD_COLUMNS] ON [his].[purFacTypesEnt]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypesEnt' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[FacTypesEnt] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[FacTypesEnt]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purFacTypesEnt' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purFacTypesEnt]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypesEnt' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[FacTypesEnt]
GO

CREATE TABLE [pur].[FacTypesEnt](
	[EntityID] [int] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL DEFAULT(0),
	[Description] [varchar](30) NOT NULL,
	[Active] [dbo].[Active],
	IsDefault [bit] NOT NULL DEFAULT(0),
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[FacComID] [int] NOT NULL DEFAULT(0),
	[FacAccID] [int] NOT NULL DEFAULT(0),
	[FacExtID] [int] NOT NULL default(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.FacTypesEnt] PRIMARY KEY CLUSTERED 
	([EntityID] ASC, [FacTypeID] ASC, [Description] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.FacTypesEnt] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[FacTypesEnt] ADD CONSTRAINT [DF_FacTypesEnt_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[FacTypesEnt]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[FacTypesEnt]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purFacTypesEnt))   
GO

CREATE NONCLUSTERED INDEX IX_purFacTypesEnt_ID_PERIOD_COLUMNS   
   ON his.purFacTypesEnt (ValidFrom, ValidTo, EntityID, FacTypeID, Description);   
GO

