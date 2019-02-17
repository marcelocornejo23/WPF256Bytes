IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_qmsTickets_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[qmsTickets]'))
	DROP INDEX [IX_qmsTickets_ID_PERIOD_COLUMNS] ON [his].[qmsTickets]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Tickets' AND TABLE_SCHEMA = 'qms')
	BEGIN
		ALTER TABLE [qms].[Tickets] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [qms].[Tickets]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'qmsTickets' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[qmsTickets]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Tickets' AND TABLE_SCHEMA = 'qms')
    DROP TABLE  [qms].[Tickets]
GO

CREATE TABLE [qms].[Tickets](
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
 CONSTRAINT [PK_qms.Tickets] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_qms.Tickets] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [qms].[Tickets] ADD CONSTRAINT [DF_Tickets_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [qms].[Tickets]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [qms].[Tickets]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.qmsTickets))   
GO

CREATE NONCLUSTERED INDEX IX_qmsTickets_ID_PERIOD_COLUMNS   
   ON his.qmsTickets (ValidFrom, ValidTo, DocID);   
GO

