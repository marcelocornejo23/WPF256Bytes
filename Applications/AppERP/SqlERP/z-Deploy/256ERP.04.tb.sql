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



IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accParIngBrutos_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accParIngBrutos]'))
	DROP INDEX [IX_accParIngBrutos_ID_PERIOD_COLUMNS] ON [his].[accParIngBrutos]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ParIngBrutos' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[ParIngBrutos] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[ParIngBrutos]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accParIngBrutos' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accParIngBrutos]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ParIngBrutos' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[ParIngBrutos]
GO

CREATE TABLE [acc].[ParIngBrutos](
	[ProvinceID] [gen].[ProvinceID] NOT NULL,
	[AccVtaID] [acc].[AccountID] NOT NULL,
	[TaxPerID] [acc].[TaxID] NOT NULL,
	[TaxRetID] [acc].[TaxID] NOT NULL,
	[AgentPer] [bit] NOT NULL DEFAULT(0),
	[AgentRet] [bit] NOT NULL DEFAULT(0),
	[ExentPer] [bit] NOT NULL DEFAULT(0),
	[ExentRet] [bit] NOT NULL DEFAULT(0),
	[Tasa1Per] [money] NOT NULL DEFAULT(0),
	[IMin1Per] [money] NOT NULL DEFAULT(0),
	[Tasa2Per] [money] NOT NULL DEFAULT(0),
	[IMin2Per] [money] NOT NULL DEFAULT(0),
	[Tasa1Ret] [money] NOT NULL DEFAULT(0),
	[IMin1Ret] [money] NOT NULL DEFAULT(0),
	[Tasa2Ret] [money] NOT NULL DEFAULT(0),
	[IMin2Ret] [money] NOT NULL DEFAULT(0),
	[Adelanto] [bit] NOT NULL DEFAULT(0),
	[TasaAdel] [money] NOT NULL DEFAULT(0),
	[CoefAdel] [money] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.ParIngBrutos] PRIMARY KEY CLUSTERED 
([ProvinceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.ParIngBrutos] UNIQUE NONCLUSTERED 
([rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [acc].[ParIngBrutos] ADD  CONSTRAINT [DF_ParIngBrutos_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[ParIngBrutos]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[ParIngBrutos]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accParIngBrutos))   
GO

CREATE NONCLUSTERED INDEX IX_accParIngBrutos_ID_PERIOD_COLUMNS   
   ON his.accParIngBrutos (ValidFrom, ValidTo, ProvinceID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accPercepcionesIBCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accPercepcionesIBCust]'))
	DROP INDEX [IX_accPercepcionesIBCust_ID_PERIOD_COLUMNS] ON [his].[accPercepcionesIBCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PercepcionesIBCust' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[PercepcionesIBCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[PercepcionesIBCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accPercepcionesIBCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accPercepcionesIBCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PercepcionesIBCust' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[PercepcionesIBCust]
GO

CREATE TABLE [acc].[PercepcionesIBCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Tasa] [smallmoney] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.PercepcionesIBCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [TaxID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.PercepcionesIBCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[PercepcionesIBCust] ADD CONSTRAINT [DF_PercepcionesIBCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[PercepcionesIBCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[PercepcionesIBCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accPercepcionesIBCust))   
GO

CREATE NONCLUSTERED INDEX IX_accPercepcionesIBCust_ID_PERIOD_COLUMNS   
   ON his.accPercepcionesIBCust (ValidFrom, ValidTo, CustomerID, TaxID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accRetencionesIBSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accRetencionesIBSupp]'))
	DROP INDEX [IX_accRetencionesIBSupp_ID_PERIOD_COLUMNS] ON [his].[accRetencionesIBSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'RetencionesIBSupp' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[RetencionesIBSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[RetencionesIBSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accRetencionesIBSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accRetencionesIBSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'RetencionesIBSupp' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[RetencionesIBSupp]
GO

CREATE TABLE [acc].[RetencionesIBSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Tasa] [smallmoney] NOT NULL DEFAULT(0),
	[Coeficiente] [smallmoney] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.RetencionesIBSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [TaxID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.RetencionesIBSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[RetencionesIBSupp] ADD CONSTRAINT [DF_RetencionesIBSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[RetencionesIBSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[RetencionesIBSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accRetencionesIBSupp))   
GO

CREATE NONCLUSTERED INDEX IX_accRetencionesIBSupp_ID_PERIOD_COLUMNS   
   ON his.accRetencionesIBSupp (ValidFrom, ValidTo, SupplierID, TaxID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accTaxesBank_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accTaxesBank]'))
	DROP INDEX [IX_accTaxesBank_ID_PERIOD_COLUMNS] ON [his].[accTaxesBank]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesBank' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[TaxesBank] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[TaxesBank]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accTaxesBank' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accTaxesBank]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesBank' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[TaxesBank]
GO

CREATE TABLE [acc].[TaxesBank](
	[BankID] [fin].[BankID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.TaxesBank] PRIMARY KEY CLUSTERED 
	([BankID] ASC, [TaxID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.TaxesBank] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[TaxesBank] ADD CONSTRAINT [DF_TaxesBank_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[TaxesBank]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[TaxesBank]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxesBank))   
GO

CREATE NONCLUSTERED INDEX IX_accTaxesBank_ID_PERIOD_COLUMNS   
   ON his.accTaxesBank (ValidFrom, ValidTo, BankID, TaxID);   
GO


IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accTaxesCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accTaxesCust]'))
	DROP INDEX [IX_accTaxesCust_ID_PERIOD_COLUMNS] ON [his].[accTaxesCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesCust' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[TaxesCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[TaxesCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accTaxesCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accTaxesCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesCust' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[TaxesCust]
GO

CREATE TABLE [acc].[TaxesCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.TaxesCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [TaxID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.TaxesCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[TaxesCust] ADD CONSTRAINT [DF_TaxesCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[TaxesCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[TaxesCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxesCust))   
GO

CREATE NONCLUSTERED INDEX IX_accTaxesCust_ID_PERIOD_COLUMNS   
   ON his.accTaxesCust (ValidFrom, ValidTo, CustomerID, TaxID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accTaxesSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accTaxesSupp]'))
	DROP INDEX [IX_accTaxesSupp_ID_PERIOD_COLUMNS] ON [his].[accTaxesSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesSupp' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[TaxesSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[TaxesSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accTaxesSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accTaxesSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxesSupp' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[TaxesSupp]
GO

CREATE TABLE [acc].[TaxesSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Active] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.TaxesSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [TaxID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.TaxesSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[TaxesSupp] ADD CONSTRAINT [DF_TaxesSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[TaxesSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[TaxesSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxesSupp))   
GO

CREATE NONCLUSTERED INDEX IX_accTaxesSupp_ID_PERIOD_COLUMNS   
   ON his.accTaxesSupp (ValidFrom, ValidTo, SupplierID, TaxID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accTaxBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accTaxBook]'))
	DROP INDEX [IX_accTaxBook_ID_PERIOD_COLUMNS] ON [his].[accTaxBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxBook' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[TaxBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[TaxBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accTaxBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accTaxBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TaxBook' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[TaxBook]
GO

CREATE TABLE [acc].[TaxBook](
	[DocID] [gen].[DocID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Tasa] [smallmoney] NOT NULL,
	[AmountGrav] [gen].[Amount] NOT NULL,
	[AmountTax] [gen].[Amount] NOT NULL,
	[Coeficiente] [smallmoney] NOT NULL DEFAULT (0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.TaxBook] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [TaxID] ASC, [Tasa] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.TaxBook] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[TaxBook] ADD CONSTRAINT [DF_TaxBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[TaxBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[TaxBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accTaxBook))   
GO

CREATE NONCLUSTERED INDEX IX_accTaxBook_ID_PERIOD_COLUMNS   
   ON his.accTaxBook (ValidFrom, ValidTo, DocID, TaxID, Tasa);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finBankBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finBankBook]'))
	DROP INDEX [IX_finBankBook_ID_PERIOD_COLUMNS] ON [his].[finBankBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[BankBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[BankBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finBankBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finBankBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankBook' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [fin].[BankBook]
GO

CREATE TABLE [fin].[BankBook](
	[DocID] [gen].[DocID] NOT NULL,
	[TypeID] [tinyint] NOT NULL,
	[TBankID] [fin].[TBankID] NOT NULL,
	[IsDebit] [bit] NOT NULL,
	[BankDate] [date] NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.BankBook] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [TypeID] ASC, [TBankID] ASC, [IsDebit] ASC, [BankDate] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.BankBook] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankBook] ADD CONSTRAINT [DF_BankBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[BankBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[BankBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finBankBook))   
GO

CREATE NONCLUSTERED INDEX IX_finBankBook_ID_PERIOD_COLUMNS   
   ON his.finBankBook (ValidFrom, ValidTo, DocID, TypeID, TBankID, IsDebit, BankDate);   
GO



IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finCheckPBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finCheckPBook]'))
	DROP INDEX [IX_finCheckPBook_ID_PERIOD_COLUMNS] ON [his].[finCheckPBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CheckPBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[CheckPBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[CheckPBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finCheckPBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finCheckPBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CheckPBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[CheckPBook]
GO

CREATE TABLE [fin].[CheckPBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[CheckNum] [fin].[CheckNum] NOT NULL,
	[CheckDate] [date] NOT NULL,
	[DepoDate] [date] NOT NULL,
	[BankDate] [date] NULL,
	[Hsa] [tinyint] NOT NULL default(0),
	[Amount] [money] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[StdID] [gen].[StdID],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.CheckPBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CheckPBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UX_Finances.CheckPBook] UNIQUE NONCLUSTERED 
(	[BankID] ASC,[CheckNum] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[CheckPBook] ADD CONSTRAINT [DF_CheckPBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[CheckPBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[CheckPBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCheckPBook))   
GO

CREATE NONCLUSTERED INDEX IX_finCheckPBook_ID_PERIOD_COLUMNS   
   ON his.finCheckPBook (ValidFrom, ValidTo, TBankID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finCheckTBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finCheckTBook]'))
	DROP INDEX [IX_finCheckTBook_ID_PERIOD_COLUMNS] ON [his].[finCheckTBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CheckTBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[CheckTBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[CheckTBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finCheckTBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finCheckTBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CheckTBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[CheckTBook]
GO

CREATE TABLE [fin].[CheckTBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[CurrencyID] [fin].[CurrencyID] NOT NULL,
	[CheckNum] [fin].[CheckNum] NOT NULL,
	[CheckDate] [date] NOT NULL,
	[DepoDate] [date] NOT NULL,
	[BankDate] [date] NULL,
	[Hsa] [tinyint] NOT NULL default(0),
	[Amount] [money] NOT NULL,
	[DocI] [gen].[DocAccount] NOT NULL,
	[DocIDI] [gen].[DocID] NOT NULL,
	[DocO] [gen].[DocAccount] NOT NULL,
	[DocIDO] [gen].[DocID] NOT NULL,
	[StdID] [gen].[StdID],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.CheckTBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CheckTBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UX_Finances.CheckTBook] UNIQUE NONCLUSTERED 
(	[BankID] ASC,[CityID] ASC,[CheckNum] ASC,[CurrencyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[CheckTBook] ADD CONSTRAINT [DF_CheckTBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[CheckTBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[CheckTBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCheckTBook))   
GO

CREATE NONCLUSTERED INDEX IX_finCheckTBook_ID_PERIOD_COLUMNS   
   ON his.finCheckTBook (ValidFrom, ValidTo, TBankID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finChecksBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finChecksBook]'))
	DROP INDEX [IX_finChecksBook_ID_PERIOD_COLUMNS] ON [his].[finChecksBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ChecksBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[ChecksBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[ChecksBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finChecksBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finChecksBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ChecksBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[ChecksBook]
GO

CREATE TABLE [fin].[ChecksBook](
	[CheckID] [fin].[CheckID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[CheckNumI] [fin].[CheckNum] NOT NULL,
	[CheckNumE] [fin].[CheckNum] NOT NULL,
	[CheckNumC] [fin].[CheckNum] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.ChecksBook] PRIMARY KEY CLUSTERED 
([CheckID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.ChecksBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[ChecksBook] ADD CONSTRAINT [DF_ChecksBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[ChecksBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[ChecksBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finChecksBook))   
GO

CREATE NONCLUSTERED INDEX IX_finChecksBook_ID_PERIOD_COLUMNS   
   ON his.finChecksBook (ValidFrom, ValidTo, CheckID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finDeposits_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finDeposits]'))
	DROP INDEX [IX_finDeposits_ID_PERIOD_COLUMNS] ON [his].[finDeposits]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Deposits' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[Deposits] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[Deposits]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finDeposits' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finDeposits]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Deposits' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[Deposits]
GO

CREATE TABLE [fin].[Deposits](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('DP'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.Deposits] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.DepositsDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.Deposits] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[Deposits] ADD CONSTRAINT [DF_Deposits_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[Deposits]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[Deposits]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finDeposits))   
GO

CREATE NONCLUSTERED INDEX IX_finDeposits_ID_PERIOD_COLUMNS   
   ON his.finDeposits (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finPaymentsVarEDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finPaymentsVarEDetail]'))
	DROP INDEX [IX_finPaymentsVarEDetail_ID_PERIOD_COLUMNS] ON [his].[finPaymentsVarEDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarEDetail' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[PaymentsVarEDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[PaymentsVarEDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finPaymentsVarEDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finPaymentsVarEDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarEDetail' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[PaymentsVarEDetail]
GO
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finPaymentsVarE_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finPaymentsVarE]'))
	DROP INDEX [IX_finPaymentsVarE_ID_PERIOD_COLUMNS] ON [his].[finPaymentsVarE]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarE' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[PaymentsVarE] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[PaymentsVarE]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finPaymentsVarE' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finPaymentsVarE]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarE' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[PaymentsVarE]
GO

CREATE TABLE [fin].[PaymentsVarE](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('PV'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[AmountVar] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.PaymentsVarE] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarEDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarE] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[PaymentsVarE] ADD CONSTRAINT [DF_PaymentsVarE_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[PaymentsVarE]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[PaymentsVarE]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarE))   
GO

CREATE NONCLUSTERED INDEX IX_finPaymentsVarE_ID_PERIOD_COLUMNS   
   ON his.finPaymentsVarE (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [fin].[PaymentsVarEDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.PaymentsVarEDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [AccountID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarEDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[PaymentsVarEDetail] ADD CONSTRAINT [DF_PaymentsVarEDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[PaymentsVarEDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[PaymentsVarEDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarEDetail))   
GO

CREATE NONCLUSTERED INDEX IX_finPaymentsVarEDetail_ID_PERIOD_COLUMNS   
   ON his.finPaymentsVarEDetail (ValidFrom, ValidTo, DocID, AccountID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finPaymentsVarIDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finPaymentsVarIDetail]'))
	DROP INDEX [IX_finPaymentsVarIDetail_ID_PERIOD_COLUMNS] ON [his].[finPaymentsVarIDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarIDetail' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[PaymentsVarIDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[PaymentsVarIDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finPaymentsVarIDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finPaymentsVarIDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarIDetail' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[PaymentsVarIDetail]
GO
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finPaymentsVarI_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finPaymentsVarI]'))
	DROP INDEX [IX_finPaymentsVarI_ID_PERIOD_COLUMNS] ON [his].[finPaymentsVarI]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarI' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[PaymentsVarI] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[PaymentsVarI]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finPaymentsVarI' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finPaymentsVarI]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PaymentsVarI' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[PaymentsVarI]
GO

CREATE TABLE [fin].[PaymentsVarI](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('IV'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[AmountVar] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.PaymentsVarI] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarIDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarI] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[PaymentsVarI] ADD CONSTRAINT [DF_PaymentsVarI_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[PaymentsVarI]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[PaymentsVarI]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarI))   
GO

CREATE NONCLUSTERED INDEX IX_finPaymentsVarI_ID_PERIOD_COLUMNS   
   ON his.finPaymentsVarI (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [fin].[PaymentsVarIDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.PaymentsVarIDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [AccountID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.PaymentsVarIDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[PaymentsVarIDetail] ADD CONSTRAINT [DF_PaymentsVarIDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[PaymentsVarIDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[PaymentsVarIDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finPaymentsVarIDetail))   
GO

CREATE NONCLUSTERED INDEX IX_finPaymentsVarIDetail_ID_PERIOD_COLUMNS   
   ON his.finPaymentsVarIDetail (ValidFrom, ValidTo, DocID, AccountID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finBankTransfers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finBankTransfers]'))
	DROP INDEX [IX_finBankTransfers_ID_PERIOD_COLUMNS] ON [his].[finBankTransfers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankTransfers' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[BankTransfers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[BankTransfers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finBankTransfers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finBankTransfers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankTransfers' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[BankTransfers]
GO

CREATE TABLE [fin].[BankTransfers](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('TB'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.BankTransfers] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankTransfersDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankTransfers] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankTransfers] ADD CONSTRAINT [DF_BankTransfers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[BankTransfers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[BankTransfers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finBankTransfers))   
GO

CREATE NONCLUSTERED INDEX IX_finBankTransfers_ID_PERIOD_COLUMNS   
   ON his.finBankTransfers (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finCashTransfers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finCashTransfers]'))
	DROP INDEX [IX_finCashTransfers_ID_PERIOD_COLUMNS] ON [his].[finCashTransfers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CashTransfers' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[CashTransfers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[CashTransfers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finCashTransfers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finCashTransfers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CashTransfers' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[CashTransfers]
GO

CREATE TABLE [fin].[CashTransfers](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('TC'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[CashID] [fin].[CashID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.CashTransfers] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CashTransfersDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CashTransfers] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[CashTransfers] ADD CONSTRAINT [DF_CashTransfers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[CashTransfers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[CashTransfers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCashTransfers))   
GO

CREATE NONCLUSTERED INDEX IX_finCashTransfers_ID_PERIOD_COLUMNS   
   ON his.finCashTransfers (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finCashBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finCashBook]'))
	DROP INDEX [IX_finCashBook_ID_PERIOD_COLUMNS] ON [his].[finCashBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CashBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[CashBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[CashBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finCashBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finCashBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CashBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[CashBook]
GO

CREATE TABLE [fin].[CashBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[CashID] [fin].[CashID] NOT NULL,
	[BankDate] [date] NULL,
	[Amount] [money] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[DocDate] [date] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.CashBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CashBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[CashBook] ADD CONSTRAINT [DF_CashBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[CashBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[CashBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCashBook))   
GO

CREATE NONCLUSTERED INDEX IX_finCashBook_ID_PERIOD_COLUMNS   
   ON his.finCashBook (ValidFrom, ValidTo, TBankID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finTransPBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finTransPBook]'))
	DROP INDEX [IX_finTransPBook_ID_PERIOD_COLUMNS] ON [his].[finTransPBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransPBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[TransPBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[TransPBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finTransPBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finTransPBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransPBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[TransPBook]
GO

CREATE TABLE [fin].[TransPBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[TTypeID] [fin].[TTypeID] NOT NULL,
	[BankDate] [date] NULL,
	[Amount] [money] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[DocDate] [date] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.TransPBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.TransPBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[TransPBook] ADD CONSTRAINT [DF_TransPBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[TransPBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[TransPBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finTransPBook))   
GO

CREATE NONCLUSTERED INDEX IX_finTransPBook_ID_PERIOD_COLUMNS   
   ON his.finTransPBook (ValidFrom, ValidTo, TBankID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finTransTBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finTransTBook]'))
	DROP INDEX [IX_finTransTBook_ID_PERIOD_COLUMNS] ON [his].[finTransTBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransTBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[TransTBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[TransTBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finTransTBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finTransTBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransTBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[TransTBook]
GO

CREATE TABLE [fin].[TransTBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[TTypeID] [fin].[TTypeID] NOT NULL,
	[BankDate] [date] NULL,
	[Amount] [money] NOT NULL,
	[DocDate] [date] NOT NULL,
	[DocI] [gen].[DocAccount] NOT NULL,
	[DocIDI] [gen].[DocID] NOT NULL,
	[DocO] [gen].[DocAccount] NOT NULL,
	[DocIDO] [gen].[DocID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.TransTBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.TransTBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[TransTBook] ADD CONSTRAINT [DF_TransTBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[TransTBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[TransTBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finTransTBook))   
GO

CREATE NONCLUSTERED INDEX IX_finTransTBook_ID_PERIOD_COLUMNS   
   ON his.finTransTBook (ValidFrom, ValidTo, TBankID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finTransFBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finTransFBook]'))
	DROP INDEX [IX_finTransFBook_ID_PERIOD_COLUMNS] ON [his].[finTransFBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransFBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[TransFBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[TransFBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finTransFBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finTransFBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransFBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[TransFBook]
GO

CREATE TABLE [fin].[TransFBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[TTypeID] [fin].[TTypeID] NOT NULL,
	[BankDate] [date] NULL,
	[Amount] [money] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[DocDate] [date] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.TransFBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.TransFBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[TransFBook] ADD CONSTRAINT [DF_TransFBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[TransFBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[TransFBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finTransFBook))   
GO

CREATE NONCLUSTERED INDEX IX_finTransFBook_ID_PERIOD_COLUMNS   
   ON his.finTransFBook (ValidFrom, ValidTo, TBankID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finBankStatements_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finBankStatements]'))
	DROP INDEX [IX_finBankStatements_ID_PERIOD_COLUMNS] ON [his].[finBankStatements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankStatements' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[BankStatements] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[BankStatements]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finBankStatements' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finBankStatements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankStatements' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[BankStatements]
GO

CREATE TABLE [fin].[BankStatements](
	[DocID] [gen].[DocID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[AmountSRB] [gen].[Amount] NOT NULL,
	[AmountSIB] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.BankStatements] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankStatements] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankStatements] ADD CONSTRAINT [DF_BankStatements_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[BankStatements]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[BankStatements]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finBankStatements))   
GO

CREATE NONCLUSTERED INDEX IX_finBankStatements_ID_PERIOD_COLUMNS   
   ON his.finBankStatements (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purAccounts_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purAccounts]'))
	DROP INDEX [IX_purAccounts_ID_PERIOD_COLUMNS] ON [his].[purAccounts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Accounts' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Accounts] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Accounts]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purAccounts' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purAccounts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Accounts' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Accounts]
GO

CREATE TABLE [pur].[Accounts](
	[DocID] [gen].[DocID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[ExpDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[AmountDoc] [gen].[Amount] NOT NULL,
	[AmountPay] [gen].[Amount] NOT NULL,
	[AmountPan] [gen].[Amount] NOT NULL,
	[State] [gen].[State],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.Accounts] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Accounts] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Accounts] ADD CONSTRAINT [DF_Accountsj_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[Accounts]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Accounts]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAccounts))   
GO

CREATE NONCLUSTERED INDEX IX_purAccounts_ID_PERIOD_COLUMNS   
   ON his.purAccounts (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purAccRel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purAccRel]'))
	DROP INDEX [IX_purAccRel_ID_PERIOD_COLUMNS] ON [his].[purAccRel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccRel' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[AccRel] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[AccRel]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purAccRel' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purAccRel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccRel' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[AccRel]
GO

CREATE TABLE [pur].[AccRel](
	[DocID] [gen].[DocID] NOT NULL,
	[DocIDD] [gen].[DocID] NOT NULL,
	[DocD] [gen].[DocAccount] NOT NULL,
	[DocIDC] [gen].[DocID] NOT NULL,
	[DocC] [gen].[DocAccount] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.AccRel] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [DocIDD] ASC, [DocIDC] Asc)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.AccRel] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[AccRel] ADD CONSTRAINT [DF_AccRel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[AccRel]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[AccRel]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAccRel))   
GO

CREATE NONCLUSTERED INDEX IX_purAccRel_ID_PERIOD_COLUMNS   
   ON his.purAccRel (ValidFrom, ValidTo, DocID, DocIDD, DocIDC);   
GO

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

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purAdmDocSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purAdmDocSupp]'))
	DROP INDEX [IX_purAdmDocSupp_ID_PERIOD_COLUMNS] ON [his].[purAdmDocSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocSupp' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[AdmDocSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[AdmDocSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purAdmDocSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purAdmDocSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocSupp' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[AdmDocSupp]
GO

CREATE TABLE [pur].[AdmDocSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[AdmDocID] [gen].[AdmDocID] NOT NULL,
	[Active] [dbo].[Active],
	[ExpDate] [smalldatetime] NULL,
	[FileID] [int] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.AdmDocSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [AdmDocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.AdmDocSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[AdmDocSupp] ADD CONSTRAINT [DF_AdmDocSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[AdmDocSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[AdmDocSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purAdmDocSupp))   
GO

CREATE NONCLUSTERED INDEX IX_purAdmDocSupp_ID_PERIOD_COLUMNS   
   ON his.purAdmDocSupp (ValidFrom, ValidTo, SupplierID, AdmDocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purFacTypes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purFacTypes]'))
	DROP INDEX [IX_purFacTypes_ID_PERIOD_COLUMNS] ON [his].[purFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[FacTypes] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[FacTypes]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purFacTypes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[FacTypes]
GO

CREATE TABLE [pur].[FacTypes](
	[FacTypeID] [gen].[FacTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.FacTypes] PRIMARY KEY CLUSTERED 
([FacTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_pur.FacTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.FacTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[FacTypes] ADD CONSTRAINT [DF_FacTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[FacTypes]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[FacTypes]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purFacTypes))   
GO

CREATE NONCLUSTERED INDEX IX_purFacTypes_ID_PERIOD_COLUMNS   
   ON his.purFacTypes (ValidFrom, ValidTo, FacTypeID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purFacTypeSupp_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purFacTypeSupp]'))
	DROP INDEX [IX_purFacTypeSupp_ID_PERIOD_COLUMNS] ON [his].[purFacTypeSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeSupp' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[FacTypeSupp] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[FacTypeSupp]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purFacTypeSupp' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purFacTypeSupp]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeSupp' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[FacTypeSupp]
GO

CREATE TABLE [pur].[FacTypeSupp](
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[Active] [dbo].[Active],
	IsDefault [bit] NOT NULL DEFAULT(0),
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.FacTypeSupp] PRIMARY KEY CLUSTERED 
	([SupplierID] ASC, [FacTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.FacTypeSupp] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[FacTypeSupp] ADD CONSTRAINT [DF_FacTypeSupp_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[FacTypeSupp]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[FacTypeSupp]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purFacTypeSupp))   
GO

CREATE NONCLUSTERED INDEX IX_purFacTypeSupp_ID_PERIOD_COLUMNS   
   ON his.purFacTypeSupp (ValidFrom, ValidTo, SupplierID, FacTypeID);   
GO



IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purInvDesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purInvDesDetail]'))
	DROP INDEX [IX_purInvDesDetail_ID_PERIOD_COLUMNS] ON [his].[purInvDesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[InvDesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[InvDesDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purInvDesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purInvDesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesDetail' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[InvDesDetail]
GO


CREATE TABLE [pur].[InvDesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Description] [varchar](200) NOT NULL,
	[IvaTasaID] [acc].[IvaTasaID] NOT NULL,
	[IvaTasa] [smallmoney] NOT NULL,
	[Price] [money] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.InvDesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [Item] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.InvDesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[InvDesDetail] ADD CONSTRAINT [DF_InvDesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[InvDesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[InvDesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purInvDesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purInvDesDetail_ID_PERIOD_COLUMNS   
   ON his.purInvDesDetail (ValidFrom, ValidTo, DocID, Item);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purInvoices_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purInvoices]'))
	DROP INDEX [IX_purInvoices_ID_PERIOD_COLUMNS] ON [his].[purInvoices]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Invoices' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Invoices] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Invoices]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purInvoices' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purInvoices]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Invoices' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Invoices]
GO

CREATE TABLE [pur].[Invoices](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('FC'),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[DocLet] [gen].[DocLet] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[Trans] [tinyint] NOT NULL,	
	[DocDate] [gen].[DocDate] NOT NULL,
	[ExpDate] [gen].[DocDate] NOT NULL,
	[RegDate] [gen].[DocDate] NOT NULL,
	[FinDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[SuppPayID] [pur].[SupplierID] NOT NULL,	
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[AmountGrav] [gen].[Amount] NOT NULL,	
	[AmountNGra] [gen].[Amount] NOT NULL,	
	[AmountIva] [gen].[Amount] NOT NULL,	
	[IvaTasas] [int] NOT NULL,
	[AmountPIva] [gen].[Amount] NOT NULL,	
	[AmountPIBr] [gen].[Amount] NOT NULL,	
	[AmountPMun] [gen].[Amount] NOT NULL,	
	[AmountIInt] [gen].[Amount] NOT NULL,
	[AmountOTri] [gen].[Amount] NOT NULL,	
	[AmountIFac] [gen].[Amount] NOT NULL,		
	[Discount1] [smallmoney] NOT NULL DEFAULT(0),
	[Discount2] [smallmoney] NOT NULL DEFAULT(0),
	[DiscFinc] [smallmoney] NOT NULL DEFAULT(0),
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.Invoices] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Invoices] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Invoices] ADD CONSTRAINT [DF_Invoices_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[Invoices]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Invoices]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purInvoices))   
GO

CREATE NONCLUSTERED INDEX IX_purInvoices_ID_PERIOD_COLUMNS   
   ON his.purInvoices (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purSuppliers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purSuppliers]'))
	DROP INDEX [IX_purSuppliers_ID_PERIOD_COLUMNS] ON [his].[purSuppliers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Suppliers' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[Suppliers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[Suppliers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purSuppliers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purSuppliers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Suppliers' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[Suppliers]
GO

CREATE TABLE [pur].[Suppliers](
	[SupplierID] [pur].[SupplierID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[AdmDoc] [dbo].[Active] NOT NULL,
	[SuppTypeID] [pur].[SuppTypeID] NOT NULL,
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[DaysExp] [int] NOT NULL Default(0),
	[DaysFin] [int] NOT NULL Default(0),
	[TaxName] [varchar](50) NOT NULL,
	[CUIT] [acc].[CUIT] NOT NULL,
	[IvaID] [acc].[IvaID] NOT NULL,
	[GciaTypeID] [acc].[GciaTypeID] NOT NULL,
	[GciaInsc] [acc].[GciaInsc] NOT NULL,
	[IngBTypeID] [acc].[IngBTypeID] NOT NULL,
	[IngBInsc] [acc].[IngBInsc] NOT NULL,
	[AccDeuID] [acc].[AccountID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[BankAccount] [fin].[BankAccount] NOT NULL,	
	[CBU] [fin].[CBU] NOT NULL,
	[AddressStreet] [gen].[AddressStreet] NOT NULL,
	[AddressNumber] [gen].[AddressNumber] NOT NULL,
	[AddressFloor] [gen].[AddressFloor] NOT NULL,
	[AddressNote] [gen].[AddressNote] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[Email] [gen].[Email] NOT NULL,
	[Phone] [gen].[Phone] NOT NULL,
	[Fax] [gen].[Fax] NOT NULL,
	[Contact] [gen].[Contact] NOT NULL,
	[Schedule] [gen].[Schedule] NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[Discount1] [smallmoney] NOT NULL Default(0),
	[Discount2] [smallmoney] NOT NULL Default(0),
	[DiscFinc] [smallmoney] NOT NULL Default(0),
	[VacationsDateIni] [date] NULL,
	[VacationsDateEnd] [date] NULL,
	[NoteInv] [gen].[Note] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.Suppliers] PRIMARY KEY CLUSTERED 
([SupplierID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.Suppliers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[Suppliers] ADD CONSTRAINT [DF_Suppliers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[Suppliers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[Suppliers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purSuppliers))   
GO

CREATE NONCLUSTERED INDEX IX_purSuppliers_ID_PERIOD_COLUMNS   
   ON his.purSuppliers (ValidFrom, ValidTo, SupplierID);   
GO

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
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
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

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salAccounts_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salAccounts]'))
	DROP INDEX [IX_salAccounts_ID_PERIOD_COLUMNS] ON [his].[salAccounts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Accounts' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Accounts] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Accounts]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salAccounts' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salAccounts]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Accounts' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Accounts]
GO

CREATE TABLE [sal].[Accounts](
	[DocID] [gen].[DocID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[ExpDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[AmountDoc] [gen].[Amount] NOT NULL,
	[AmountPay] [gen].[Amount] NOT NULL,
	[AmountPan] [gen].[Amount] NOT NULL,
	[State] [gen].[State],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Accounts] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Accounts] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Accounts] ADD CONSTRAINT [DF_Accountsj_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Accounts]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Accounts]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAccounts))   
GO

CREATE NONCLUSTERED INDEX IX_salAccounts_ID_PERIOD_COLUMNS   
   ON his.salAccounts (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salAccRel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salAccRel]'))
	DROP INDEX [IX_salAccRel_ID_PERIOD_COLUMNS] ON [his].[salAccRel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccRel' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[AccRel] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[AccRel]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salAccRel' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salAccRel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AccRel' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[AccRel]
GO

CREATE TABLE [sal].[AccRel](
	[DocID] [gen].[DocID] NOT NULL,
	[DocIDD] [gen].[DocID] NOT NULL,
	[DocD] [gen].[DocAccount] NOT NULL,
	[DocIDC] [gen].[DocID] NOT NULL,
	[DocC] [gen].[DocAccount] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.AccRel] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [DocIDD] ASC, [DocIDC] Asc)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AccRel] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[AccRel] ADD CONSTRAINT [DF_AccRel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[AccRel]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[AccRel]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAccRel))   
GO

CREATE NONCLUSTERED INDEX IX_salAccRel_ID_PERIOD_COLUMNS   
   ON his.salAccRel (ValidFrom, ValidTo, DocID, DocIDD, DocIDC);   
GO


IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salAdjustmentsAcc_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salAdjustmentsAcc]'))
	DROP INDEX [IX_salAdjustmentsAcc_ID_PERIOD_COLUMNS] ON [his].[salAdjustmentsAcc]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsAcc' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[AdjustmentsAcc] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[AdjustmentsAcc]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salAdjustmentsAcc' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salAdjustmentsAcc]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsAcc' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[AdjustmentsAcc]
GO

CREATE TABLE [sal].[AdjustmentsAcc](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('AV'),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[DocLet] [gen].[DocLet] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[customerid] [sal].[CustomerID] NOT NULL,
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
 CONSTRAINT [PK_sal.AdjustmentsAcc] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AdjustmentsAccDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AdjustmentsAcc] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[AdjustmentsAcc] ADD CONSTRAINT [DF_AdjustmentsAcc_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[AdjustmentsAcc]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[AdjustmentsAcc]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAdjustmentsAcc))   
GO

CREATE NONCLUSTERED INDEX IX_salAdjustmentsAcc_ID_PERIOD_COLUMNS   
   ON his.salAdjustmentsAcc (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salAdmDocCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salAdmDocCust]'))
	DROP INDEX [IX_salAdmDocCust_ID_PERIOD_COLUMNS] ON [his].[salAdmDocCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocCust' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[AdmDocCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[AdmDocCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salAdmDocCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salAdmDocCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdmDocCust' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[AdmDocCust]
GO

CREATE TABLE [sal].[AdmDocCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[AdmDocID] [gen].[AdmDocID] NOT NULL,
	[Active] [dbo].[Active],
	[ExpDate] [smalldatetime] NULL,
	[FileID] [int] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.AdmDocCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [AdmDocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.AdmDocCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[AdmDocCust] ADD CONSTRAINT [DF_AdmDocCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[AdmDocCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[AdmDocCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salAdmDocCust))   
GO

CREATE NONCLUSTERED INDEX IX_salAdmDocCust_ID_PERIOD_COLUMNS   
   ON his.salAdmDocCust (ValidFrom, ValidTo, CustomerID, AdmDocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salCustomers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salCustomers]'))
	DROP INDEX [IX_salCustomers_ID_PERIOD_COLUMNS] ON [his].[salCustomers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Customers' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Customers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Customers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salCustomers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salCustomers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Customers' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Customers]
GO

CREATE TABLE [sal].[Customers](
	[CustomerID] [sal].[CustomerID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[AdmDoc] [dbo].[Active],
	[CustTypeID] [sal].[CustTypeID] NOT NULL,
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[DaysExp] [int] NOT NULL Default(0),
	[DaysFin] [int] NOT NULL Default(0),
	[TaxName] [varchar](50) NOT NULL,
	[CUIT] [acc].[CUIT] NOT NULL,
	[IvaID] [acc].[IvaID] NOT NULL,
	[GciaTypeID] [acc].[GciaTypeID] NOT NULL,
	[GciaInsc] [acc].[GciaInsc] NOT NULL,
	[IngBTypeID] [acc].[IngBTypeID] NOT NULL,
	[IngBInsc] [acc].[IngBInsc] NOT NULL,
	[AccDeuID] [acc].[AccountID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[AddressStreet] [gen].[AddressStreet] NOT NULL,
	[AddressNumber] [gen].[AddressNumber] NOT NULL,
	[AddressFloor] [gen].[AddressFloor] NOT NULL,
	[AddressNote] [gen].[AddressNote] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[Email] [gen].[Email] NOT NULL,
	[Phone] [gen].[Phone] NOT NULL,
	[Fax] [gen].[Fax] NOT NULL,
	[Contact] [gen].[Contact] NOT NULL,
	[Schedule] [gen].[Schedule] NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[Discount1] [smallmoney] NOT NULL Default(0),
	[Discount2] [smallmoney] NOT NULL Default(0),
	[DiscFinc] [smallmoney] NOT NULL Default(0),
	[VacationsDateIni] [date] NULL,
	[VacationsDateEnd] [date] NULL,
	[LimCredCtr] [bit] NOT NULL Default(0),
	[LimCredInv] [money] NOT NULL Default(0),
	[LimCredVal] [money] NOT NULL Default(0),
	[LimCredDay] [int] NOT NULL Default(0),
	[NoteInv] [gen].[Note] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Customers] PRIMARY KEY CLUSTERED 
([CustomerID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Customers] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Customers] ADD CONSTRAINT [DF_Customers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Customers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Customers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salCustomers))   
GO

CREATE NONCLUSTERED INDEX IX_salCustomers_ID_PERIOD_COLUMNS   
   ON his.salCustomers (ValidFrom, ValidTo, CustomerID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salFacTypeCust_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salFacTypeCust]'))
	DROP INDEX [IX_salFacTypeCust_ID_PERIOD_COLUMNS] ON [his].[salFacTypeCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeCust' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[FacTypeCust] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[FacTypeCust]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salFacTypeCust' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salFacTypeCust]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypeCust' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[FacTypeCust]
GO

CREATE TABLE [sal].[FacTypeCust](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[Active] [dbo].[Active],
	IsDefault [bit] NOT NULL DEFAULT(0),
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.FacTypeCust] PRIMARY KEY CLUSTERED 
	([CustomerID] ASC, [FacTypeID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.FacTypeCust] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[FacTypeCust] ADD CONSTRAINT [DF_FacTypeCust_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[FacTypeCust]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[FacTypeCust]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacTypeCust))   
GO

CREATE NONCLUSTERED INDEX IX_salFacTypeCust_ID_PERIOD_COLUMNS   
   ON his.salFacTypeCust (ValidFrom, ValidTo, CustomerID, FacTypeID);   
GO



IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salFacTypes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salFacTypes]'))
	DROP INDEX [IX_salFacTypes_ID_PERIOD_COLUMNS] ON [his].[salFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[FacTypes] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[FacTypes]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salFacTypes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[FacTypes]
GO

CREATE TABLE [sal].[FacTypes](
	[FacTypeID] [gen].[FacTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.FacTypes] PRIMARY KEY CLUSTERED 
([FacTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_sal.FacTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.FacTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[FacTypes] ADD CONSTRAINT [DF_FacTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[FacTypes]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[FacTypes]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacTypes))   
GO

CREATE NONCLUSTERED INDEX IX_salFacTypes_ID_PERIOD_COLUMNS   
   ON his.salFacTypes (ValidFrom, ValidTo, FacTypeID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salInvDesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salInvDesDetail]'))
	DROP INDEX [IX_salInvDesDetail_ID_PERIOD_COLUMNS] ON [his].[salInvDesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[InvDesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[InvDesDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salInvDesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salInvDesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[InvDesDetail]
GO

CREATE TABLE [sal].[InvDesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Description] [varchar](200) NOT NULL,
	[IvaTasaID] [acc].[IvaTasaID] NOT NULL,
	[IvaTasa] [smallmoney] NOT NULL,
	[Price] [money] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.InvDesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [Item] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.InvDesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[InvDesDetail] ADD CONSTRAINT [DF_InvDesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[InvDesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[InvDesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salInvDesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salInvDesDetail_ID_PERIOD_COLUMNS   
   ON his.salInvDesDetail (ValidFrom, ValidTo, DocID, Item);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salInvoices_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salInvoices]'))
	DROP INDEX [IX_salInvoices_ID_PERIOD_COLUMNS] ON [his].[salInvoices]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Invoices' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Invoices] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Invoices]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salInvoices' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salInvoices]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Invoices' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Invoices]
GO

CREATE TABLE [sal].[Invoices](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('FV'),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[DocTypeID] [gen].[DocTypeID] NOT NULL,
	[DocLet] [gen].[DocLet] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[Trans] [tinyint] NOT NULL,	
	[DocDate] [gen].[DocDate] NOT NULL,
	[ExpDate] [gen].[DocDate] NOT NULL,
	[FinDate] [gen].[DocDate] NOT NULL,
	[Concepto] [tinyint] NULL,	
	[PerSerIni] [gen].[DocDate] NULL,
	[PerSerEnd] [gen].[DocDate] NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustPayID] [sal].[CustomerID] NOT NULL,	
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[AmountGrav] [gen].[Amount] NOT NULL,	
	[AmountNGra] [gen].[Amount] NOT NULL,	
	[AmountIva] [gen].[Amount] NOT NULL,	
	[IvaTasas] [int] NOT NULL,
	[AmountPIva] [gen].[Amount] NOT NULL,	
	[AmountPIBr] [gen].[Amount] NOT NULL,	
	[AmountPMun] [gen].[Amount] NOT NULL,	
	[AmountIInt] [gen].[Amount] NOT NULL,
	[AmountOTri] [gen].[Amount] NOT NULL,	
	[AmountIFac] [gen].[Amount] NOT NULL,		
	[Discount1] [smallmoney] NOT NULL DEFAULT(0),
	[Discount2] [smallmoney] NOT NULL DEFAULT(0),
	[DiscFinc] [smallmoney] NOT NULL DEFAULT(0),
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[NoteHeader] [varchar](250) NULL,
	[NoteFooter] [varchar](250) NULL,
	[Copies] [tinyint] NOT NULL DEFAULT(0),
	[Closed] [gen].[Closed] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Invoices] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.InvoicesDocLet] UNIQUE NONCLUSTERED 
	([DocLet] ASC, [Doc] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Invoices] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Invoices] ADD CONSTRAINT [DF_Invoices_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Invoices]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Invoices]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salInvoices))   
GO

CREATE NONCLUSTERED INDEX IX_salInvoices_ID_PERIOD_COLUMNS   
   ON his.salInvoices (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salPayments_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salPayments]'))
	DROP INDEX [IX_salPayments_ID_PERIOD_COLUMNS] ON [his].[salPayments]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Payments' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Payments] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[Payments]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salPayments' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salPayments]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Payments' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Payments]
GO

CREATE TABLE [sal].[Payments](
	[DocID] [gen].[DocID] NOT NULL,
	[DocTyp] [gen].[Doc] NOT NULL default('RE'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[Closed] [gen].[Closed],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.Payments] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Payments] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Payments] ADD CONSTRAINT [DF_Payments_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[Payments]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Payments]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salPayments))   
GO

CREATE NONCLUSTERED INDEX IX_salPayments_ID_PERIOD_COLUMNS   
   ON his.salPayments (ValidFrom, ValidTo, DocID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_genCities_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[genCities]'))
	DROP INDEX [IX_genCities_ID_PERIOD_COLUMNS] ON [his].[genCities]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Cities' AND TABLE_SCHEMA = 'gen')
	BEGIN
		ALTER TABLE [gen].[Cities] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [gen].[Cities]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'genCities' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[genCities]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Cities' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[Cities]
GO

CREATE TABLE [gen].[Cities](
	[CityID] [gen].[CityID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[ProvinceID] [gen].[ProvinceID] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.Cities] PRIMARY KEY CLUSTERED 
(	[CityID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.Cities] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [gen].[Cities] ADD  CONSTRAINT [DF_Cities_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [gen].[Cities]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [gen].[Cities]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.genCities))   
GO

CREATE NONCLUSTERED INDEX IX_genCities_ID_PERIOD_COLUMNS   
   ON his.genCities (ValidFrom, ValidTo, CityID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_qmsComplaints_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[qmsComplaints]'))
	DROP INDEX [IX_qmsComplaints_ID_PERIOD_COLUMNS] ON [his].[qmsComplaints]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Complaints' AND TABLE_SCHEMA = 'qms')
	BEGIN
		ALTER TABLE [qms].[Complaints] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [qms].[Complaints]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'qmsComplaints' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[qmsComplaints]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Complaints' AND TABLE_SCHEMA = 'qms')
    DROP TABLE  [qms].[Complaints]
GO

CREATE TABLE [qms].[Complaints](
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
 CONSTRAINT [PK_qms.Complaints] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_qms.Complaints] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [qms].[Complaints] ADD CONSTRAINT [DF_Complaints_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [qms].[Complaints]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [qms].[Complaints]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.qmsComplaints))   
GO

CREATE NONCLUSTERED INDEX IX_qmsComplaints_ID_PERIOD_COLUMNS   
   ON his.qmsComplaints (ValidFrom, ValidTo, DocID);   
GO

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

