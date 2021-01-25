IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDispatchNotes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDispatchNotes]'))
	DROP INDEX [IX_purDispatchNotes_ID_PERIOD_COLUMNS] ON [his].[purDispatchNotes]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDispatchNotesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDispatchNotesDetail]'))
	DROP INDEX [IX_purDispatchNotesDetail_ID_PERIOD_COLUMNS] ON [his].[purDispatchNotesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DispatchNotesDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DispatchNotesDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DispatchNotes' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DispatchNotes] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDispatchNotesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDispatchNotesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDispatchNotes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDispatchNotes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DispatchNotesDetail' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[DispatchNotesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DispatchNotes' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[DispatchNotes]
GO

CREATE TABLE [pur].[DispatchNotes](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('RC'),
	[DocLet] [gen].[DocLet] NOT NULL default('R'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[InvLet] [gen].[DocLet] NOT NULL,
	[InvPto] [gen].[DocPto] NOT NULL,
	[InvNum] [gen].[DocNum] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[AgentID] [snt].[AgentID] NOT NULL,
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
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
 CONSTRAINT [PK_pur.DispatchNotes] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.DispatchNotes] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[DispatchNotes] ADD CONSTRAINT [DF_DispatchNotes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [pur].[DispatchNotesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[IngID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[DesTyp] [gen].[DocTyp] NOT NULL default(''),
	[DesID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[OrdID] [gen].[DocID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[Note] [gen].[Note],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.DispatchNotesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [IngID] ASC,[ProductID] ASC, [BatchID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.DispatchNotesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[DispatchNotesDetail] ADD CONSTRAINT [DF_DispatchNotesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


--HISTORY
ALTER TABLE [pur].[DispatchNotes]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[DispatchNotes]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDispatchNotes))   
GO

CREATE NONCLUSTERED INDEX IX_purDispatchNotes_ID_PERIOD_COLUMNS   
   ON his.purDispatchNotes (ValidFrom, ValidTo, DocID);   
GO

ALTER TABLE [pur].[DispatchNotesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[DispatchNotesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDispatchNotesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purDispatchNotesDetail_ID_PERIOD_COLUMNS   
   ON his.purDispatchNotesDetail (ValidFrom, ValidTo, DocID, ProductID, BatchID);   
GO
