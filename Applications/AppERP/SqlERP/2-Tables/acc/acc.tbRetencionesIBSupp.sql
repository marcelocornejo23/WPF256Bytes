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
	[ExcIniDate] [date] NULL,
	[ExcEndDate] [date] NULL,
	[ExcPercent] [smallmoney] NOT NULL Default(0),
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

