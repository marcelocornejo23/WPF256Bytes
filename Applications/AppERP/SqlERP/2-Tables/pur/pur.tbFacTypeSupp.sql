IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purFacTypeSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purFacTypeSupp]'))
	DROP INDEX [IX_purFacTypeSupp_ID_PERIOD_COLUMNS] ON [his].[purFacTypeSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeSupp' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[FacTypeSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[FacTypeSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purFacTypeSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purFacTypeSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeSupp' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[FacTypeSupp]
GO

CREATE TABLE [pur].[FacTypeSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[Active] [dbo].[Active],
	IsDefault [bit] NOT NULL DEFAULT(0),
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[GciaTypeID] [int] NOT NULL,
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.FacTypeSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [FacTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.FacTypeSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[FacTypeSupp] ADD CONSTRAINT [DF_FacTypeSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[FacTypeSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[FacTypeSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purFacTypeSupp))   
GO

CREATE NONCLUSTERED INDEX IX_purFacTypeSupp_ID_PERIOD_COLUMNS   
   ON his.purFacTypeSupp (ValidFrom, ValidTo, SupplierID, FacTypeID);   
GO

