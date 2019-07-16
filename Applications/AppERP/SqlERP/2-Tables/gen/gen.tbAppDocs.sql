IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AppDocs' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[AppDocs]
GO

CREATE TABLE [gen].[AppDocs](
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[Name] [varchar](120) NOT NULL,
	[DocType] [varchar](20) NOT NULL,
	[PrintFormName] [varchar](20) NOT NULL DEFAULT('GENERAL'),
	[MaxCopies] [tinyint] NOT NULL Default(0),
	[DefCopies] [int] NOT NULL Default(0),
	[DifCopies] [tinyint] NOT NULL Default(0),
	[PosCopies] [tinyint] NOT NULL Default(0),
	[PDFPrinter] [bit] NOT NULL Default(0),
	[PrintAfterInsert] [bit] NOT NULL Default(0),
	[PrintAfterUpdate] [bit] NOT NULL Default(0),
	[PrintPreview] [bit] NOT NULL Default(0),
	[SendEMail] [bit] NOT NULL Default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.AppDocs] PRIMARY KEY CLUSTERED 
	([DocTyp] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UQ_gen.AppDocs] UNIQUE NONCLUSTERED 
	([rowguid] ASC)	
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [gen].[AppDocs] ADD  CONSTRAINT [DF_AppDocs_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO
