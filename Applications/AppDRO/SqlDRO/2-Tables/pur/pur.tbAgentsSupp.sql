IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purAgentsSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purAgentsSupp]'))
	DROP INDEX [IX_purAgentsSupp_ID_PERIOD_COLUMNS] ON [his].[purAgentsSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AgentsSupp' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[AgentsSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[AgentsSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purAgentsSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purAgentsSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AgentsSupp' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[AgentsSupp]
GO

CREATE TABLE [pur].[AgentsSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[AgentID] [snt].[AgentID] NOT NULL,
	[Active] [dbo].[Active],
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.AgentsSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [AgentID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.AgentsSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[AgentsSupp] ADD CONSTRAINT [DF_AgentsSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[AgentsSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[AgentsSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAgentsSupp))   
GO

CREATE NONCLUSTERED INDEX IX_purAgentsSupp_ID_PERIOD_COLUMNS   
   ON his.purAgentsSupp (ValidFrom, ValidTo, SupplierID, AgentID);   
GO
