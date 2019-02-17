IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salFacTypeCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salFacTypeCust]'))
	DROP INDEX [IX_salFacTypeCust_ID_PERIOD_COLUMNS] ON [his].[salFacTypeCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeCust' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[FacTypeCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[FacTypeCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salFacTypeCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salFacTypeCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeCust' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[FacTypeCust]
GO

CREATE TABLE [sal].[FacTypeCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[Active] [dbo].[Active],
	IsDefault [bit] NOT NULL DEFAULT(0),
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.FacTypeCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [FacTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.FacTypeCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[FacTypeCust] ADD CONSTRAINT [DF_FacTypeCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[FacTypeCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[FacTypeCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacTypeCust))   
GO

CREATE NONCLUSTERED INDEX IX_salFacTypeCust_ID_PERIOD_COLUMNS   
   ON his.salFacTypeCust (ValidFrom, ValidTo, CustomerID, FacTypeID);   
GO

