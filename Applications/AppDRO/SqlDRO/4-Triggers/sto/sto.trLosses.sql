IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdLosses]'))
	Drop Trigger [sto].[fdLosses]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuLosses]'))
	Drop Trigger [sto].[fuLosses]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiLossesDetail]'))
	Drop Trigger [sto].[fiLossesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdLossesDetail]'))
	Drop Trigger [sto].[fdLossesDetail]
GO

Create Trigger [sto].[fdLosses] On [sto].[Losses] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[LossesDetail] Where DocID In 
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

Create Trigger [sto].[fuLosses] On [sto].[Losses] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='PE' and DocID In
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

Create Trigger [sto].[fiLossesDetail] On [sto].[LossesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,DocTyp,DocTypID,UpdDate,Quantity,SNTInf)
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.DocTyp,i.DocID,a.CreDate,i.Quantity*-1,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Losses] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.DocTyp,i.DocID,a.CreDate,c.UnitItem*-1,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Losses] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [sto].[AdjustmentsNegCancel] 
			(OrdID,Doc,DocID,PackID,ProductID,BatchID,StockID,SerialID,Quantity)
			Select a.DocID,'PE',i.DocID,i.PackID,i.ProductID,i.BatchID,i.StockID,i.SerialID,i.Quantity
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNegDetail] a On i.PackID=a.PackID
					and i.ProductID=a.ProductID 
					and i.BatchID=a.BatchID
					and i.StockID=a.StockID
					and i.SerialID=a.SerialID
					and i.Quantity<=a.QtyNeg-a.QtyPos
				Where a.DocID Is Not Null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdLossesDetail] On [sto].[LossesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.StockID,d.WarehID,d.SerialID
				From Deleted d) z
			Where y.Doc='PE' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.StockID=z.StockID
				and y.WarehID=z.WarehID
				and y.SerialID=z.SerialID
		Delete From [sto].[AdjustmentsNegCancel] 
			From [sto].[AdjustmentsNegCancel] y,
			(Select	d.DocID,d.PackID,d.ProductID,d.BatchID,d.StockID,d.SerialID
				From Deleted d
				Group By d.DocID,d.PackID,d.ProductID,d.BatchID,d.StockID,d.SerialID) z
			Where y.Doc='PE' and y.DocID=z.DocID 
				and y.PackID=z.PackID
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

