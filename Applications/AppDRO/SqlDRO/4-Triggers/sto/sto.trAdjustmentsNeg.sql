IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiAdjustmentsNegCancel]'))
	Drop Trigger [sto].[fiAdjustmentsNegCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdAdjustmentsNegCancel]'))
	Drop Trigger [sto].[fdAdjustmentsNegCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdAdjustmentsNeg]'))
	Drop Trigger [sto].[fdAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuAdjustmentsNeg]'))
	Drop Trigger [sto].[fuAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiAdjustmentsNegDetail]'))
	Drop Trigger [sto].[fiAdjustmentsNegDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdAdjustmentsNegDetail]'))
	Drop Trigger [sto].[fdAdjustmentsNegDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuAdjustmentsNegDetail]'))
	Drop Trigger [sto].[fuAdjustmentsNegDetail]
GO

Create Trigger [sto].[fdAdjustmentsNeg] On [sto].[AdjustmentsNeg] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[AdjustmentsNegCancel] 
			Where DocID In (Select DocID From Deleted)
		Delete From [sto].[AdjustmentsNegDetail] 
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

Create Trigger [sto].[fuAdjustmentsNeg] On [sto].[AdjustmentsNeg] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='AN' and DocID In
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

Create Trigger [sto].[fiAdjustmentsNegDetail] On [sto].[AdjustmentsNegDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.QtyNeg*-1
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNeg] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNeg] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,i.StockID,a.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,DateAdd(s,1,a.CreDate),i.QtyNeg
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNeg] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,i.StockID,a.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNeg] a On i.DocID=a.DocID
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

Create Trigger [sto].[fdAdjustmentsNegDetail] On [sto].[AdjustmentsNegDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	a.DocID,a.ProductID,a.BatchID,a.StockID,a.WarehID,a.SerialID
				From Deleted a) z
			Where y.Doc='AN' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.StockID=z.StockID
				and y.WarehID=z.WarehID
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

Create Trigger [sto].[fuAdjustmentsNegDetail] On [sto].[AdjustmentsNegDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyPos)
			Begin
				Update [sto].[AdjustmentsNeg] 
					Set StdID=z.StdID
					From [sto].[AdjustmentsNeg] y,
					(Select DocID,StdID=case when sum(QtyNeg)>sum(QtyPos) then ' ' else 'X' end
						From [sto].[AdjustmentsNegDetail] 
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

Create Trigger [sto].[fiAdjustmentsNegCancel] On [sto].[AdjustmentsNegCancel] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[AdjustmentsNegDetail]
			Set QtyPos=y.QtyPos+z.Quantity
			From [sto].[AdjustmentsNegDetail] y,Inserted z
			Where y.DocID=z.OrdID 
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

Create Trigger [sto].[fdAdjustmentsNegCancel] On [sto].[AdjustmentsNegCancel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[AdjustmentsNegDetail]
			Set QtyPos=y.QtyPos-z.Quantity
			From [sto].[AdjustmentsNegDetail] y,Deleted z
			Where y.DocID=z.OrdID 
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
