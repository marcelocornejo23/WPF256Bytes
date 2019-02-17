IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accEntriesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accEntriesDetail]'))
	DROP INDEX [IX_accEntriesDetail_ID_PERIOD_COLUMNS] ON [his].[accEntriesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'EntriesDetail' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[EntriesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[EntriesDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accEntriesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accEntriesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'EntriesDetail' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[EntriesDetail]
GO
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accEntries_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accEntries]'))
	DROP INDEX [IX_accEntries_ID_PERIOD_COLUMNS] ON [his].[accEntries]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Entries' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[Entries] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[Entries]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accEntries' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accEntries]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Entries' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[Entries]
GO

CREATE TABLE [acc].[Entries](
	[EntryID] [acc].[EntryID] IDENTITY(1,1) NOT NULL,
	[EntDate] [smalldatetime] NOT NULL,
	[SubDiaID] [acc].[SubDiaID] NOT NULL,
	[EntDesc] [varchar](100) NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[StdID] [gen].[StdID],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.Entries] PRIMARY KEY CLUSTERED 
	([EntryID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.Entries] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[Entries] ADD CONSTRAINT [DF_Entries_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[Entries]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[Entries]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accEntries))   
GO

CREATE NONCLUSTERED INDEX IX_accEntries_ID_PERIOD_COLUMNS   
   ON his.accEntries (ValidFrom, ValidTo, EntryID);   
GO


CREATE TABLE [acc].[EntriesDetail](
	[EntryID] [acc].[EntryID] NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[IsDebit] [bit] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.EntriesDetail] PRIMARY KEY CLUSTERED 
	([EntryID] ASC, [AccountID] ASC, [IsDebit] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.EntriesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[EntriesDetail] ADD CONSTRAINT [DF_EntriesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[EntriesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[EntriesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accEntriesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_accEntriesDetail_ID_PERIOD_COLUMNS   
   ON his.accEntriesDetail (ValidFrom, ValidTo, EntryID, AccountID, IsDebit);   
GO

