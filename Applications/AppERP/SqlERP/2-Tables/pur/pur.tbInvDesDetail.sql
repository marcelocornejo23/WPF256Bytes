IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purInvDesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purInvDesDetail]'))
	DROP INDEX [IX_purInvDesDetail_ID_PERIOD_COLUMNS] ON [his].[purInvDesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[InvDesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[InvDesDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purInvDesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purInvDesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesDetail' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[InvDesDetail]
GO


CREATE TABLE [pur].[InvDesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Description] [varchar](200) NOT NULL,
	[IvaTasaID] [acc].[IvaTasaID] NOT NULL,
	[IvaTasa] [smallmoney] NOT NULL,
	[Price] [money] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.InvDesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [Item] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.InvDesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[InvDesDetail] ADD CONSTRAINT [DF_InvDesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[InvDesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[InvDesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purInvDesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purInvDesDetail_ID_PERIOD_COLUMNS   
   ON his.purInvDesDetail (ValidFrom, ValidTo, DocID, Item);   
GO
