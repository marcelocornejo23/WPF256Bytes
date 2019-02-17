IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purFacTypes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purFacTypes]'))
	DROP INDEX [IX_purFacTypes_ID_PERIOD_COLUMNS] ON [his].[purFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[FacTypes] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[FacTypes]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purFacTypes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[FacTypes]
GO

CREATE TABLE [pur].[FacTypes](
	[FacTypeID] [gen].[FacTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	IsDefault [bit] NOT NULL DEFAULT(0),
	[Enabled] [bit] NOT NULL default (1),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[DecPrice] [tinyint] NOT NULL Default(2),
	[UniPrice] [bit] NOT NULL Default(0),
	[DruPrice] [bit] NOT NULL Default(0),
	[EnabledPBase] [bit] NOT NULL Default(0),
	[EnabledDisc1] [bit] NOT NULL Default(1),
	[EnabledDisc2] [bit] NOT NULL Default(1),
	[EnabledPrice] [bit] NOT NULL Default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.FacTypes] PRIMARY KEY CLUSTERED 
([FacTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pur.FacTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.FacTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[FacTypes] ADD CONSTRAINT [DF_FacTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[FacTypes]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[FacTypes]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purFacTypes))   
GO

CREATE NONCLUSTERED INDEX IX_purFacTypes_ID_PERIOD_COLUMNS   
   ON his.purFacTypes (ValidFrom, ValidTo, FacTypeID);   
GO

