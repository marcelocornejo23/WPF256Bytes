IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salFacAccounting_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salFacAccounting]'))
	DROP INDEX [IX_salFacAccounting_ID_PERIOD_COLUMNS] ON [his].[salFacAccounting]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacAccounting' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[FacAccounting] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[FacAccounting]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salFacAccounting' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salFacAccounting]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacAccounting' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[FacAccounting]
GO

CREATE TABLE [sal].[FacAccounting](
	[FacAccID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL Default(''),
	[ConceptoID] [tinyint] NOT NULL,
	[AccDeuID] [acc].[AccountID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.FacAccounting] PRIMARY KEY CLUSTERED 
([FacAccID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.FacAccounting] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[FacAccounting] ADD CONSTRAINT [DF_FacAccounting_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[FacAccounting]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[FacAccounting]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacAccounting))   
GO

CREATE NONCLUSTERED INDEX IX_salFacAccounting_ID_PERIOD_COLUMNS   
   ON his.salFacAccounting (ValidFrom, ValidTo, FacAccID);   
GO

