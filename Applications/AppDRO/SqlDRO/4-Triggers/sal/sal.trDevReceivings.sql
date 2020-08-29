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

Create Trigger [sal].[fdDevReceivings] On [sal].[DevReceivings] For Delete As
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
		-- productos trazados que deben ser transmitidos por el proveedor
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
			Select a.DocTyp,i.DocID,a.StockID,@WRetRdvID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.QtyRdv	From Inserted i 
				Left Outer Join [sal].[DevReceivings] a On i.DocID=a.DocID
				Where i.QtyRdv>0
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,UpdDate,Quantity,DocTyp,DocTypID,SNTInf)
			Select a.DocTyp,i.DocID,a.StockID,@WRetSnvID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.QtySnv,a.DocTyp,i.DocID,SNTInf=1
				From Inserted i 
				Left Outer Join [sal].[DevReceivings] a On i.DocID=a.DocID
				Where i.QtySnv>0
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

