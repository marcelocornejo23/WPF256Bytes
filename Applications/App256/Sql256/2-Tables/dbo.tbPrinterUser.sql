IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PrinterMenuUsers' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[PrinterMenuUsers]
GO

CREATE TABLE [dbo].[PrinterMenuUsers](
	[UserID] [int] NOT NULL,
	[MenuID] [int] NOT NULL,
	[PrintTrayID] [int] NOT NULL,
	[ComputerID] [int] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.PrinterMenuUsers] PRIMARY KEY CLUSTERED 
(	[UserID] ASC, [MenuID] ASC, [PrintTrayID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
