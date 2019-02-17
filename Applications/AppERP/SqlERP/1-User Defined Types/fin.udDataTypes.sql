CREATE TYPE [fin].[BankID] FROM [smallint] NOT NULL
CREATE TYPE [fin].[CashID] FROM [tinyint] NOT NULL
CREATE TYPE [fin].[CurrencyID] FROM [tinyint] NOT NULL
CREATE TYPE [fin].[BTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [fin].[BExpID] FROM [tinyint] NOT NULL
CREATE TYPE [fin].[TTypeID] FROM [tinyint] NOT NULL
CREATE TYPE [fin].[CheckNum] FROM [char](8) NOT NULL
CREATE TYPE [fin].[TBankID] FROM [int] NOT NULL
CREATE TYPE [fin].[CheckID] FROM [int] NOT NULL
CREATE TYPE [fin].[CBU] FROM [char](22) NOT NULL
CREATE TYPE [fin].[AliasCBU] FROM [char](20) NOT NULL
CREATE TYPE [fin].[BankAccount] FROM [char](16) NOT NULL


EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[fin].[BankAccount]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[fin].[CBU]' 
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[fin].[AliasCBU]' 
GO