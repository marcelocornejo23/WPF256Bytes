IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purAccRel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purAccRel]'))
	DROP INDEX [IX_purAccRel_ID_PERIOD_COLUMNS] ON [his].[purAccRel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccRel' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[AccRel] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[AccRel]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purAccRel' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purAccRel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccRel' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[AccRel]
GO

CREATE TABLE [pur].[AccRel](
	[DocID] [gen].[DocID] NOT NULL,
	[DocIDD] [gen].[DocID] NOT NULL,
	[DocD] [gen].[DocAccount] NOT NULL,
	[DocIDC] [gen].[DocID] NOT NULL,
	[DocC] [gen].[DocAccount] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.AccRel] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [DocIDD] ASC, [DocIDC] Asc)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.AccRel] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[AccRel] ADD CONSTRAINT [DF_AccRel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[AccRel]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[AccRel]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAccRel))   
GO

CREATE NONCLUSTERED INDEX IX_purAccRel_ID_PERIOD_COLUMNS   
   ON his.purAccRel (ValidFrom, ValidTo, DocID, DocIDD, DocIDC);   
GO

