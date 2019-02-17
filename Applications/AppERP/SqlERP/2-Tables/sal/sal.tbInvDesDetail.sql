IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salInvDesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salInvDesDetail]'))
	DROP INDEX [IX_salInvDesDetail_ID_PERIOD_COLUMNS] ON [his].[salInvDesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[InvDesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[InvDesDetail]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salInvDesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salInvDesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InvDesDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[InvDesDetail]
GO

CREATE TABLE [sal].[InvDesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Description] [varchar](200) NOT NULL,
	[IvaTasaID] [acc].[IvaTasaID] NOT NULL,
	[IvaTasa] [smallmoney] NOT NULL,
	[Price] [money] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.InvDesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [Item] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.InvDesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[InvDesDetail] ADD CONSTRAINT [DF_InvDesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[InvDesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[InvDesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salInvDesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salInvDesDetail_ID_PERIOD_COLUMNS   
   ON his.salInvDesDetail (ValidFrom, ValidTo, DocID, Item);   
GO

