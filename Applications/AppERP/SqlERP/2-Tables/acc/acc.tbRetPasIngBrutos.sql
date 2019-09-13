IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accRetPasIngBrutos_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accRetPasIngBrutos]'))
	DROP INDEX [IX_accRetPasIngBrutos_ID_PERIOD_COLUMNS] ON [his].[accRetPasIngBrutos]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'RetPasIngBrutos' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[RetPasIngBrutos] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[RetPasIngBrutos]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accRetPasIngBrutos' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accRetPasIngBrutos]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'RetPasIngBrutos' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[RetPasIngBrutos]
GO

CREATE TABLE [acc].[RetPasIngBrutos](
	[DocTyp] [gen].[Doc] NOT NULL default('RI'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[IngBTypeID] [acc].[IngBTypeID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[Minimo] [money] NOT NULL,
	[Tasa] [smallmoney] NOT NULL,
	[Coeficiente] [smallmoney] NOT NULL,
	[AmountPay] [money] NOT NULL,
	[AmountRet] [money] NOT NULL,
	[StdID] [gen].[StdID],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.RetPasIngBrutos] PRIMARY KEY CLUSTERED 
	([DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.RetPasIngBrutos] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[RetPasIngBrutos] ADD CONSTRAINT [DF_RetPasIngBrutos_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[RetPasIngBrutos]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[RetPasIngBrutos]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accRetPasIngBrutos))   
GO

CREATE NONCLUSTERED INDEX IX_accRetPasIngBrutos_ID_PERIOD_COLUMNS   
   ON his.accRetPasIngBrutos (ValidFrom, ValidTo, DocPto, DocNum);   
GO
