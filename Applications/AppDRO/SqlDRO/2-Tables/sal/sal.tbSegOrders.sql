IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salSegOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salSegOrders]'))
	DROP INDEX [IX_salSegOrders_ID_PERIOD_COLUMNS] ON [his].[salSegOrders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salSegOrdersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salSegOrdersDetail]'))
	DROP INDEX [IX_salSegOrdersDetail_ID_PERIOD_COLUMNS] ON [his].[salSegOrdersDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SegOrdersDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[SegOrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[SegOrdersDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SegOrders' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[SegOrders] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[SegOrders]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salSegOrdersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salSegOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salSegOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salSegOrders]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SegOrdersDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[SegOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SegOrders' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[SegOrders]
GO

CREATE TABLE [sal].[SegOrders](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('SG'),
	[StockID] [sto].[StockID] NOT NULL,
	[InvTypeID] [gen].[InvTypeID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.SegOrders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.SegOrders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[SegOrders] ADD CONSTRAINT [DF_SegOrders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sal].[SegOrders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[SegOrders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salSegOrders))   
GO

CREATE NONCLUSTERED INDEX IX_salSegOrders_ID_PERIOD_COLUMNS   
   ON his.salSegOrders (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sal].[SegOrdersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[QtyOrd] [int] NOT NULL,
	[QtySeg] [int] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.SegOrdersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.SegOrdersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[SegOrdersDetail] ADD CONSTRAINT [DF_SegOrdersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


ALTER TABLE [sal].[SegOrdersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[SegOrdersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salSegOrdersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salSegOrdersDetail_ID_PERIOD_COLUMNS   
   ON his.salSegOrdersDetail (ValidFrom, ValidTo, DocID, ProductID);   
GO

