IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purIncomes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purIncomes]'))
	DROP INDEX [IX_purIncomes_ID_PERIOD_COLUMNS] ON [his].[purIncomes]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purIncomesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purIncomesDetail]'))
	DROP INDEX [IX_purIncomesDetail_ID_PERIOD_COLUMNS] ON [his].[purIncomesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IncomesDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[IncomesDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Incomes' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Incomes] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purIncomesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purIncomesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purIncomes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purIncomes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IncomesDetail' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[IncomesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Incomes' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Incomes]
GO

CREATE TABLE [pur].[Incomes](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('IT'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[AgentID] [snt].[AgentID] NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[Boxes] [log].[Boxes] NOT NULL,
	[CondVehID] [tinyint] NOT NULL,
	[CondEmbID] [tinyint] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_pur.Incomes] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [pur].[IncomesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[IngID] [gen].[DocID] NOT NULL,
	[IngStd] [bit] NOT NULL,
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_pur.IncomesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [IngID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

--HISTORY
ALTER TABLE [pur].[Incomes]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Incomes]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purIncomes))   
GO

CREATE NONCLUSTERED INDEX IX_purIncomes_ID_PERIOD_COLUMNS   
   ON his.purIncomes (ValidFrom, ValidTo, DocID);   
GO

ALTER TABLE [pur].[IncomesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[IncomesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purIncomesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purIncomesDetail_ID_PERIOD_COLUMNS   
   ON his.purIncomesDetail (ValidFrom, ValidTo, DocID, IngID);   
GO
