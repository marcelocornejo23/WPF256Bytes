IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_sntAdmDocs_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[sntAdmDocs]'))
	DROP INDEX [IX_sntAdmDocs_ID_PERIOD_COLUMNS] ON [his].[sntAdmDocs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocs' AND TABLE_SCHEMA = 'snt')
	BEGIN
		ALTER TABLE [snt].[AdmDocs] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [snt].[AdmDocs]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'sntAdmDocs' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[sntAdmDocs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocs' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[AdmDocs]
GO

CREATE TABLE [snt].[AdmDocs](
	[AgentID] [snt].[AgentID] NOT NULL,
	[AdmDocID] [gen].[AdmDocID] NOT NULL,
	[Active] [dbo].[Active],
	[DueDate] [smalldatetime] NULL,
	[FileID] [int] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_snt.AdmDocs] PRIMARY KEY CLUSTERED 
	([AgentID] ASC, [AdmDocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_snt.AdmDocs] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [snt].[AdmDocs] ADD CONSTRAINT [DF_AdmDocs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [snt].[AdmDocs]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [snt].[AdmDocs]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.sntAdmDocs))   
GO

CREATE NONCLUSTERED INDEX IX_sntAdmDocs_ID_PERIOD_COLUMNS   
   ON his.sntAdmDocs (ValidFrom, ValidTo, AgentID, AdmDocID);   
GO

