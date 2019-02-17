IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purAdjustmentsAcc_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purAdjustmentsAcc]'))
	DROP INDEX [IX_purAdjustmentsAcc_ID_PERIOD_COLUMNS] ON [his].[purAdjustmentsAcc]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsAcc' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[AdjustmentsAcc] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[AdjustmentsAcc]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purAdjustmentsAcc' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purAdjustmentsAcc]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsAcc' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[AdjustmentsAcc]
GO

CREATE TABLE [pur].[AdjustmentsAcc](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('AC'),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[DocLet] [gen].[DocLet] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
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
 CONSTRAINT [PK_pur.AdjustmentsAcc] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.AdjustmentsAccDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.AdjustmentsAcc] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[AdjustmentsAcc] ADD CONSTRAINT [DF_AdjustmentsAcc_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[AdjustmentsAcc]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[AdjustmentsAcc]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAdjustmentsAcc))   
GO

CREATE NONCLUSTERED INDEX IX_purAdjustmentsAcc_ID_PERIOD_COLUMNS   
   ON his.purAdjustmentsAcc (ValidFrom, ValidTo, DocID);   
GO
