IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pro].[fiProdSerials]'))
	Drop Trigger [pro].[fiProdSerials]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pro].[fuProdSerials]'))
	Drop Trigger [pro].[fuProdSerials]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pro].[fdProdSerials]'))
	Drop Trigger [pro].[fdProdSerials]
GO

Create Trigger [pro].[fiProdSerials] On [pro].[ProdSerials] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WareHID tinyint=3 -- SERIALIZACION
		Insert Into [sto].[SerOrders]
			(StockID,DocDate,ProductID,BatchID,Ing,IngID,CreDate,CreUser)
			Select x.StockID,x.CreDate,x.ProductID,x.BatchID,x.Doc,x.IngID,x.CreDate,x.CreUser
				From 
				(Select a.Doc,a.IngID,a.StockID,a.ProductID,a.BatchID,a.CreDate,a.CreUser,
					Row_Number() Over (partition by a.Doc,a.IngID,a.StockID,a.ProductID,a.BatchID order by a.CreDate) RowNum
					From Inserted a) x
				Left Outer Join Inserted y On x.Doc=y.Doc and x.IngID=y.IngID and x.StockID=y.StockID
					and x.ProductID=y.ProductID and x.BatchID=y.BatchID
				Where x.RowNum=1
				Group By x.StockID,x.ProductID,x.BatchID,x.Doc,x.IngID,x.CreDate,x.CreUser
		Insert Into [sto].[Movements]
			(UpdDate,StockID,WareHID,ProductID,BatchID,SerialID,Doc,DocID,Ing,IngID,Quantity)
			Select x.CreDate,x.StockID,@WareHID,x.ProductID,x.BatchID,0,z.DocTyp,z.DocID,x.Doc,x.IngID,Sum(y.UnitItem)*-1
				From 
				(Select a.Doc,a.IngID,a.StockID,a.ProductID,a.BatchID,a.CreDate,
					Row_Number() Over (partition by a.Doc,a.IngID,a.StockID,a.ProductID,a.BatchID order by a.CreDate) RowNum
					From Inserted a) x
				Left Outer Join Inserted y On x.Doc=y.Doc and x.IngID=y.IngID and x.StockID=y.StockID
					and x.ProductID=y.ProductID and x.BatchID=y.BatchID
				Left Outer Join [sto].[SerOrders] z On z.Ing=y.Doc and z.IngID=y.IngID
					and z.ProductID=y.ProductID and z.BatchID=y.BatchID
				Where x.RowNum=1
				Group By x.CreDate,x.StockID,x.ProductID,x.BatchID,x.Doc,x.IngID,z.DocTyp,z.DocID
		Insert Into [sto].[Movements]
			(UpdDate,StockID,WareHID,ProductID,BatchID,SerialID,Doc,DocID,Ing,IngID,Quantity)
			Select DateAdd(s,1,i.CreDate),i.StockID,i.WareHID,i.ProductID,
				i.BatchID,SerialID,z.DocTyp,z.DocID,i.Doc,i.IngID,UnitItem
				From Inserted i
				Left Outer Join [sto].[SerOrders] z On z.Ing=i.Doc and z.IngID=i.IngID
					and z.ProductID=i.ProductID and z.BatchID=i.BatchID
		Update [sto].[InventoriesDetail] 
			Set QtySer=y.QtySer+z.QtySer
			From [sto].[InventoriesDetail] y,
			(Select a.IngID,b.StockID,a.ProductID,a.BatchID,QtySer=Sum(a.UnitItem)
				From Inserted a
				Left Outer Join [sto].[Inventories] b On a.IngID=b.DocID
				Where a.Doc='IN'
				Group By a.IngID,b.StockID,a.ProductID,a.BatchID) z
			Where y.DocID=z.IngID and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID
		Update [pur].[ReceivingsDetail] 
			Set QtySer=y.QtySer+z.QtySer
			From [pur].[ReceivingsDetail] y,
			(Select a.IngID,b.StockID,a.ProductID,a.BatchID,QtySer=Sum(a.UnitItem)
				From Inserted a
				Left Outer Join [pur].[Receivings] b On a.IngID=b.DocID
				Where a.Doc='IC'
				Group By a.IngID,b.StockID,a.ProductID,a.BatchID) z
			Where y.DocID=z.IngID and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pro].[fuProdSerials] On [pro].[ProdSerials] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(active) or Update(stockid) or UPDATE(WareHID)
			Update [pro].[ProdPacks]
				Set StockID=b.StockID,WareHID=b.WareHID,
					Active=b.Active
				From [pro].[ProdPacks] a,
				(Select PackID,StockID,WareHID,Active
					From Inserted 
					Where PackID<>0
					Group By PackID,StockID,WareHID,Active) b
				Where a.PackID=b.PackID	
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pro].[fdProdSerials] On [pro].[ProdSerials] For Delete
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[InventoriesDetail] 
			Set QtySer=y.QtySer-z.QtySer
			From [sto].[InventoriesDetail] y,
			(Select a.IngID,b.StockID,a.ProductID,a.BatchID,QtySer=Sum(a.UnitItem)
				From Deleted a
				Left Outer Join [sto].[Inventories] b On a.IngID=b.DocID
				Where a.Doc='IN'
				Group By a.IngID,b.StockID,a.ProductID,a.BatchID) z
			Where y.DocID=z.IngID and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID
		Update [pur].[ReceivingsDetail] 
			Set QtySer=y.QtySer-z.QtySer
			From [pur].[ReceivingsDetail] y,
			(Select a.IngID,b.StockID,a.ProductID,a.BatchID,QtySer=Sum(a.UnitItem)
				From Deleted a
				Left Outer Join [pur].[Receivings] b On a.IngID=b.DocID
				Where a.Doc='IC'
				Group By a.IngID,b.StockID,a.ProductID,a.BatchID) z
			Where y.DocID=z.IngID and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
