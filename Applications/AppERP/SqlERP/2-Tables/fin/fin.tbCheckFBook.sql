IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finCheckFBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finCheckFBook]'))
	DROP INDEX [IX_finCheckFBook_ID_PERIOD_COLUMNS] ON [his].[finCheckFBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CheckFBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[CheckFBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[CheckFBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finCheckFBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finCheckFBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CheckFBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[CheckFBook]
GO

CREATE TABLE [fin].[CheckFBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[CheckNum] [fin].[CheckNum] NOT NULL,
	[CheckDate] [date] NOT NULL,
	[DepoDate] [date] NOT NULL,
	[BankDate] [date] NULL,
	[DocIDB] [int] NOT NULL Default(0),
	[Hsa] [tinyint] NOT NULL default(0),
	[Own] [bit] NOT NULL default(1),
	[Amount] [money] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[StdID] [gen].[StdID],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.CheckFBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CheckFBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UX_Finances.CheckFBook] UNIQUE NONCLUSTERED 
(	[BankID] ASC,[CheckNum] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[CheckFBook] ADD CONSTRAINT [DF_CheckFBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[CheckFBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[CheckFBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCheckFBook))   
GO

CREATE NONCLUSTERED INDEX IX_finCheckFBook_ID_PERIOD_COLUMNS   
   ON his.finCheckFBook (ValidFrom, ValidTo, TBankID);   
GO