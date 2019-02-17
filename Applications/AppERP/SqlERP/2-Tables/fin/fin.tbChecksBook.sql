IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_finChecksBook_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[finChecksBook]'))
	DROP INDEX [IX_finChecksBook_ID_PERIOD_COLUMNS] ON [his].[finChecksBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ChecksBook' AND TABLE_SCHEMA = 'fin')
	BEGIN
		ALTER TABLE [fin].[ChecksBook] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [fin].[ChecksBook]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finChecksBook' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[finChecksBook]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ChecksBook' AND TABLE_SCHEMA = 'fin')
    DROP TABLE  [fin].[ChecksBook]
GO

CREATE TABLE [fin].[ChecksBook](
	[CheckID] [fin].[CheckID] IDENTITY(1,1) NOT NULL,
	[BankID] [fin].[BankID] NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[CheckNumI] [fin].[CheckNum] NOT NULL,
	[CheckNumE] [fin].[CheckNum] NOT NULL,
	[CheckNumC] [fin].[CheckNum] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_fin.ChecksBook] PRIMARY KEY CLUSTERED 
([CheckID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_fin.ChecksBook] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [fin].[ChecksBook] ADD CONSTRAINT [DF_ChecksBook_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [fin].[ChecksBook]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [fin].[ChecksBook]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.finChecksBook))   
GO

CREATE NONCLUSTERED INDEX IX_finChecksBook_ID_PERIOD_COLUMNS   
   ON his.finChecksBook (ValidFrom, ValidTo, CheckID);   
GO