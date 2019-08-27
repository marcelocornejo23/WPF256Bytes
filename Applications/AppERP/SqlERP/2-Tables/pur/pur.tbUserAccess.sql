IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserAccess' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[UserAccess]
GO

CREATE TABLE [pur].[UserAccess](
	[UserName] [varchar](20) NOT NULL,
	[GroupName] [varchar](30) NOT NULL,
	[EntityID] [int] NOT NULL,
	[UnLocked] [dbo].[Active],
	[IsCustom] [bit] NOT NULL default(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.UserAccess] PRIMARY KEY CLUSTERED 
([UserName] ASC, [GroupName] ASC, [EntityID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.UserAccess] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[UserAccess] ADD CONSTRAINT [DF_UserAccess_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'GroupAccess' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[GroupAccess]
GO

CREATE TABLE [pur].[GroupAccess](
	[UserGroupID] [tinyint] NOT NULL,
	[UserProfileID] [tinyint] NOT NULL,
	[GroupName] [varchar](30) NOT NULL,
	[EntityID] [int] NOT NULL,
	[UnLocked] [dbo].[Active],
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.GroupAccess] PRIMARY KEY CLUSTERED 
([UserGroupID] ASC, [UserProfileID] ASC, [GroupName] ASC, [EntityID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.GroupAccess] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[GroupAccess] ADD CONSTRAINT [DF_GroupAccess_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO
