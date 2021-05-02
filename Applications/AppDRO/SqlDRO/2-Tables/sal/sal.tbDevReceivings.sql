IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevReceivings_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevReceivings]'))
	DROP INDEX [IX_salDevReceivings_ID_PERIOD_COLUMNS] ON [his].[salDevReceivings]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevReceivingsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevReceivingsDetail]'))
	DROP INDEX [IX_salDevReceivingsDetail_ID_PERIOD_COLUMNS] ON [his].[salDevReceivingsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevReceivingsDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevReceivingsDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevReceivings' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevReceivings] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevReceivingsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevReceivingsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salDevReceivings' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salDevReceivings]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevReceivingsDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevReceivingsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevReceivings' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevReceivings]
GO

CREATE TABLE [sal].[DevReceivings](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('ID'),
	[OrdID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL default(15),
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[DOrdTypeID] [sal].[DOrdTypeID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[AgentID] [snt].[AgentID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
	[Priority] [tinyint] NOT NULL DEFAULT(5),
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
 CONSTRAINT [PK_sal.DevReceivings] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevReceivings] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[DevReceivings] ADD CONSTRAINT [DF_DevReceivings_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

CREATE TABLE [sal].[DevReceivingsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[QtyRdv] [int] NOT NULL,
	[QtySnv] [int] NOT NULL,
	[QtyDev] [int] NOT NULL,
	[SerialPD] [pro].[SerialID] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DevReceivingsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevReceivingsDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[DevReceivingsDetail] ADD CONSTRAINT [DF_DevReceivingsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


ALTER TABLE [sal].[DevReceivings]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevReceivings]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevReceivings))   
GO

CREATE NONCLUSTERED INDEX IX_salDevReceivings_ID_PERIOD_COLUMNS   
   ON his.salDevReceivings (ValidFrom, ValidTo, DocID);   
GO

ALTER TABLE [sal].[DevReceivingsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevReceivingsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevReceivingsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salDevReceivingsDetail_ID_PERIOD_COLUMNS   
   ON his.salDevReceivingsDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, SerialID);   
GO

