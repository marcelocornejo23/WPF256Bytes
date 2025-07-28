IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DocLinks' AND TABLE_SCHEMA = 'doc')
    DROP TABLE  [doc].[DocLinks]
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DocLinks' AND TABLE_SCHEMA = 'doc')
    DROP TABLE  [doc].[DocLinks]
GO

CREATE TABLE [doc].[DocLinks](
	[LinkID] [varchar](100) NOT NULL,
	[DataSource] [varchar](50) NOT NULL default(''),
	[DataID] [int] NOT NULL default(0),
	[FieldName] [varchar](20) NOT NULL default(''),
	[UserGroupID] [tinyint] NOT NULL default(0),
	[UserProfileID] [tinyint] NOT NULL default(0),
	[UserLevelID] [tinyint] NOT NULL default(0),
	[Name] [varchar](50) NOT NULL default(''),
	[Header] [varchar](20) NOT NULL default(''),
	[DocTypeID] [tinyint] NOT NULL,
	[OrdNum] [tinyint] NOT NULL default(0),
	[UrlAddress] [varchar](250) NOT NULL,
	[ExpDate] [date] NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_doc.DocLinks] PRIMARY KEY CLUSTERED 
([LinkID] ASC, [DataSource] ASC, [DataID] ASC, [FieldName] ASC, [UrlAddress] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


Insert Into [doc].[DocLinks] 
	(LinkID,Name,DocTypeID,UrlAddress,CreUser) Values
	('','INSTRUCTIVO PARA AGREGAR UN LINK',1,
		'https://docs.google.com/document/d/1m8ijiMOZlcZCEWiqGqGOLOqFMB8I7SRE/edit?usp=drive_link&ouid=114496929276597630572&rtpof=true&sd=true',
		'MARCELO.CORNEJO')
GO

Select * From [doc].[DocGroups]
Select * From [doc].[DocTypes]
Select * From [doc].[DocLinks]
GO
