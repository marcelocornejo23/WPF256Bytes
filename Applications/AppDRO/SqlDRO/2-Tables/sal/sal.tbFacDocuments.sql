IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salFacDocuments_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salFacDocuments]'))
	DROP INDEX [IX_salFacDocuments_ID_PERIOD_COLUMNS] ON [his].[salFacDocuments]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacDocuments' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[FacDocuments] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[FacDocuments]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salFacDocuments' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salFacDocuments]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacDocuments' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[FacDocuments]
GO

CREATE TABLE [sal].[FacDocuments](
	[FacDocID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL Default(''),
	[DocTypeID] [gen].[DocTypeID] NOT NULL,
	[NoteDoc] [gen].[Note] NOT NULL,
	[InvCopies] [tinyint] NOT NULL Default(2),
	[InvCopDif] [tinyint] NOT NULL Default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[RemCopies] [tinyint] NOT NULL Default(2),
	[RemCopDif] [tinyint] NOT NULL Default(0),
	[FinPrice] [bit] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.FacDocuments] PRIMARY KEY CLUSTERED 
([FacDocID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.FacDocuments] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[FacDocuments] ADD CONSTRAINT [DF_FacDocuments_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[FacDocuments]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[FacDocuments]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacDocuments))   
GO

CREATE NONCLUSTERED INDEX IX_salFacDocuments_ID_PERIOD_COLUMNS   
   ON his.salFacDocuments (ValidFrom, ValidTo, FacDocID);   
GO

