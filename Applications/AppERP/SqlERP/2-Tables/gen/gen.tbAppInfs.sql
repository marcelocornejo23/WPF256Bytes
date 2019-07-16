IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AppInfs' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[AppInfs]
GO

CREATE TABLE [gen].[AppInfs](
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[Name] [varchar](120) NOT NULL,
	[DocType] [varchar](20) NOT NULL,
	[PrintFormName] [varchar](20) NOT NULL DEFAULT('GENERAL'),
	[PDFPrinter] [bit] NOT NULL Default(0),
	[SendEMail] [bit] NOT NULL Default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.AppInfs] PRIMARY KEY CLUSTERED 
	([DocTyp] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UQ_gen.AppInfs] UNIQUE NONCLUSTERED 
	([rowguid] ASC)	
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [gen].[AppInfs] ADD  CONSTRAINT [DF_AppInfs_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO