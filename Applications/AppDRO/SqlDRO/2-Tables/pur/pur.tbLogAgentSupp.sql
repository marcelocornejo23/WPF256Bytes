IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purLogAgentSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purLogAgentSupp]'))
	DROP INDEX [IX_purLogAgentSupp_ID_PERIOD_COLUMNS] ON [his].[purLogAgentSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LogAgentSupp' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[LogAgentSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[LogAgentSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purLogAgentSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purLogAgentSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LogAgentSupp' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[LogAgentSupp]
GO

CREATE TABLE [pur].[LogAgentSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[LogAgentID] [pur].[SupplierID] NOT NULL,
	[Active] [dbo].[Active],
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.LogAgentSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [LogAgentID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.LogAgentSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[LogAgentSupp] ADD CONSTRAINT [DF_LogAgentSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[LogAgentSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[LogAgentSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purLogAgentSupp))   
GO

CREATE NONCLUSTERED INDEX IX_purLogAgentSupp_ID_PERIOD_COLUMNS   
   ON his.purLogAgentSupp (ValidFrom, ValidTo, SupplierID, LogAgentID);   
GO


