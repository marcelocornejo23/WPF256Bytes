IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accRetencionesAct_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accRetencionesAct]'))
	DROP INDEX [IX_accRetencionesAct_ID_PERIOD_COLUMNS] ON [his].[accRetencionesAct]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'RetencionesAct' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[RetencionesAct] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[RetencionesAct]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accRetencionesAct' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accRetencionesAct]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'RetencionesAct' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[RetencionesAct]
GO

CREATE TABLE [acc].[RetencionesAct](
	[DocID] [gen].[DocID] NOT NULL,
	[TaxID] [acc].[TaxID] NOT NULL,
	[CUIT] [acc].[CUIT] NOT NULL,
	[DocPto] [gen].[DocPto] NOT NULL default(0),
	[DocNum] [varchar](20) NOT NULL default(''),
	[Amount] [money] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.RetencionesAct] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [TaxID] ASC, [DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.RetencionesAct] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[RetencionesAct] ADD CONSTRAINT [DF_RetencionesAct_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[RetencionesAct]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[RetencionesAct]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accRetencionesAct))   
GO

CREATE NONCLUSTERED INDEX IX_accRetencionesAct_ID_PERIOD_COLUMNS   
   ON his.accRetencionesAct (ValidFrom, ValidTo, DocPto, DocNum);   
GO
