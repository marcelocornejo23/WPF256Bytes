IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DocGroups' AND TABLE_SCHEMA = 'doc')
    DROP TABLE  [doc].[DocGroups]
GO

CREATE TABLE [doc].[DocGroups](
	[DocGroupID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [char](20) NOT NULL,
	[UserLevelID] [tinyint] NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[Duplicate] [bit] NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_doc.DocGroups] PRIMARY KEY CLUSTERED 
([DocGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_doc.DocGroups] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [doc].[DocGroups] (Name,UserLevelID,OrdNum,Duplicate) values ('SISTEMA',1,2,0)
Insert Into [doc].[DocGroups] (Name,UserLevelID,OrdNum,Duplicate) values ('ISO',1,1,1)
Insert Into [doc].[DocGroups] (Name,UserLevelID,OrdNum,Duplicate) values ('DOCUMENTOS',2,3,1)
Insert Into [doc].[DocGroups] (Name,UserLevelID,OrdNum,Duplicate) values ('DATOS',2,4,1)
GO


