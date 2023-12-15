IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salPricesList_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salPricesList]'))
	DROP INDEX [IX_salPricesList_ID_PERIOD_COLUMNS] ON [his].[salPricesList]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PricesList' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[PricesList] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[PricesList]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salPricesList' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salPricesList]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PricesList' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[PricesList]
GO

CREATE TABLE [sal].[PricesList](
	[PListID] [sal].[PListID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[PListTypeID] [tinyint] NOT NULL,
	[BasListID] [bit] NOT NULL DEFAULT(0),
	[DaysDue] [int] NOT NULL,
	[LOferID] [sal].[PListID] NOT NULL DEFAULT(0),
	[PerUtiMis] [smallmoney] NOT NULL DEFAULT(0),
	[PerUtiMin] [smallmoney] NOT NULL DEFAULT(0),
	[PerUtiSug] [smallmoney] NOT NULL DEFAULT(0),
	[PerUtiAdj] [smallmoney] NOT NULL DEFAULT(0),
	[DesctoTro] [smallmoney] NOT NULL DEFAULT(0),
	[PerHosMis] [smallmoney] NOT NULL DEFAULT(0),
	[PerHosMin] [smallmoney] NOT NULL DEFAULT(0),
	[PerHosSug] [smallmoney] NOT NULL DEFAULT(0),
	[PerHosAdj] [smallmoney] NOT NULL DEFAULT(0),
	[DesctoHos] [smallmoney] NOT NULL DEFAULT(0),
	[Codigo] [int] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.PricesList] PRIMARY KEY CLUSTERED 
([PListID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.PricesList] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[PricesList] ADD CONSTRAINT [DF_PricesList_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[PricesList]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[PricesList]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salPricesList))   
GO

CREATE NONCLUSTERED INDEX IX_salPricesList_ID_PERIOD_COLUMNS   
   ON his.salPricesList (ValidFrom, ValidTo, PListID);   
GO
