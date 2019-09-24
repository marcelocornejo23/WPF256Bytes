IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purPayments_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purPayments]'))
	DROP INDEX [IX_purPayments_ID_PERIOD_COLUMNS] ON [his].[purPayments]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Payments' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Payments] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Payments]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purPayments' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purPayments]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Payments' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Payments]
GO

CREATE TABLE [pur].[Payments](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('OP'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[SuppPayID] [pur].[SupplierID] NOT NULL,	
	[Amount] [gen].[Amount] NOT NULL,
	[AmountVar] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[NoteHeader] [gen].[Note],
	[NoteFooter] [gen].[Note],
	[Closed] [gen].[Closed],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.Payments] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Payments] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Payments] ADD CONSTRAINT [DF_Payments_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[Payments]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Payments]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purPayments))   
GO

CREATE NONCLUSTERED INDEX IX_purPayments_ID_PERIOD_COLUMNS   
   ON his.purPayments (ValidFrom, ValidTo, DocID);   
GO

