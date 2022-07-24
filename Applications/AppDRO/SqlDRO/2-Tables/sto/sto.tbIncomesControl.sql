IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoIncomesControl_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoIncomesControl]'))
	DROP INDEX [IX_stoIncomesControl_ID_PERIOD_COLUMNS] ON [his].[stoIncomesControl]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IncomesControl' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[IncomesControl] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoIncomesControl' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoIncomesControl]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IncomesControl' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[IncomesControl]
GO

CREATE TABLE [sto].[IncomesControl](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('CI'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[Ing] [gen].[Doc] NOT NULL,
	[IngID] [gen].[DocID] NOT NULL,
	[Serialized] [bit] NOT NULL,
	[QtyIng] [int] NOT NULL,
	[QtyRet] [int] NOT NULL,
	[Incidence] [bit] NOT NULL default(0),
	[DocCauseID] [gen].[StdCauseID],
	[Note] [gen].[Note],
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_sto.IncomesControl] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[IncomesControl]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[IncomesControl]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoIncomesControl))   
GO

CREATE NONCLUSTERED INDEX IX_stoIncomesControl_ID_PERIOD_COLUMNS   
   ON his.stoIncomesControl (ValidFrom, ValidTo, DocID);   
GO
