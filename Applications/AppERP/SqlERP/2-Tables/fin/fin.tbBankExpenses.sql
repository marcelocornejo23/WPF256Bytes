IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankExpenses' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[BankExpenses]
GO

CREATE TABLE [fin].[BankExpenses](
	[BExpID] [fin].[BExpID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[Iva] [bit] NOT NULL,
	[Ich] [bit] NOT NULL,
	[Cal] [bit] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.BankExpenses] PRIMARY KEY CLUSTERED 
([BExpID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankExpenses] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankExpenses] ADD CONSTRAINT [DF_BankExpenses_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO