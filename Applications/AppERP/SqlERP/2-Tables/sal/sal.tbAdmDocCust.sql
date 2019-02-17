IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salAdmDocCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salAdmDocCust]'))
	DROP INDEX [IX_salAdmDocCust_ID_PERIOD_COLUMNS] ON [his].[salAdmDocCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocCust' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[AdmDocCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[AdmDocCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salAdmDocCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salAdmDocCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocCust' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[AdmDocCust]
GO

CREATE TABLE [sal].[AdmDocCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[AdmDocID] [gen].[AdmDocID] NOT NULL,
	[Active] [dbo].[Active],
	[ExpDate] [smalldatetime] NULL,
	[FileID] [int] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.AdmDocCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [AdmDocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AdmDocCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[AdmDocCust] ADD CONSTRAINT [DF_AdmDocCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[AdmDocCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[AdmDocCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAdmDocCust))   
GO

CREATE NONCLUSTERED INDEX IX_salAdmDocCust_ID_PERIOD_COLUMNS   
   ON his.salAdmDocCust (ValidFrom, ValidTo, CustomerID, AdmDocID);   
GO
