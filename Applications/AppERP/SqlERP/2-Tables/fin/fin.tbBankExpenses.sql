IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankExpenses' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[BankExpenses]
GO

CREATE TABLE [fin].[BankExpenses](
	[BExpID] [fin].[BExpID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[AccountID] [acc].[AccountID] NOT NULL,
	[Iva] [bit] NOT NULL,
	[Idc] [bit] NOT NULL,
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

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankExpRel' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[BankExpRel]
GO

CREATE TABLE [fin].[BankExpRel](
	[BankID] [fin].[BankID] NOT NULL,
	[BExpID] [fin].[BExpID] NOT NULL,
	[Amount] [money] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.BankExpRel] PRIMARY KEY CLUSTERED 
([BankID] ASC, [BExpID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.BankExpRel] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[BankExpRel] ADD CONSTRAINT [DF_BankExpRel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_finBankExpRel_finBankAccounts_Cascade')
	ALTER TABLE [fin].[BankExpRel] DROP CONSTRAINT [FK_finBankExpRel_finBankAccounts_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankAccounts' AND TABLE_SCHEMA = 'fin') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankExpRel' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[BankExpRel]
		   ADD CONSTRAINT FK_finBankExpRel_finBankAccounts_Cascade
		   FOREIGN KEY (BankID) REFERENCES [fin].[BankAccounts](BankID) ON DELETE CASCADE
	END
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_finBankExpRel_finBankExpenses_Cascade')
	ALTER TABLE [fin].[BankExpRel] DROP CONSTRAINT [FK_finBankExpRel_finBankExpenses_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankExpenses' AND TABLE_SCHEMA = 'fin') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'BankExpRel' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[BankExpRel]
		   ADD CONSTRAINT FK_finBankExpRel_finBankExpenses_Cascade
		   FOREIGN KEY (BExpID) REFERENCES [fin].[BankExpenses](BExpID) ON DELETE CASCADE
	END
GO
