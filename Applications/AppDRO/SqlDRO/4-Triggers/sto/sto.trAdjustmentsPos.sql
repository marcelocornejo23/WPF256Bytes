IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdAdjustmentsPos]'))
	Drop Trigger [sto].[fdAdjustmentsPos]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuAdjustmentsPos]'))
	Drop Trigger [sto].[fuAdjustmentsPos]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiAdjustmentsPosDetail]'))
	Drop Trigger [sto].[fiAdjustmentsPosDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdAdjustmentsPosDetail]'))
	Drop Trigger [sto].[fdAdjustmentsPosDetail]
GO

Create Trigger [sto].[fdAdjustmentsPos] On [sto].[AdjustmentsPos] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[AdjustmentsPosDetail] 
			Where DocID In (Select DocID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuAdjustmentsPos] On [sto].[AdjustmentsPos] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='AP' and DocID In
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

Create Trigger [sto].[fiAdjustmentsPosDetail] On [sto].[AdjustmentsPosDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.Quantity*-1
				From Inserted i
				Left Outer Join [sto].[AdjustmentsPos] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1
				From Inserted i
				Left Outer Join [sto].[AdjustmentsPos] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,i.StockID,a.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,DateAdd(s,1,a.CreDate),i.Quantity
				From Inserted i
				Left Outer Join [sto].[AdjustmentsPos] a On i.DocID=a.DocID
				Left Outer Join [sto].[AdjustmentsNegDetail] b On
					i.ProductID=b.ProductID 
					and i.BatchID=b.BatchID
					and i.SerialID=b.SerialID
					and i.Quantity<=b.QtyNeg-b.QtyPos
		Insert Into [sto].[AdjustmentsNegCancel] 
			(OrdID,Doc,DocID,PackID,ProductID,BatchID,StockID,SerialID,Quantity)
			Select a.DocID,'AP',i.DocID,i.PackID,i.ProductID,i.BatchID,i.StockID,i.SerialID,i.Quantity
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNegDetail] a On i.PackID=a.PackID
					and i.ProductID=a.ProductID 
					and i.PackID=a.PackID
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

Create Trigger [sto].[fdAdjustmentsPosDetail] On [sto].[AdjustmentsPosDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.StockID,d.WarehID,d.SerialID
				From Deleted d) z
			Where y.Doc='AP' and y.DocID=z.DocID 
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
			Where y.Doc='AP' and y.DocID=z.DocID 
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

