IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finTransTBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finTransTBook]'))
	DROP INDEX [IX_finTransTBook_ID_PERIOD_COLUMNS] ON [his].[finTransTBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransTBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[TransTBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[TransTBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finTransTBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finTransTBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransTBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[TransTBook]
GO

CREATE TABLE [fin].[TransTBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[TTypeID] [fin].[TTypeID] NOT NULL,
	[BankDate] [date] NULL,
	[DocIDB] [int] NOT NULL Default(0),
	[Amount] [money] NOT NULL,
	[DocDate] [date] NULL,
	[DocI] [gen].[DocAccount] NOT NULL,
	[DocIDI] [gen].[DocID] NOT NULL,
	[DocO] [gen].[DocAccount] NOT NULL Default(''),
	[DocIDO] [gen].[DocID] NOT NULL Default(0),
	[Note] [gen].[Note] NOT NULL,
	[Received] [gen].[Note] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.TransTBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.TransTBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[TransTBook] ADD CONSTRAINT [DF_TransTBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[TransTBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[TransTBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finTransTBook))   
GO

CREATE NONCLUSTERED INDEX IX_finTransTBook_ID_PERIOD_COLUMNS   
   ON his.finTransTBook (ValidFrom, ValidTo, TBankID);   
GO