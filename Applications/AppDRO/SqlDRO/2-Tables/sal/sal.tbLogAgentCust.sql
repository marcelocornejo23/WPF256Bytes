IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salLogAgentCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salLogAgentCust]'))
	DROP INDEX [IX_salLogAgentCust_ID_PERIOD_COLUMNS] ON [his].[salLogAgentCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LogAgentCust' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[LogAgentCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[LogAgentCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salLogAgentCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salLogAgentCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LogAgentCust' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[LogAgentCust]
GO

CREATE TABLE [sal].[LogAgentCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[LogAgentID] [sal].[CustomerID] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.LogAgentCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [LogAgentID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.LogAgentCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[LogAgentCust] ADD CONSTRAINT [DF_LogAgentCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[LogAgentCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[LogAgentCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salLogAgentCust))   
GO

CREATE NONCLUSTERED INDEX IX_salLogAgentCust_ID_PERIOD_COLUMNS   
   ON his.salLogAgentCust (ValidFrom, ValidTo, CustomerID, LogAgentID);   
GO


