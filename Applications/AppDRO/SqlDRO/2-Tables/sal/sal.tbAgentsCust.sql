IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salAgentsCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salAgentsCust]'))
	DROP INDEX [IX_salAgentsCust_ID_PERIOD_COLUMNS] ON [his].[salAgentsCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AgentsCust' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[AgentsCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[AgentsCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salAgentsCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salAgentsCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AgentsCust' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[AgentsCust]
GO

CREATE TABLE [sal].[AgentsCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[AgentID] [snt].[AgentID] NOT NULL,
	[Active] [dbo].[Active],
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.AgentsCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [AgentID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AgentsCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[AgentsCust] ADD CONSTRAINT [DF_AgentsCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[AgentsCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[AgentsCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAgentsCust))   
GO

CREATE NONCLUSTERED INDEX IX_salAgentsCust_ID_PERIOD_COLUMNS   
   ON his.salAgentsCust (ValidFrom, ValidTo, CustomerID, AgentID);   
GO


