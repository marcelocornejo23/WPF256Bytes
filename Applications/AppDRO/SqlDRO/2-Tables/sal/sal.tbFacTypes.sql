IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salFacTypes_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salFacTypes]'))
	DROP INDEX [IX_salFacTypes_ID_PERIOD_COLUMNS] ON [his].[salFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[FacTypes] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[FacTypes]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salFacTypes' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salFacTypes]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypes' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[FacTypes]
GO

CREATE TABLE [sal].[FacTypes](
	[FacTypeID] [gen].[FacTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacComID] [int] NOT NULL,
	[FacComRO] [bit] NOT NULL default(0),
	[FacAccID] [int] NOT NULL,
	[FacAccRO] [bit] NOT NULL default(0),
	[FacDocID] [int] NOT NULL,
	[FacDocRO] [bit] NOT NULL default(0),
	[FacSalID] [int] NOT NULL,
	[FacSalRO] [bit] NOT NULL default(0),
	[FacExtID] [int] NOT NULL default(0),
	[FacExtRO] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[CustInvID] [sal].[CustomerID] NOT NULL Default(0),
	[CustPayID] [sal].[CustomerID] NOT NULL Default(0),
	[StockID] [sto].[StockID] NOT NULL Default(1),
	[TemplateID] [sal].[TemplateID] NOT NULL Default(0),
	[DecPrice] [tinyint] NOT NULL Default(2),
	[PriceUnit] [bit] NOT NULL Default(0),
	[FixPrice] [tinyint] NOT NULL Default(1),
	[PurTypeID] [gen].[InvTypeID] NOT NULL DEFAULT(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.FacTypes] PRIMARY KEY CLUSTERED 
([FacTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_sal.FacTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.FacTypes] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[FacTypes] ADD CONSTRAINT [DF_FacTypes_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[FacTypes]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[FacTypes]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacTypes))   
GO

CREATE NONCLUSTERED INDEX IX_salFacTypes_ID_PERIOD_COLUMNS   
   ON his.salFacTypes (ValidFrom, ValidTo, FacTypeID);   
GO

