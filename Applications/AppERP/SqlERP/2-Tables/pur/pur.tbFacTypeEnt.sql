IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purFacTypeEnt_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purFacTypeEnt]'))
	DROP INDEX [IX_purFacTypeEnt_ID_PERIOD_COLUMNS] ON [his].[purFacTypeEnt]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeEnt' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[FacTypeEnt] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[FacTypeEnt]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purFacTypeEnt' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purFacTypeEnt]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeEnt' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[FacTypeEnt]
GO

CREATE TABLE [pur].[FacTypeEnt](
	[EntityID] [int] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[Description] [varchar](30) NOT NULL,
	[Active] [dbo].[Active],
	IsDefault [bit] NOT NULL DEFAULT(0),
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[FacComID] [int] NOT NULL DEFAULT(0),
	[FacAccID] [int] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.FacTypeEnt] PRIMARY KEY CLUSTERED 
	([EntityID] ASC, [FacTypeID] ASC, [Description] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.FacTypeEnt] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[FacTypeEnt] ADD CONSTRAINT [DF_FacTypeEnt_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[FacTypeEnt]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[FacTypeEnt]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purFacTypeEnt))   
GO

CREATE NONCLUSTERED INDEX IX_purFacTypeEnt_ID_PERIOD_COLUMNS   
   ON his.purFacTypeEnt (ValidFrom, ValidTo, EntityID, FacTypeID, Description);   
GO

