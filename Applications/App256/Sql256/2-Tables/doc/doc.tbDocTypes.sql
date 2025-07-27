IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DocTypes' AND TABLE_SCHEMA = 'doc')
    DROP TABLE  [doc].[DocTypes]
GO

CREATE TABLE [doc].[DocTypes](
	[DocTypeID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [char](20) NOT NULL,
	[DocGroupID] [tinyint] NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_doc.DocTypes] PRIMARY KEY CLUSTERED 
([DocTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_doc.DocTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [doc].[DocTypes] (Name,DocGroupID,OrdNum) values ('APLICACION',1,2)
Insert Into [doc].[DocTypes] (Name,DocGroupID,OrdNum) values ('SISTEMA',1,3)
Insert Into [doc].[DocTypes] (Name,DocGroupID,OrdNum) values ('ISO',2,1)
Insert Into [doc].[DocTypes] (Name,DocGroupID,OrdNum) values ('DOCUMENTOS',3,4)
Insert Into [doc].[DocTypes] (Name,DocGroupID,OrdNum) values ('DATOS',4,5)
GO
