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
	[ExcIniDate] [date] NULL,
	[ExcEndDate] [date] NULL,
	[ExcPercent] [smallmoney] NOT NULL Default(0),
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

