IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserGroups' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[UserGroups]
GO
CREATE TABLE [dbo].[UserGroups](
	[UserGroupID] [dbo].[UserGroupID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.UserGroup] PRIMARY KEY CLUSTERED 
(	[UserGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.UserGroup] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

