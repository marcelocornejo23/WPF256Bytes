IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purReceivingsRev_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purReceivingsRev]'))
	DROP INDEX [IX_purReceivingsRev_ID_PERIOD_COLUMNS] ON [his].[purReceivingsRev]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purReceivingsRevDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purReceivingsRevDetail]'))
	DROP INDEX [IX_purReceivingsRevDetail_ID_PERIOD_COLUMNS] ON [his].[purReceivingsRevDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ReceivingsRevDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[ReceivingsRevDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ReceivingsRev' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[ReceivingsRev] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purReceivingsRevDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purReceivingsRevDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purReceivingsRev' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purReceivingsRev]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ReceivingsRevDetail' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[ReceivingsRevDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ReceivingsRev' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[ReceivingsRev]
GO

CREATE TABLE [pur].[ReceivingsRev](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('IR'),
	[IngID] [gen].[DocID] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_pur.ReceivingsRev] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [pur].[ReceivingsRevDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[QtyAnn] [int] NOT NULL default(0),
	[QtyDev] [int] NOT NULL default(0),
	[QtyDes] [int] NOT NULL default(0),
	[QtySto] [int] NOT NULL default(0),
	[Finalized] [bit] NOT NULL default(0),
 CONSTRAINT [PK_pur.ReceivingsRevDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

--HISTORY
ALTER TABLE [pur].[ReceivingsRev]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[ReceivingsRev]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purReceivingsRev))   
GO

CREATE NONCLUSTERED INDEX IX_purReceivingsRev_ID_PERIOD_COLUMNS   
   ON his.purReceivingsRev (ValidFrom, ValidTo, DocID);   
GO

ALTER TABLE [pur].[ReceivingsRevDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[ReceivingsRevDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purReceivingsRevDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purReceivingsRevDetail_ID_PERIOD_COLUMNS   
   ON his.purReceivingsRevDetail (ValidFrom, ValidTo, DocID, ProductID, BatchID);   
GO
