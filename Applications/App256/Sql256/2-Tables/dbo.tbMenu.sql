IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Menu' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Menu]
GO

CREATE TABLE [dbo].[Menu](
	[MenuID] [int] IDENTITY(1,1) NOT NULL,
	[PadID] [int] NOT NULL,
	[OrdNum] [int] NOT NULL,
	[SubMenu] [varchar](50) NOT NULL default(''),
	[Header] [varchar](50) NOT NULL,
	[AssemblyName] [varchar](50) NOT NULL,
	[ParentControl] [varchar](50) NOT NULL default(''),
	[UserControl] [varchar](50) NOT NULL,
	[Icon] [varchar](500) NOT NULL,
	[Parameter] [varchar](20) NOT NULL default(''),
	[AccessFilterID] [TinyInt] NOT NULL default(0),
	[Note] [varchar](250) NOT NULL default(''),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Menu] PRIMARY KEY CLUSTERED 
(	[MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Menu] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Menu] ADD DEFAULT ('') FOR [Icon]
GO
ALTER TABLE [dbo].[Menu] ADD CONSTRAINT [DF_dbo.Menu_rowguid] DEFAULT (newid()) FOR [rowguid]
GO
