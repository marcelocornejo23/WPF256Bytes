IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_sntTransacInf_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[sntTransacInf]'))
	DROP INDEX [IX_sntTransacInf_ID_PERIOD_COLUMNS] ON [his].[sntTransacInf]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransacInf' AND TABLE_SCHEMA = 'snt')
	BEGIN
		ALTER TABLE [snt].[TransacInf] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [snt].[TransacInf]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'sntTransacInf' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[sntTransacInf]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransacInf' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[TransacInf]
GO

CREATE TABLE [snt].[TransacInf](
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[CreDate] [datetime] NOT NULL,
	[CreUser] [varchar](20) NOT NULL,
	[TransNum] [snt].[TransNum] NOT NULL,
	[gtin] [char](14) NOT NULL,
	[numero_serial] [char](20) NOT NULL,
	[f_evento] [char](10) NOT NULL,
	[h_evento] [char](5) NOT NULL,
	[gln_origen] [char](13) NOT NULL,
	[cuit_origen] [char](11) NOT NULL,
	[gln_destino] [char](13) NOT NULL,
	[cuit_destino] [char](11) NOT NULL,
	[n_remito] [char](20) NOT NULL,
	[n_factura] [char](20) NOT NULL,
	[vencimiento] [char](10) NOT NULL,
	[lote] [char](20) NOT NULL,
	[id_evento] [char](4) NOT NULL,
	[ErrMsg] [varchar](8000) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[State] [gen].[State] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_snt.TransacInf] PRIMARY KEY CLUSTERED 
	([Doc] ASC, [DocID] ASC, [SerialID] ASC, [CreDate] ASC)
		WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_snt.TransacInf] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
		WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [snt].[TransacInf] ADD CONSTRAINT [DF_TransacInf_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [snt].[TransacInf]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [snt].[TransacInf]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.sntTransacInf))   
GO

CREATE NONCLUSTERED INDEX IX_sntTransacInf_ID_PERIOD_COLUMNS   
   ON his.sntTransacInf (ValidFrom, ValidTo, Doc, DocID, SerialID, CreDate);   
GO
