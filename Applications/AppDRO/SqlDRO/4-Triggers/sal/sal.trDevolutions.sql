Create Or Alter Trigger [sal].[fdDevolutions] On [sal].[Devolutions] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[DevReceivingsDetail]
			Set StdID=''
			From [sal].[DevReceivingsDetail] y,
			(Select a.IngID,a.OrdID,i.PackID,i.ProductID,i.BatchID,i.SerialID
				From Deleted a
				Left Outer Join [sal].[DevolutionsDetail] i On i.DocID=a.DocID) z
			Where y.DocID=z.IngID and y.OrdID=z.OrdID
				and y.PackID=z.PackID and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID and y.SerialID=z.SerialID
		Delete From [sal].[DevolutionsDetail] Where DocID In 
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

Create Or Alter Trigger [sal].[fuDevolutions] On [sal].[Devolutions] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='DV' and DocID In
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

Create Or Alter Trigger [sal].[fiDevolutionsDetail] On [sal].[DevolutionsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[DevReceivingsDetail]
			Set StdID='X'
			From [sal].[DevReceivingsDetail] y,
			(Select a.IngID,a.OrdID,i.PackID,i.ProductID,i.BatchID,i.SerialID
				From Inserted i
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID) z
			Where y.DocID=z.IngID and y.OrdID=z.OrdID
				and y.PackID=z.PackID and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID and y.SerialID=z.SerialID
		Declare @WRetDevID int=(Select WarehID From [sto].[Warehouses] Where ColName='WRetDev')	--DEV.VTAS
		Declare @WStoManID int=(Select WarehID From [sto].[Warehouses] Where ColName='WStoMan')	--DISTRIBUCION
		Declare @WStoRevID int=(Select WarehID From [sto].[Warehouses] Where ColName='WStoRev')	--REVISION
		Declare @WStoDesID int=(Select WarehID From [sto].[Warehouses] Where ColName='WRetDes')	--DESTRUCCION
		Declare @WRetRdvID int=(Select WarehID From [sto].[Warehouses] Where ColName='WRetRdv')	--DEV.VTAS RECHAZADOS
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,@WRetDevID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,(i.QtyDis+i.QtyRev+i.QtyDes+i.QtyRdv)*-1 From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,@WStoManID,i.ProductID,i.BatchID,i.SerialID,
				DateAdd(s,1,a.CreDate),i.QtyDis From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyDis>0
			Union
			Select a.DocTyp,i.DocID,a.StockID,@WStoRevID,i.ProductID,i.BatchID,i.SerialID,
				DateAdd(s,1,a.CreDate),i.QtyRev	From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyRev>0
			Union
			Select a.DocTyp,i.DocID,a.StockID,@WStoDesID,i.ProductID,i.BatchID,i.SerialID,
				DateAdd(s,1,a.CreDate),i.QtyDes	From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyDes>0
			Union
			Select a.DocTyp,i.DocID,a.StockID,@WRetRdvID,i.ProductID,i.BatchID,i.SerialID,
				DateAdd(s,1,a.CreDate),i.QtyRdv	From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyRdv>0
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [sal].[fdDevolutionsDetail] On [sal].[DevolutionsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[DevReceivingsDetail]
			Set StdID=''
			From [sal].[DevReceivingsDetail] y,
			(Select a.IngID,a.OrdID,i.PackID,i.ProductID,i.BatchID,i.SerialID
				From Deleted i
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID) z
			Where y.DocID=z.IngID and y.OrdID=z.OrdID
				and y.PackID=z.PackID and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID and y.SerialID=z.SerialID
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d) z
			Where y.Doc='DV' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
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

