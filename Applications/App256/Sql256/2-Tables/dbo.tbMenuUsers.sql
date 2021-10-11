IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'MenuUsers' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[MenuUsers]
GO

CREATE TABLE [dbo].[MenuUsers](
	[UserID] [int] NOT NULL,
	[MenuID] [int]  NOT NULL,
	[IsOpen] [bit] NOT NULL,
	[OrdNum] [int] NOT NULL,
 CONSTRAINT [PK_dbo.MenuUsers] PRIMARY KEY CLUSTERED 
(	[UserID] ASC, [MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[MenuUsers] ADD CONSTRAINT [DF_dbo.MenuUsers_rowguid] DEFAULT (newid()) FOR [rowguid]
GO
