IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_qmsDetours_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[qmsDetours]'))
	DROP INDEX [IX_qmsDetours_ID_PERIOD_COLUMNS] ON [his].[qmsDetours]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Detours' AND TABLE_SCHEMA = 'qms')
	BEGIN
		ALTER TABLE [qms].[Detours] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [qms].[Detours]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'qmsDetours' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[qmsDetours]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Detours' AND TABLE_SCHEMA = 'qms')
    DROP TABLE  [qms].[Detours]
GO

CREATE TABLE [qms].[Detours](
	[DocID] [gen].[DocID] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[Severity] [gen].[Severity] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.Detours] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.Detours] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [qms].[Detours] ADD CONSTRAINT [DF_Detours_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [qms].[Detours]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [qms].[Detours]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.qmsDetours))   
GO

CREATE NONCLUSTERED INDEX IX_qmsDetours_ID_PERIOD_COLUMNS   
   ON his.qmsDetours (ValidFrom, ValidTo, DocID);   
GO

