IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Currencies' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[Currencies]
GO

CREATE TABLE [fin].[Currencies](
	[CurrencyID] [fin].[CurrencyID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Currency] [varchar](5) NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_fin.Currencies] PRIMARY KEY CLUSTERED 
([CurrencyID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

