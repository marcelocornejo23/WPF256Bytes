IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SubAccounts' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[SubAccounts]
GO

CREATE TABLE [sal].[SubAccounts](
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[CustPayID] [sal].[CustomerID] NOT NULL,
	[IsDefault] [bit] NOT NULL DEFAULT(0),
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_sal.SubAccounts] PRIMARY KEY CLUSTERED 
([CustomerID] ASC, [CustPayID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

