IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevOrders]'))
	DROP INDEX [IX_salDevOrders_ID_PERIOD_COLUMNS] ON [his].[salDevOrders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevOrdersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevOrdersDetail]'))
	DROP INDEX [IX_salDevOrdersDetail_ID_PERIOD_COLUMNS] ON [his].[salDevOrdersDetail]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevOrdersCancel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevOrdersCancel]'))
	DROP INDEX [IX_salDevOrdersCancel_ID_PERIOD_COLUMNS] ON [his].[salDevOrdersCancel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersCancel' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevOrdersCancel] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevOrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrders' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevOrders] SET (SYSTEM_VERSIONING = OFF) 
	END
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevOrdersCancel' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevOrdersCancel]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevOrdersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevOrders]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersCancel' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevOrdersCancel]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrders' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevOrders]
GO

CREATE TABLE [sal].[DevOrders](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('PD'),
	[DevLet] [gen].[DocLet] NOT NULL,
	[DevID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[DOrdTypeID] [sal].[DOrdTypeID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
	[DocSerial] [bit] NOT NULL DEFAULT(0),
	[FileName] [gen].[FileName] NOT NULL,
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
 CONSTRAINT [PK_sal.DevOrders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevOrders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[DevOrders] ADD CONSTRAINT [DF_DevOrders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


CREATE TABLE [sal].[DevOrdersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[QtyOrd] [int] NOT NULL,
	[QtyRdv] [int] NOT NULL Default(0),
	[QtySnv] [int] NOT NULL Default(0),
	[QtyDev] [int] NOT NULL Default(0),
	[QtyApp] [int] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DevOrdersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevOrdersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[DevOrdersDetail] ADD CONSTRAINT [DF_DevOrdersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [sal].[DevOrdersCancel](
	[OrdID] [gen].[DocID] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[QtyRdv] [int] NOT NULL Default(0),
	[QtySnv] [int] NOT NULL Default(0),
	[QtyDev] [int] NOT NULL Default(0),
	[QtyApp] [int] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DevOrdersCancel] PRIMARY KEY CLUSTERED 
	([OrdID] ASC, [Doc] ASC, [DocID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevOrdersCancel] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[DevOrdersCancel] ADD CONSTRAINT [DF_DevOrdersCancel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

--HISTORY
ALTER TABLE [sal].[DevOrdersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevOrdersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevOrdersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salDevOrdersDetail_ID_PERIOD_COLUMNS   
   ON his.salDevOrdersDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, SerialID);   
GO

ALTER TABLE [sal].[DevOrders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevOrders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevOrders))   
GO

CREATE NONCLUSTERED INDEX IX_salDevOrders_ID_PERIOD_COLUMNS   
   ON his.salDevOrders (ValidFrom, ValidTo, DocID);   
GO

ALTER TABLE [sal].[DevOrdersCancel]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevOrdersCancel]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevOrdersCancel))   
GO

CREATE NONCLUSTERED INDEX IX_salDevOrdersCancel_ID_PERIOD_COLUMNS   
   ON his.salDevOrdersCancel (ValidFrom, ValidTo, DocID, ProductID, BatchID, SerialID);   
GO
