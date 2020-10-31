IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Users' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Users]
GO

CREATE TABLE [dbo].[Users](
	[UserID] [dbo].[UserID] IDENTITY(1,1) NOT NULL,
	[Email] [dbo].[Email] NOT NULL,
	[Password] [varbinary](Max) NOT NULL,
	[UserRoleID] [dbo].[UserRoleID] NOT NULL default(0),
	[UserGroupID] [dbo].[UserGroupID] NOT NULL default (0),
	[UserProfileID] [dbo].[UserProfileID] NOT NULL default (0),
	[Active] [dbo].[Active] NOT NULL,
	[IsApproved] [bit] NOT NULL Default (0),
	[IsLokedOut] [bit] NOT NULL Default (0),
	[UserName] [char](20) NOT NULL Default(''),
	[EntityID] [int] NOT NULL Default (0),
	[FirstName] [char](30) NOT NULL,
	[LastName] [char](30) NOT NULL,
	[Address] [dbo].[Address] NULL,
	[City] [dbo].[City] NULL,
	[PostalCode] [dbo].[PostalCode] NULL,
	[Province] [dbo].[Province] NULL,
	[Phone] [dbo].[Phone] NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.Users] PRIMARY KEY CLUSTERED 
(	[UserID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.Users] UNIQUE NONCLUSTERED 
(	[Email] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
