Create Or Alter Trigger [sto].[fdDestructions] On [sto].[Destructions] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[DestructionsDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [sto].[WorkOrdersDes] Where WorkID In 
			(Select a.WorkID 
				From [sto].[WorkOrdersDes] a
				Left Outer Join [sto].[Destructions] b On a.WorkID=b.WorkID
				Where a.WorkID In (Select WorkID From Deleted)
				Group By a.WorkID 
				Having Count(b.DocID)=0)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [sto].[fuDestructions] On [sto].[Destructions] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='DE' and DocID In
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

Create Or Alter Trigger [sto].[fiDestructionsDetail] On [sto].[DestructionsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,DocTyp,DocTypID,UpdDate,SNTInf,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,i.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.DocTyp,i.DocID,a.CreDate,i.SNTInf,sum(i.Quantity*-1)
				From Inserted i
				Left Outer Join [sto].[Destructions] a On i.DocID=a.DocID
				Where i.PackID=0
				Group By a.DocTyp,i.DocID,a.StockID,i.WarehID,i.ProductID,i.BatchID,
					i.SerialID,i.PackID,a.DocTyp,i.DocID,a.CreDate,i.SNTInf
			Union
			Select a.DocTyp,i.DocID,a.StockID,i.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.DocTyp,i.DocID,a.CreDate,i.SNTInf,c.UnitItem*-1
				From Inserted i
				Left Outer Join [sto].[Destructions] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Update [sto].[DesOrdersDetail]
			Set QtyDes=y.QtyDes+z.Quantity
			From [sto].[DesOrdersDetail] y,
			(Select i.OrdID,i.ProductID,i.BatchID,a.StockID,i.WarehID,i.SerialID,Quantity
				From Inserted i
				Left Outer Join [sto].[Destructions] a On i.DocID=a.DocID) z
			Where y.DocID=z.OrdID
				and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID
				and y.StockID=z.StockID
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

Create Or Alter Trigger [sto].[fdDestructionsDetail] On [sto].[DestructionsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.WarehID,d.SerialID
				From Deleted d) z
			Where y.Doc='DE' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.WarehID=z.WarehID
				and y.SerialID=z.SerialID
		Update [sto].[DesOrdersDetail]
			Set QtyDes=y.QtyDes-z.Quantity
			From [sto].[DesOrdersDetail] y,
			(Select OrdID,ProductID,BatchID,WarehID,SerialID,Quantity
				From Deleted) z
			Where y.DocID=z.OrdID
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

