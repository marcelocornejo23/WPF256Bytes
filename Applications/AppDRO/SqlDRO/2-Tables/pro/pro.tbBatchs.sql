IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_proBatchs_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[proBatchs]'))
	DROP INDEX [IX_proBatchs_ID_PERIOD_COLUMNS] ON [his].[proBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Batchs' AND TABLE_SCHEMA = 'pro')
	BEGIN
		ALTER TABLE [pro].[Batchs] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pro].[Batchs]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'proBatchs' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[proBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Batchs' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[Batchs]
GO

CREATE TABLE [pro].[Batchs](
	[BatchID] [pro].[BatchID] IDENTITY(1,1) NOT NULL,
	[Batch] [pro].[Batch] NOT NULL,
	[VtoDate] [pro].[VtoDate] NOT NULL,
	[ExpDate] AS (substring(Right('00'+Convert(varchar(4),YEAR(VtoDate)),4),3,2)+
		Right('00'+Convert(varchar(2),month(VtoDate)),2)) PERSISTED, 
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[ProductID] [pro].[ProductID] NOT NULL,
	[Gtin] [pro].[Gtin] NOT NULL,
	[BarCode] [pro].[BarCode] NOT NULL,
	[Troquel] [pro].[Troquel] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.Batchs] PRIMARY KEY CLUSTERED 
([BatchID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.Batchs] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[Batchs] ADD CONSTRAINT [DF_Batchs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pro].[Batchs]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pro].[Batchs]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.proBatchs))   
GO

CREATE NONCLUSTERED INDEX IX_proBatchs_ID_PERIOD_COLUMNS   
   ON his.proBatchs (ValidFrom, ValidTo, BatchID);   
GO

