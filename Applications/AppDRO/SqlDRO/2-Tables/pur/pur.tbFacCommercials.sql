IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purFacCommercials_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purFacCommercials]'))
	DROP INDEX [IX_purFacCommercials_ID_PERIOD_COLUMNS] ON [his].[purFacCommercials]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacCommercials' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[FacCommercials] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[FacCommercials]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purFacCommercials' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purFacCommercials]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacCommercials' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[FacCommercials]
GO

CREATE TABLE [pur].[FacCommercials](
	[FacComID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL Default(''),
	[PayTypeID] [acc].[PayTypeID] NOT NULL,
	[PayMethID] [acc].[PayMethID] NOT NULL,
	[DaysVal] [int] NOT NULL Default(0),
	[DaysExp] [int] NOT NULL Default(0),
	[DiscExp] [smallmoney] NOT NULL Default(0),
	[DaysFin] [int] NOT NULL Default(0),
	[DiscFin] [smallmoney] NOT NULL Default(0),
	[FDiscount] [bit] NOT NULL Default(0),
	[Discount1] [smallmoney] NOT NULL Default(0),
	[Discount2] [smallmoney] NOT NULL Default(0),
	[DiscountG] [smallmoney] NOT NULL Default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[Discount3] [smallmoney] NOT NULL Default(0),
	[Discount4] [smallmoney] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.FacCommercials] PRIMARY KEY CLUSTERED 
([FacComID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.FacCommercials] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[FacCommercials] ADD CONSTRAINT [DF_FacCommercials_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[FacCommercials]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[FacCommercials]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purFacCommercials))   
GO

CREATE NONCLUSTERED INDEX IX_purFacCommercials_ID_PERIOD_COLUMNS   
   ON his.purFacCommercials (ValidFrom, ValidTo, FacComID);   
GO

