IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FileTypesMenu' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[FileTypesMenu]
GO
CREATE TABLE [dbo].[FileTypesMenu](
	[MenuID] [int] NOT NULL,
	[FileTypeID] [dbo].[FileTypeID] NOT NULL,
	[Active] [dbo].[Active],
	[IsDefault] [bit] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.FileTypesMenu] PRIMARY KEY CLUSTERED 
([MenuID] ASC, [FileTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.FileTypesMenu] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[FileTypesMenu] ADD CONSTRAINT [DF_FileTypesMenu_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO
