IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accRetIngBrutos_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accRetIngBrutos]'))
	DROP INDEX [IX_accRetIngBrutos_ID_PERIOD_COLUMNS] ON [his].[accRetIngBrutos]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'RetIngBrutos' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[RetIngBrutos] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[RetIngBrutos]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accRetIngBrutos' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accRetIngBrutos]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'RetIngBrutos' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[RetIngBrutos]
GO

CREATE TABLE [acc].[RetIngBrutos](
	[DocTyp] [gen].[Doc] NOT NULL default('RI'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[IngBTypeID] [acc].[IngBTypeID] NOT NULL,
	[ProvinceID] [gen].[ProvinceID] NOT NULL,
	[Minimo] [money] NOT NULL,
	[Tasa] [smallmoney] NOT NULL,
	[Coeficiente] [smallmoney] NOT NULL,
	[AmountPay] [money] NOT NULL,
	[AmountRet] [money] NOT NULL,
	[StdID] [gen].[StdID],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.RetIngBrutos] PRIMARY KEY CLUSTERED 
	([DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.RetIngBrutos] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[RetIngBrutos] ADD CONSTRAINT [DF_RetIngBrutos_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[RetIngBrutos]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[RetIngBrutos]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accRetIngBrutos))   
GO

CREATE NONCLUSTERED INDEX IX_accRetIngBrutos_ID_PERIOD_COLUMNS   
   ON his.accRetIngBrutos (ValidFrom, ValidTo, DocPto, DocNum);   
GO
