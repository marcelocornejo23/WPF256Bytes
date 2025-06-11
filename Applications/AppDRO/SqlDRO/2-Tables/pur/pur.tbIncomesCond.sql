IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'IncomesCond' AND TABLE_SCHEMA = 'log')
    DROP TABLE  [pur].[IncomesCond]
GO

CREATE TABLE [pur].[IncomesCond](
	[ConditionID] [TinyInt] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_log.IncomesCond] PRIMARY KEY CLUSTERED 
([ConditionID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [pur].[IncomesCond] (Name,Active,Enabled,CreUser) Values ('BUENA',1,1,'MC')
Insert Into [pur].[IncomesCond] (Name,Active,Enabled,CreUser) Values ('REGULAR',1,1,'MC')
Insert Into [pur].[IncomesCond] (Name,Active,Enabled,CreUser) Values ('MALA',1,1,'MC')
GO
