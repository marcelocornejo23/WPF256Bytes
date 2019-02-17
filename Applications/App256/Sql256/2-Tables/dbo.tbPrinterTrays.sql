IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PrinterTrays' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[PrinterTrays]
GO

CREATE TABLE [dbo].[PrinterTrays](
	[PrintTrayID] [int] IDENTITY(1,1) NOT NULL,
	[PrinterID] [tinyint] NOT NULL,
	[Tray] [tinyint] NOT NULL,
	[PrintFormID] [tinyint] NOT NULL default(0),
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[IsPrivate] [bit] NOT NULL default (0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.PrinterTrays] PRIMARY KEY CLUSTERED 
(	[PrintTrayID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UX_dbo.PrinterTrays] UNIQUE NONCLUSTERED 
(	[PrinterID] ASC, [Tray] ASC, [PrintFormID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.PrinterTrays] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PrinterTrays] 
	ADD CONSTRAINT [DF_PrinterTrays_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO