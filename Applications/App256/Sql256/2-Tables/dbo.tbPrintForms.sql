IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PrintForms' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[PrintForms]
GO

CREATE TABLE [dbo].[PrintForms](
	[PrintFormID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](20) NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[PaperSizeID] [tinyint] NOT NULL,
	[PaperTypeID] [tinyint] NOT NULL,
	[Orientation] [char](10) NOT NULL,
	[BothSides] [varchar](15) NOT NULL default('NO'),
	[PagesPerSheet] [tinyint] NOT NULL default(1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PrintForms] PRIMARY KEY CLUSTERED 
(	[PrintFormID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.PrintForms] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PrintForms] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PrintForms] 
	ADD CONSTRAINT [DF_PrintForms_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO