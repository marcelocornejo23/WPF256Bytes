IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdOrders]'))
	Drop Trigger [pur].[fdOrders]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuOrders]'))
	Drop Trigger [pur].[fuOrders]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiOrdersDetail]'))
	Drop Trigger [pur].[fiOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdOrdersDetail]'))
	Drop Trigger [pur].[fdOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuOrdersDetail]'))
	Drop Trigger [pur].[fuOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiOrdersCancel]'))
	Drop Trigger [pur].[fiOrdersCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdOrdersCancel]'))
	Drop Trigger [pur].[fdOrdersCancel]	
GO

Create Trigger [pur].[fdOrders] On [pur].[Orders] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductStock] 
			Set QtyPOrd=y.QtyPOrd-z.QtyPOrd
			From [sto].[ProductStock]  y,
			(Select d.StockID,p.ProductID,QtyPOrd=p.QtySeg+p.QtyRep-p.IngSeg-p.IngRep
				From Deleted d
				Left Outer Join [pur].[OrdersDetail] p On d.DocID=p.DocID
				Where d.StdID<>'A') z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID
		Delete From [pur].[OrdersDetail] Where DocID In 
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

Create Trigger [pur].[fuOrders] On [pur].[Orders] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Update [sto].[ProductStock]
					Set QtyPOrd=QtyPOrd-(x.QtySeg+x.QtyRep-x.IngSeg-x.IngRep)
					From [sto].[ProductStock] p,[pur].[OrdersDetail] x
					Left Outer Join Inserted i On x.DocID=i.DocID
					Left Outer Join Deleted d On x.DocID=d.DocID
					Where p.StockID=i.StockID and p.ProductID=x.ProductID
						and i.StdID='A' and d.StdID<>'A'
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

Create Trigger [pur].[fiOrdersDetail] On [pur].[OrdersDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductStock] 
			Set QtyPOrd=QtyPOrd+(i.QtySeg+i.QtyRep-i.IngSeg-i.IngRep)
			From [sto].[ProductStock] p,Inserted i
			Left Outer Join [pur].[Orders] o On i.DocID=o.DocID
			Where p.StockID=o.StockID and p.ProductID=i.ProductID
		Insert Into [sto].[ProductStock]
			(StockID,ProductID,QtyPOrd)
			Select o.StockID,i.ProductID,i.QtySeg+i.QtyRep-i.IngSeg-i.IngRep
				From Inserted i 
				Left Outer Join [pur].[Orders] o On i.DocID=o.DocID
				Left Outer Join [sto].[ProductStock] p On 
					o.StockID=p.StockID and i.ProductID=p.ProductID
				Where p.ProductID is null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdOrdersDetail] On [pur].[OrdersDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductStock] 
			Set QtyPOrd=QtyPOrd-+(d.QtySeg+d.QtyRep-d.IngSeg-d.IngRep)
			From [sto].[ProductStock] p,Deleted d
			Left Outer Join [pur].[Orders] o On d.DocID=o.DocID
			Where p.StockID=o.StockID and p.ProductID=d.ProductID
				and o.StdID<>'A'
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fuOrdersDetail] On [pur].[OrdersDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(IngSeg) Or Update(IngRep)
			Begin
				Update [sto].[ProductStock] 
					Set QtyPOrd=QtyPOrd-(i.QtySeg+i.QtyRep-i.IngSeg-i.IngRep)
					From [sto].[ProductStock] p,Inserted i
					Left Outer Join [pur].[Orders] o On i.DocID=o.DocID
					Where p.StockID=o.StockID and p.ProductID=i.ProductID
						and o.StdID is not null and o.StdID<>'A'
				Update [pur].[Orders] 
					Set StdID=z.StdID
					From [pur].[Orders] y,
					(Select DocID,StdID=case when sum(QtySeg+QtyRep)>sum(IngSeg+IngRep) then ' ' else 'X' end
						From [pur].[OrdersDetail] 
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

Create Trigger [pur].[fiOrdersCancel] On [pur].[OrdersCancel] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[OrdersDetail]
			Set IngSeg=y.IngSeg+z.IngSeg,IngRep=y.IngRep+z.IngRep
			From [pur].[OrdersDetail] y,Inserted z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdOrdersCancel] On [pur].[OrdersCancel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[OrdersDetail]
			Set IngSeg=y.IngSeg-z.IngSeg,IngRep=y.IngRep-z.IngRep
			From [pur].[OrdersDetail] y,Deleted z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO