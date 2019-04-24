IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finCheckTBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finCheckTBook]'))
	DROP INDEX [IX_finCheckTBook_ID_PERIOD_COLUMNS] ON [his].[finCheckTBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CheckTBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[CheckTBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[CheckTBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finCheckTBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finCheckTBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CheckTBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[CheckTBook]
GO

CREATE TABLE [fin].[CheckTBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[CurrencyID] [fin].[CurrencyID] NOT NULL,
	[CheckNum] [fin].[CheckNum] NOT NULL,
	[CheckDate] [date] NOT NULL,
	[DepoDate] [date] NULL,
	[BankDate] [date] NULL,
	[DocIDB] [int] NOT NULL Default(0),
	[Hsa] [tinyint] NOT NULL default(0),
	[Own] [bit] NOT NULL default(1),
	[Amount] [money] NOT NULL,
	[DocI] [gen].[DocAccount] NOT NULL,
	[DocIDI] [gen].[DocID] NOT NULL,
	[DocO] [gen].[DocAccount] NOT NULL default(''),
	[DocIDO] [gen].[DocID] NOT NULL default(0),
	[StdID] [gen].[StdID],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.CheckTBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CheckTBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UX_Finances.CheckTBook] UNIQUE NONCLUSTERED 
(	[BankID] ASC,[CityID] ASC,[CheckNum] ASC,[CurrencyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[CheckTBook] ADD CONSTRAINT [DF_CheckTBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[CheckTBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[CheckTBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCheckTBook))   
GO

CREATE NONCLUSTERED INDEX IX_finCheckTBook_ID_PERIOD_COLUMNS   
   ON his.finCheckTBook (ValidFrom, ValidTo, TBankID);   
GO
