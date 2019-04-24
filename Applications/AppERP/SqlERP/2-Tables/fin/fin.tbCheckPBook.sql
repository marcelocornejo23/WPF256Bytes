IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finCheckPBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finCheckPBook]'))
	DROP INDEX [IX_finCheckPBook_ID_PERIOD_COLUMNS] ON [his].[finCheckPBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CheckPBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[CheckPBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[CheckPBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finCheckPBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finCheckPBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'CheckPBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[CheckPBook]
GO

CREATE TABLE [fin].[CheckPBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[CheckNum] [fin].[CheckNum] NOT NULL,
	[CheckDate] [date] NOT NULL,
	[DepoDate] [date] NOT NULL,
	[BankDate] [date] NULL,
	[DocIDB] [int] NOT NULL Default(0),
	[Hsa] [tinyint] NOT NULL default(0),
	[Amount] [money] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[StdID] [gen].[StdID],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.CheckPBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.CheckPBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UX_Finances.CheckPBook] UNIQUE NONCLUSTERED 
(	[BankID] ASC,[CheckNum] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[CheckPBook] ADD CONSTRAINT [DF_CheckPBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[CheckPBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[CheckPBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finCheckPBook))   
GO

CREATE NONCLUSTERED INDEX IX_finCheckPBook_ID_PERIOD_COLUMNS   
   ON his.finCheckPBook (ValidFrom, ValidTo, TBankID);   
GO