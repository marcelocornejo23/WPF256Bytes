IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salFacCommercials_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salFacCommercials]'))
	DROP INDEX [IX_salFacCommercials_ID_PERIOD_COLUMNS] ON [his].[salFacCommercials]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacCommercials' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[FacCommercials] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[FacCommercials]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salFacCommercials' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salFacCommercials]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacCommercials' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[FacCommercials]
GO

CREATE TABLE [sal].[FacCommercials](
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
	[PListID] [tinyint] NOT NULL Default(0),
	[Discount3] [smallmoney] NOT NULL Default(0),
	[Discount4] [smallmoney] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.FacCommercials] PRIMARY KEY CLUSTERED 
([FacComID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.FacCommercials] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[FacCommercials] ADD CONSTRAINT [DF_FacCommercials_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[FacCommercials]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[FacCommercials]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacCommercials))   
GO

CREATE NONCLUSTERED INDEX IX_salFacCommercials_ID_PERIOD_COLUMNS   
   ON his.salFacCommercials (ValidFrom, ValidTo, FacComID);   
GO

