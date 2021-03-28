Create Or Alter Trigger [pur].[fdDevolutions] On [pur].[Devolutions] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[DevolutionsDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[WorkOrdersDev] Where WorkID In 
			(Select a.WorkID 
				From [pur].[WorkOrdersDev] a
				Left Outer Join [pur].[Devolutions] b On a.WorkID=b.WorkID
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

Create Or Alter Trigger [pur].[fuDevolutions] On [pur].[Devolutions] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='DC' and DocID In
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

Create Or Alter Trigger [pur].[fiDevolutionsDetail] On [pur].[DevolutionsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,DocTyp,DocTypID,UpdDate,SNTInf,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,i.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.DocTyp,i.DocID,a.CreDate,i.SNTInf,sum(i.Quantity*-1)
				From Inserted i
				Left Outer Join [pur].[Devolutions] a On i.DocID=a.DocID
				Where i.PackID=0
				Group By a.DocTyp,i.DocID,a.StockID,i.WarehID,i.ProductID,i.BatchID,
					i.SerialID,i.PackID,a.DocTyp,i.DocID,a.CreDate,i.SNTInf
			Union
			Select a.DocTyp,i.DocID,a.StockID,i.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.DocTyp,i.DocID,a.CreDate,i.SNTInf,c.UnitItem*-1
				From Inserted i
				Left Outer Join [pur].[Devolutions] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [pur].[DevOrdersCancel] 
			(OrdID,Doc,DocID,ProductID,BatchID,SerialID,StockID,Quantity)
			Select i.OrdID,'DC',i.DocID,i.ProductID,i.BatchID,i.SerialID,a.StockID,i.Quantity
				From Inserted i
				Left Outer Join [pur].[Devolutions] a On i.DocID=a.DocID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [pur].[fdDevolutionsDetail] On [pur].[DevolutionsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.WarehID,d.SerialID
				From Deleted d) z
			Where y.Doc='DC' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.WarehID=z.WarehID
				and y.SerialID=z.SerialID
		Delete From [pur].[DevOrdersCancel] 
			From [pur].[DevOrdersCancel] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d
				Group By d.DocID,d.ProductID,d.BatchID,d.SerialID) z
			Where y.Doc='DC' and y.DocID=z.DocID 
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

