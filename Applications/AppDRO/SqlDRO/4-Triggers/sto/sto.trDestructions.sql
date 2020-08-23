IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdDestructions]'))
	Drop Trigger [sto].[fdDestructions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuDestructions]'))
	Drop Trigger [sto].[fuDestructions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiDestructionsDetail]'))
	Drop Trigger [sto].[fiDestructionsDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdDestructionsDetail]'))
	Drop Trigger [sto].[fdDestructionsDetail]
GO

Create Trigger [sto].[fdDestructions] On [sto].[Destructions] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[DestructionsDetail] Where DocID In 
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

Create Trigger [sto].[fuDestructions] On [sto].[Destructions] For Update As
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

Create Trigger [sto].[fiDestructionsDetail] On [sto].[DestructionsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity,SNTInf)
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.Quantity*-1,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Destructions] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Destructions] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Update [sto].[DesOrdersDetail]
			Set QtyDes=y.QtyDes+z.Quantity
			From [sto].[DesOrdersDetail] y,
			(Select OrdID,ProductID,BatchID,StockID,WarehID,SerialID,Quantity
				From Inserted) z
			Where y.DocID=z.OrdID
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

Create Trigger [sto].[fdDestructionsDetail] On [sto].[DestructionsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.StockID,d.WarehID,d.SerialID
				From Deleted d) z
			Where y.Doc='DE' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.StockID=z.StockID
				and y.WarehID=z.WarehID
				and y.SerialID=z.SerialID
		Update [sto].[DesOrdersDetail]
			Set QtyDes=y.QtyDes-z.Quantity
			From [sto].[DesOrdersDetail] y,
			(Select OrdID,ProductID,BatchID,StockID,WarehID,SerialID,Quantity
				From Deleted) z
			Where y.DocID=z.OrdID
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

