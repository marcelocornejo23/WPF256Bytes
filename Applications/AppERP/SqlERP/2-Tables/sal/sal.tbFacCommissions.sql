IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salFacCommissions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salFacCommissions]'))
	DROP INDEX [IX_salFacCommissions_ID_PERIOD_COLUMNS] ON [his].[salFacCommissions]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacCommissions' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[FacCommissions] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[FacCommissions]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salFacCommissions' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salFacCommissions]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacCommissions' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[FacCommissions]
GO

CREATE TABLE [sal].[FacCommissions](
	[FacSalID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL Default(''),
	[SPersonID] [sal].[SPersonID] NOT NULL default(0),
	[PerSale] [smallmoney] NOT NULL default(0),
	[PerPaid] [smallmoney] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.FacCommissions] PRIMARY KEY CLUSTERED 
([FacSalID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.FacCommissions] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[FacCommissions] ADD CONSTRAINT [DF_FacCommissions_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[FacCommissions]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[FacCommissions]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacCommissions))   
GO

CREATE NONCLUSTERED INDEX IX_salFacCommissions_ID_PERIOD_COLUMNS   
   ON his.salFacCommissions (ValidFrom, ValidTo, FacSalID);   
GO

