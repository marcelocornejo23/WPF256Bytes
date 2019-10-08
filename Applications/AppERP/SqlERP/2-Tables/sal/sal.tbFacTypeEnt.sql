IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salFacTypeEnt_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salFacTypeEnt]'))
	DROP INDEX [IX_salFacTypeEnt_ID_PERIOD_COLUMNS] ON [his].[salFacTypeEnt]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeEnt' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[FacTypeEnt] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[FacTypeEnt]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salFacTypeEnt' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salFacTypeEnt]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeEnt' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[FacTypeEnt]
GO

CREATE TABLE [sal].[FacTypeEnt](
	[EntityID] [int] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[Description] [varchar](30) NOT NULL,
	[Active] [dbo].[Active],
	[IsDefault] [bit] NOT NULL DEFAULT(0),
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[FacComID] [int] NOT NULL DEFAULT(0),
	[FacAccID] [int] NOT NULL DEFAULT(0),
	[FacDocID] [int] NOT NULL DEFAULT(0),
	[FacSalID] [int] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.FacTypeEnt] PRIMARY KEY CLUSTERED 
	([EntityID] ASC, [FacTypeID] ASC, [Description] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.FacTypeEnt] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[FacTypeEnt] ADD CONSTRAINT [DF_FacTypeEnt_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[FacTypeEnt]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[FacTypeEnt]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacTypeEnt))   
GO

CREATE NONCLUSTERED INDEX IX_salFacTypeEnt_ID_PERIOD_COLUMNS   
   ON his.salFacTypeEnt (ValidFrom, ValidTo, EntityID, FacTypeID, Description);   
GO

