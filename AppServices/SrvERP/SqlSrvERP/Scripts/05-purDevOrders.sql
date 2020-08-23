IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDevOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDevOrders]'))
	DROP INDEX [IX_purDevOrders_ID_PERIOD_COLUMNS] ON [his].[purDevOrders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDevOrdersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDevOrdersDetail]'))
	DROP INDEX [IX_purDevOrdersDetail_ID_PERIOD_COLUMNS] ON [his].[purDevOrdersDetail]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purDevOrdersCancel_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purDevOrdersCancel]'))
	DROP INDEX [IX_purDevOrdersCancel_ID_PERIOD_COLUMNS] ON [his].[purDevOrdersCancel]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersCancel' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DevOrdersCancel] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[DevOrdersCancel]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrdersDetail' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DevOrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[DevOrdersDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevOrders' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[DevOrders] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[DevOrders]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevOrdersCancel' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevOrdersCancel]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevOrdersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purDevOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purDevOrders]
GO

CREATE TABLE [pur].[DevOrders](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('OD'),
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL default(11),
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[DOrdTypeID] [pur].[DOrdTypeID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
	[Priority] [tinyint] NOT NULL,
	[IngDoc] [gen].[Doc] NOT NULL,
	[IngID] [gen].[DocID] NOT NULL,	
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
 CONSTRAINT [PK_pur.DevOrders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.DevOrders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[DevOrders] ADD CONSTRAINT [DF_DevOrders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[DevOrders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[DevOrders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDevOrders))   
GO

CREATE NONCLUSTERED INDEX IX_purDevOrders_ID_PERIOD_COLUMNS   
   ON his.purDevOrders (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [pur].[DevOrdersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[QtyDev] [int] NOT NULL,
	[QtyDes] [int] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.DevOrdersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [WarehID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.DevOrdersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[DevOrdersDetail] ADD CONSTRAINT [DF_DevOrdersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[DevOrdersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[DevOrdersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDevOrdersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_purDevOrdersDetail_ID_PERIOD_COLUMNS   
   ON his.purDevOrdersDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, StockID, WarehID, SerialID);   
GO

CREATE TABLE [pur].[DevOrdersCancel](
	[OrdID] [gen].[DocID] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pur.DevOrdersCancel] PRIMARY KEY CLUSTERED 
	([OrdID] ASC, [Doc] ASC, [DocID] ASC, [ProductID] ASC, [BatchID] ASC, [StockID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pur.DevOrdersCancel] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [pur].[DevOrdersCancel] ADD CONSTRAINT [DF_DevOrdersCancel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [pur].[DevOrdersCancel]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[DevOrdersCancel]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purDevOrdersCancel))   
GO

CREATE NONCLUSTERED INDEX IX_purDevOrdersCancel_ID_PERIOD_COLUMNS   
   ON his.purDevOrdersCancel (ValidFrom, ValidTo, OrdID, Doc, DocID, ProductID, BatchID, StockID, SerialID);   
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiDevOrdersCancel]'))
	Drop Trigger [pur].[fiDevOrdersCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdDevOrdersCancel]'))
	Drop Trigger [pur].[fdDevOrdersCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdDevOrders]'))
	Drop Trigger [pur].[fdDevOrders]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuDevOrders]'))
	Drop Trigger [pur].[fuDevOrders]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiDevOrdersDetail]'))
	Drop Trigger [pur].[fiDevOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdDevOrdersDetail]'))
	Drop Trigger [pur].[fdDevOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuDevOrdersDetail]'))
	Drop Trigger [pur].[fuDevOrdersDetail]
GO

Create Trigger [pur].[fdDevOrders] On [pur].[DevOrders] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[DevOrdersDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[DevOrdersCancel] Where DocID In 
			(Select docid From Deleted)
		Delete From [sto].[Transactions] Where Doc='OD' and DocID In
			(Select docid From Deleted)	
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fuDevOrders] On [pur].[DevOrders] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='OD' and DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fiDevOrdersDetail] On [pur].[DevOrdersDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,i.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.QtyDev*-1
				From Inserted i
				Left Outer Join [pur].[DevOrders] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,i.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1
				From Inserted i
				Left Outer Join [pur].[DevOrders] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,a.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,DateAdd(s,1,a.CreDate),i.QtyDev
				From Inserted i
				Left Outer Join [pur].[DevOrders] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,a.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem
				From Inserted i
				Left Outer Join [pur].[DevOrders] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fdDevOrdersDetail] On [pur].[DevOrdersDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete y From [sto].[Transactions] y,
			(Select	Doc=b.DocTyp,a.DocID,a.ProductID,a.BatchID,
				a.WarehID,a.SerialID,WareDID=b.WarehID
				From Deleted a
				Left Outer Join [pur].[DevOrders] b On a.DocID=b.DocID) z
			Where y.Doc=z.Doc
				and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and (y.WarehID=z.WarehID or y.WarehID=z.WareDID)
				and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fuDevOrdersDetail] On [pur].[DevOrdersDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyDev)
			Begin
				Update [pur].[DevOrders] 
					Set StdID=z.StdID
					From [pur].[DevOrders] y,
					(Select DocID,StdID=case when sum(QtyDev)>sum(QtyDes) then ' ' else 'X' end
						From [pur].[DevOrdersDetail] 
						Where DocID In (Select DocID From Inserted Group By DocID)
						Group By DocID) z
					Where y.DocID=z.DocID and y.StdID<>'A'
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fiDevOrdersCancel] On [pur].[DevOrdersCancel] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[DevOrdersDetail]
			Set QtyDes=y.QtyDes+z.Quantity
			From [pur].[DevOrdersDetail] y,Inserted z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fdDevOrdersCancel] On [pur].[DevOrdersCancel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[DevOrdersDetail]
			Set QtyDes=y.QtyDes-z.Quantity
			From [pur].[DevOrdersDetail] y,Deleted z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
