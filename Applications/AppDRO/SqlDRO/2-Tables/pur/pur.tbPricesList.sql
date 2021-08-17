IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purPricesList_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purPricesList]'))
	DROP INDEX [IX_purPricesList_ID_PERIOD_COLUMNS] ON [his].[purPricesList]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PricesList' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[PricesList] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[PricesList]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purPricesList' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purPricesList]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PricesList' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[PricesList]
GO

CREATE TABLE [pur].[PricesList](
	[PListID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.PricesList] PRIMARY KEY CLUSTERED 
([PListID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.PricesList] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[PricesList] ADD CONSTRAINT [DF_PricesList_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[PricesList]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[PricesList]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purPricesList))   
GO

CREATE NONCLUSTERED INDEX IX_purPricesList_ID_PERIOD_COLUMNS   
   ON his.purPricesList (ValidFrom, ValidTo, PListID);   
GO

