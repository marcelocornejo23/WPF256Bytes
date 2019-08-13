IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_dboUsers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[dboUsers]'))
	DROP INDEX [IX_dboUsers_ID_PERIOD_COLUMNS] ON [his].[dboUsers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Users' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[Users] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [dbo].[Users]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'dboUsers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[dboUsers]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Users' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Users]
GO

CREATE TABLE [dbo].[Users](
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[UserName] [char](20) NOT NULL,
	[Active] [bit] NOT NULL default (1),
	[Enabled] [bit] NOT NULL default (1),
	[UserGroupID] [tinyint] NOT NULL default (0),
	[UserProfileID] [tinyint] NOT NULL default (0),
	[ThemeID] [int] NOT NULL default (0),
	[EMail] [varchar](50) NOT NULL default (''),
	[Resolution] [varchar](15) NOT NULL default(''),
	[FormZoom] [int] NOT NULL default(100),
	[OpenMenu] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.Users] PRIMARY KEY CLUSTERED 
(	[UserID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.Users] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UX_dbo.Users] UNIQUE NONCLUSTERED 
(	[UserName] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Users] ADD CONSTRAINT [DF_dbo.Users_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [dbo].[Users]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [dbo].[Users]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.dboUsers))   
GO

CREATE NONCLUSTERED INDEX IX_dboUsers_ID_PERIOD_COLUMNS   
   ON his.dboUsers (ValidFrom, ValidTo, UserID);   
GO
