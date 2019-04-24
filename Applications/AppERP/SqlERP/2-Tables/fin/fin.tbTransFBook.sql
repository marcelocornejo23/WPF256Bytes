IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finTransFBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finTransFBook]'))
	DROP INDEX [IX_finTransFBook_ID_PERIOD_COLUMNS] ON [his].[finTransFBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransFBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[TransFBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[TransFBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finTransFBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finTransFBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransFBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[TransFBook]
GO

CREATE TABLE [fin].[TransFBook](
	[TBankID] [fin].[TBankID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[TTypeID] [fin].[TTypeID] NOT NULL,
	[BankDate] [date] NULL,
	[DocIDB] [int] NOT NULL Default(0),
	[Amount] [money] NOT NULL,
	[Doc] [gen].[DocAccount] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[DocDate] [date] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.TransFBook] PRIMARY KEY CLUSTERED 
([TBankID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.TransFBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [fin].[TransFBook] ADD CONSTRAINT [DF_TransFBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[TransFBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[TransFBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finTransFBook))   
GO

CREATE NONCLUSTERED INDEX IX_finTransFBook_ID_PERIOD_COLUMNS   
   ON his.finTransFBook (ValidFrom, ValidTo, TBankID);   
GO