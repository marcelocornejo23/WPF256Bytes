IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdDevolutions]'))
	Drop Trigger [pur].[fdDevolutions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuDevolutions]'))
	Drop Trigger [pur].[fuDevolutions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiDevolutionsDetail]'))
	Drop Trigger [pur].[fiDevolutionsDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdDevolutionsDetail]'))
	Drop Trigger [pur].[fdDevolutionsDetail]
GO

Create Trigger [pur].[fdDevolutions] On [pur].[Devolutions] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[DevolutionsDetail] Where DocID In 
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

Create Trigger [pur].[fuDevolutions] On [pur].[Devolutions] For Update As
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

Create Trigger [pur].[fiDevolutionsDetail] On [pur].[DevolutionsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,DocTyp,DocTypID,UpdDate,Quantity,SNTInf)
			Select a.DocTyp,i.DocID,a.StockID,i.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.DocTyp,i.DocID,a.CreDate,i.Quantity*-1,i.SNTInf
				From Inserted i
				Left Outer Join [pur].[Devolutions] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,i.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.DocTyp,i.DocID,a.CreDate,c.UnitItem*-1,i.SNTInf
				From Inserted i
				Left Outer Join [pur].[Devolutions] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [pur].[DevOrdersCancel] 
			(OrdID,Doc,DocID,ProductID,BatchID,SerialID,StockID,Quantity)
			Select i.OrdID,'DC',i.DocID,i.ProductID,i.BatchID,i.SerialID,i.StockID,i.Quantity
				From Inserted i
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fdDevolutionsDetail] On [pur].[DevolutionsDetail] For Delete As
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

