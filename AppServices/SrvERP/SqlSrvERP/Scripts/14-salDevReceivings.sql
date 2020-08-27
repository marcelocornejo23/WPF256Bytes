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
		DROP TABLE  [sal].[DevReceivingsDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DevReceivings' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[DevReceivings] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[DevReceivings]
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


CREATE TABLE [sal].[DevReceivingsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[WarehID] [sto].[WarehID] NOT NULL,
	[QtyIng] [int] NOT NULL,
	[QtyRdv] [int] NOT NULL,
	[QtySnv] [int] NOT NULL,
	[QtyDev] [int] NOT NULL,
	[SerialPD] [pro].[SerialID] NOT NULL,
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

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevReceivings]'))
	Drop Trigger [sal].[fdDevReceivings]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuDevReceivings]'))
	Drop Trigger [sal].[fuDevReceivings]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiDevReceivingsDetail]'))
	Drop Trigger [sal].[fiDevReceivingsDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevReceivingsDetail]'))
	Drop Trigger [sal].[fdDevReceivingsDetail]
GO

Create Trigger [sal].[idDevReceivings] On [sal].[DevReceivings] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[DevReceivingsDetail] Where DocID In 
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

Create Trigger [sal].[fuDevReceivings] On [sal].[DevReceivings] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='ID' and DocID In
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

Create Trigger [sal].[fiDevReceivingsDetail] On [sal].[DevReceivingsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		-- productos no trazados que van directamente al deposito de devolucion para su control
		Declare @WRetDevID int=(Select WarehID From [sto].[Warehouses] Where ColName='WRetDev')
		-- productos trazados que deben ser transmitidos por el proveedo
		Declare @WRetSnvID int=(Select WarehID From [sto].[Warehouses] Where ColName='WRetSnv')
		-- prodictos rechazados que posteriormente se devolveran al cliente
		Declare @WRetRdvID int=(Select WarehID From [sto].[Warehouses] Where ColName='WRetRdv')
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,@WRetDevID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.QtyDev	From Inserted i 
				Left Outer Join [sal].[DevReceivings] a On i.DocID=a.DocID
				Where i.QtyDev>0
			Union
			Select a.DocTyp,i.DocID,a.StockID,@WRetSnvID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.QtySnv	From Inserted i 
				Left Outer Join [sal].[DevReceivings] a On i.DocID=a.DocID
				Where i.QtySnv>0
			Union
			Select a.DocTyp,i.DocID,a.StockID,@WRetRdvID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.QtyRdv	From Inserted i 
				Left Outer Join [sal].[DevReceivings] a On i.DocID=a.DocID
				Where i.QtyRdv>0
		Insert Into [sal].[DevOrdersCancel] 
			(OrdID,Doc,DocID,ProductID,BatchID,SerialID,QtyRdv,QtySnv,QtyDev)
			Select a.OrdID,a.DocTyp,i.DocID,i.ProductID,i.BatchID,i.SerialPD,
				i.QtyRdv,i.QtySnv,i.QtyDev
				From Inserted i
				Left Outer Join [sal].[DevReceivings] a On i.DocID=a.DocID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sal].[fdDevReceivingsDetail] On [sal].[DevReceivingsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d) z
			Where y.Doc='ID' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialID
		Delete From [sal].[DevOrdersCancel] 
			From [sal].[DevOrdersCancel] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialPD
				From Deleted d
				Group By d.DocID,d.ProductID,d.BatchID,d.SerialPD) z
			Where y.Doc='ID' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialPD
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO


