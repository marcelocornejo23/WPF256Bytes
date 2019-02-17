IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FileTablesMenu' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[FileTablesMenu]
GO
CREATE TABLE [dbo].[FileTablesMenu](
	[MenuID] [int] NOT NULL,
	[ParentSchema] [char](3) NOT NULL,
	[ParentTable] [varchar] (20) NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.FileTablesMenu] PRIMARY KEY CLUSTERED 
([MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.FileTablesMenu] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[FileTablesMenu] ADD CONSTRAINT [DF_FileTablesMenu_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO
