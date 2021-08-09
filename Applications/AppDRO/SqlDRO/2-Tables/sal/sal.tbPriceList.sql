IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salPriceList_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salPriceList]'))
	DROP INDEX [IX_salPriceList_ID_PERIOD_COLUMNS] ON [his].[salPriceList]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PriceList' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[PriceList] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[PriceList]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salPriceList' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salPriceList]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PriceList' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[PriceList]
GO

CREATE TABLE [sal].[PriceList](
	[PListID] [sal].[PListID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[ApplyPTope] [bit] NOT NULL DEFAULT(0),
	[PListTypeID] [tinyint] NOT NULL,
	[PListBaseID] [bit] NOT NULL DEFAULT(0),
	[DaysDue] [int] NOT NULL,
	[PerAdj] [smallmoney] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.PriceList] PRIMARY KEY CLUSTERED 
([PListID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.PriceList] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[PriceList] ADD CONSTRAINT [DF_PriceList_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[PriceList]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[PriceList]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salPriceList))   
GO

CREATE NONCLUSTERED INDEX IX_salPriceList_ID_PERIOD_COLUMNS   
   ON his.salPriceList (ValidFrom, ValidTo, PListID);   
GO
