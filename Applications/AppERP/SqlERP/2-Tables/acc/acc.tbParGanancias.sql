IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accParGanancias_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accParGanancias]'))
	DROP INDEX [IX_accParGanancias_ID_PERIOD_COLUMNS] ON [his].[accParGanancias]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ParGanancias' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[ParGanancias] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[ParGanancias]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accParGanancias' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accParGanancias]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ParGanancias' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[ParGanancias]
GO

CREATE TABLE [acc].[ParGanancias](
	[RetGciaID] [tinyint] Identity(1,1) NOT NULL,
	[GciaTypeID] [acc].[GciaTypeID] NOT NULL,
	[GciaInscID] [acc].[GciaInscID] NOT NULL,
	[MinimoNoImponible] [money] NOT NULL,
	[MinimoRetencion] [money] NOT NULL,
	[Tasa] [smallmoney] NOT NULL,
	[EscalaMinimo] [money] NOT NULL,
	[EscalaMaximo] [money] NOT NULL,
	[EscalaMontoFijo] [money] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.ParGanancias] PRIMARY KEY CLUSTERED 
	([RetGciaID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.ParGanancias] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [acc].[ParGanancias] ADD CONSTRAINT [DF_ParGanancias_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[ParGanancias]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[ParGanancias]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accParGanancias))   
GO

CREATE NONCLUSTERED INDEX IX_accParGanancias_ID_PERIOD_COLUMNS   
   ON his.accParGanancias (ValidFrom, ValidTo, RetGciaID);   
GO
