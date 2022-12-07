Create Or Alter Trigger [sal].[fdDevReceivings] On [sal].[DevReceivings] For Delete As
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

Create Or Alter Trigger [sal].[fuDevReceivings] On [sal].[DevReceivings] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='ID' and DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
				Delete From [sal].[DevOrdersCancel] 
					From [sal].[DevOrdersCancel] y,
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A') z
					Where y.Doc='ID' and y.DocID=z.DocID 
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

Create Or Alter Trigger [sal].[fiDevReceivingsDetail] On [sal].[DevReceivingsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,UpdDate,Quantity,SNTInf,DocTyp,DocTypID)
			Select a.DocTyp,i.DocID,a.StockID,a.WarehID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,sum(i.Quantity),i.SNTInf,a.DocTyp,i.DocID 
				From Inserted i 
				Left Outer Join [sal].[DevReceivings] a On i.DocID=a.DocID
				Group By a.DocTyp,i.DocID,a.StockID,a.WarehID,i.ProductID,i.BatchID,i.SerialID,
					i.SntInf,a.CreDate
		Insert Into [sal].[DevOrdersCancel] 
			(OrdID,Doc,DocID,ProductID,BatchID,SerialID,Quantity)
			Select i.OrdID,a.DocTyp,i.DocID,i.ProductID,i.BatchID,i.SerialID,i.Quantity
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

Create Or Alter Trigger [sal].[fdDevReceivingsDetail] On [sal].[DevReceivingsDetail] For Delete As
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
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d
				Group By d.DocID,d.ProductID,d.BatchID,d.SerialID) z
			Where y.Doc='ID' and y.DocID=z.DocID 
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
