IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_genCities_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[genCities]'))
	DROP INDEX [IX_genCities_ID_PERIOD_COLUMNS] ON [his].[genCities]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Cities' AND TABLE_SCHEMA = 'gen')
	BEGIN
		ALTER TABLE [gen].[Cities] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [gen].[Cities]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'genCities' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[genCities]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Cities' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[Cities]
GO

CREATE TABLE [gen].[Cities](
	[CityID] [gen].[CityID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[ProvinceID] [tinyint] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[Active] [dbo].[Active],
	[Default] [bit] NOT NULL default (0),
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.Cities] PRIMARY KEY CLUSTERED 
(	[CityID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_gen.Cities] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [gen].[Cities] ADD  CONSTRAINT [DF_Cities_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [gen].[Cities]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [gen].[Cities]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.genCities))   
GO

CREATE NONCLUSTERED INDEX IX_genCities_ID_PERIOD_COLUMNS   
   ON his.genCities (ValidFrom, ValidTo, CityID);   
GO

