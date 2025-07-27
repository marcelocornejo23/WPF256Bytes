IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DocLinks' AND TABLE_SCHEMA = 'doc')
    DROP TABLE  [doc].[DocLinks]
GO

CREATE TABLE [doc].[DocLinks](
	[LinkID] [varchar](100) NOT NULL,
	[Name] [varchar](50) NOT NULL default(''),
	[Header] [varchar](20) NOT NULL default(''),
	[DocTypeID] [tinyint] NOT NULL,
	[UserLevelID] [tinyint] NOT NULL,
	[OrdNum] [tinyint] NOT NULL default(0),
	[UrlAddress] [varchar](250) NOT NULL,
	[ExpDate] [date] NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_doc.DocLinks] PRIMARY KEY CLUSTERED 
([LinkID] ASC, [UrlAddress] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [doc].[DocLinks] 
	(LinkID,Name,Header,DocTypeID,UserLevelID,UrlAddress,CreUser) Values
	('','INSTRUCTIVO PARA AGREGAR UN LINK','',1,1,'https://www.youtube.com/watch?v=yo0JkFMFM3A','MARCELO.CORNEJO')
GO

Select * From [doc].[DocGroups]
Select * From [doc].[DocTypes]
Select * From [doc].[DocLinks]
GO
