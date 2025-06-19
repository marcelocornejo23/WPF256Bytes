IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserGroupAdmins' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[UserGroupAdmins]
GO
CREATE TABLE [dbo].[UserGroupAdmins](
	[UserID] [int] NOT NULL,
	[UserGroupID] [tinyint] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.UserGroupAdmins] PRIMARY KEY CLUSTERED 
([UserID] ASC, [UserGroupID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
