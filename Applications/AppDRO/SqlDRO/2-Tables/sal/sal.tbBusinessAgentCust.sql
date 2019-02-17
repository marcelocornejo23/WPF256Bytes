IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salBusinessAgentCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salBusinessAgentCust]'))
	DROP INDEX [IX_salBusinessAgentCust_ID_PERIOD_COLUMNS] ON [his].[salBusinessAgentCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BusinessAgentCust' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[BusinessAgentCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[BusinessAgentCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salBusinessAgentCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salBusinessAgentCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BusinessAgentCust' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[BusinessAgentCust]
GO

CREATE TABLE [sal].[BusinessAgentCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[BAgentID] [sal].[BAgentID] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[PerSale] [smallmoney] NOT NULL DEFAULT(0),
	[PerPaid] [smallmoney] NOT NULL DEFAULT(0),
	[MinSale] [money] NOT NULL DEFAULT(0),
	[FacTypeID] [gen].[FacTypeID] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.BusinessAgentCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [BAgentID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.BusinessAgentCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[BusinessAgentCust] ADD CONSTRAINT [DF_BusinessAgentCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[BusinessAgentCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[BusinessAgentCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salBusinessAgentCust))   
GO

CREATE NONCLUSTERED INDEX IX_salBusinessAgentCust_ID_PERIOD_COLUMNS   
   ON his.salBusinessAgentCust (ValidFrom, ValidTo, CustomerID, BAgentID);   
GO
