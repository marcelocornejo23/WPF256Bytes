IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salInvDesCheck_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salInvDesCheck]'))
	DROP INDEX [IX_salInvDesCheck_ID_PERIOD_COLUMNS] ON [his].[salInvDesCheck]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesCheck' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[InvDesCheck] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[InvDesCheck]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salInvDesCheck' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salInvDesCheck]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesCheck' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[InvDesCheck]
GO

CREATE TABLE [sal].[InvDesCheck](
	[DocID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[TBankID] [int] NOT NULL,
	[IvaTasaID] [acc].[IvaTasaID] NOT NULL,
	[IvaTasa] [smallmoney] NOT NULL,
	[AmountExp] [money] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.InvDesCheck] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [TBankID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.InvDesCheck] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[InvDesCheck] ADD CONSTRAINT [DF_InvDesCheck_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[InvDesCheck]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[InvDesCheck]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salInvDesCheck))   
GO

CREATE NONCLUSTERED INDEX IX_salInvDesCheck_ID_PERIOD_COLUMNS   
   ON his.salInvDesCheck (ValidFrom, ValidTo, DocID, TBankID);   
GO

