IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankAccounts' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[BankAccounts]
GO

CREATE TABLE [fin].[BankAccounts](
	[BankID] [fin].[BankID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[CityID] [gen].[CityID] NOT NULL,
	[BankAccount] [fin].[BankAccount] NOT NULL,	
	[CBU] [fin].[CBU] NOT NULL,
	[AliasCBU] [fin].[AliasCBU] NOT NULL,
	[CurrencyID] [fin].[CurrencyID] NOT NULL,
	[BTypeID] [fin].[BTypeID] NOT NULL,	
	[AccountID] [acc].[AccountID] NOT NULL,
	[AccPDebID] [acc].[AccountID] NOT NULL,
	[AccPCreID] [acc].[AccountID] NOT NULL,
	[AccPTraID] [acc].[AccountID] NOT NULL,
	[Ich] [bit] NOT NULL default(0),
	[Hsa] [tinyint] NOT NULL default(0),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.BankAccounts] PRIMARY KEY CLUSTERED 
([BankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_fin.BankAccounts] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankAccounts] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankAccounts] ADD CONSTRAINT [DF_BankAccounts_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO