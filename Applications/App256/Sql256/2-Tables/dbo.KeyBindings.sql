IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'KeyBindings' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[KeyBindings]
GO

CREATE TABLE [dbo].[KeyBindings](
	[UserGroupID] [tinyint] NOT NULL,
	[UserID] [int] NOT NULL,
	[KeyGesture] [varchar](20)  NOT NULL,
	[WriteText] [varchar](250) NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_dbo.KeyBindings] PRIMARY KEY CLUSTERED 
(	[UserGroupID] ASC, [UserID] ASC, [KeyGesture] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY],
 CONSTRAINT [UQ_dbo.KeyBindings] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[KeyBindings] ADD CONSTRAINT [DF_dbo.KeyBindings_rowguid] DEFAULT (newid()) FOR [rowguid]
GO
