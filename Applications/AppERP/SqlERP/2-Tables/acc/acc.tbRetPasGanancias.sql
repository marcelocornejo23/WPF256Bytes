IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accRetPasGanancias_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accRetPasGanancias]'))
	DROP INDEX [IX_accRetPasGanancias_ID_PERIOD_COLUMNS] ON [his].[accRetPasGanancias]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'RetPasGanancias' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[RetPasGanancias] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[RetPasGanancias]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accRetPasGanancias' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accRetPasGanancias]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'RetPasGanancias' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[RetPasGanancias]
GO

CREATE TABLE [acc].[RetPasGanancias](
	[DocTyp] [gen].[Doc] NOT NULL default('RG'),
	[DocLet] [gen].[DocLet] NOT NULL default('X'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[GciaTypeID] [acc].[GciaTypeID] NOT NULL,
	[GciaInscID] [acc].[GciaInscID] NOT NULL,
	[GciaComm] [acc].[GciaComm] NOT NULL,
	[MinimoNoImponible] [money] NOT NULL,
	[EscalaMinimo] [money] NOT NULL,
	[EscalaMaximo] [money] NOT NULL,
	[EscalaMontoFijo] [money] NOT NULL,
	[Tasa] [smallmoney] NOT NULL,
	[AmountPayM] [money] NOT NULL,
	[AmountPay] [money] NOT NULL,
	[AmountRetM] [money] NOT NULL,
	[AmountRet] [money] NOT NULL,
	[AutoRetencion] [bit] NOT NULL Default(0),
	[StdID] [gen].[StdID],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.RetPasGanancias] PRIMARY KEY CLUSTERED 
	([DocPto] ASC, [DocNum] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.RetPasGanancias] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[RetPasGanancias] ADD CONSTRAINT [DF_RetPasGanancias_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[RetPasGanancias]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[RetPasGanancias]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accRetPasGanancias))   
GO

CREATE NONCLUSTERED INDEX IX_accRetPasGanancias_ID_PERIOD_COLUMNS   
   ON his.accRetPasGanancias (ValidFrom, ValidTo, DocPto, DocNum);   
GO
