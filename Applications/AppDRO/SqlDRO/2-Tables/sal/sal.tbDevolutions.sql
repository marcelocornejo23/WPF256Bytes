IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevolutions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevolutions]'))
	DROP INDEX [IX_salDevolutions_ID_PERIOD_COLUMNS] ON [his].[salDevolutions]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salDevolutionsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salDevolutionsDetail]'))
	DROP INDEX [IX_salDevolutionsDetail_ID_PERIOD_COLUMNS] ON [his].[salDevolutionsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevolutionsDetail' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevolutionsDetail] SET (SYSTEM_VERSIONING = OFF) 
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Devolutions' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[Devolutions] SET (SYSTEM_VERSIONING = OFF) 
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevolutionsDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevolutionsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Devolutions' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Devolutions]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevolutionsDetail' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DevolutionsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Devolutions' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[Devolutions]
GO

CREATE TABLE [sal].[Devolutions](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('DV'),
	[OrdID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[CustomerID] [sal].[CustomerID] NOT NULL,
	[DOrdTypeID] [sal].[DOrdTypeID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[LogAgentID] [sal].[CustomerID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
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
 CONSTRAINT [PK_sal.Devolutions] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.Devolutions] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[Devolutions] ADD CONSTRAINT [DF_Devolutions_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


CREATE TABLE [sal].[DevolutionsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[QtyDev] [int] NOT NULL,
	[QtyApp] [int] NOT NULL,
	[QtyRev] [int] NOT NULL,
	[QtyRdv] [int] NOT NULL,
	[SerialPD] [pro].[SerialID] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sal.DevolutionsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sal.DevolutionsDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sal].[DevolutionsDetail] ADD CONSTRAINT [DF_DevolutionsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


--HISTORY
ALTER TABLE [sal].[Devolutions]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[Devolutions]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevolutions))   
GO

CREATE NONCLUSTERED INDEX IX_salDevolutions_ID_PERIOD_COLUMNS   
   ON his.salDevolutions (ValidFrom, ValidTo, DocID);   
GO

ALTER TABLE [sal].[DevolutionsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[DevolutionsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salDevolutionsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_salDevolutionsDetail_ID_PERIOD_COLUMNS   
   ON his.salDevolutionsDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, SerialID);   
GO

