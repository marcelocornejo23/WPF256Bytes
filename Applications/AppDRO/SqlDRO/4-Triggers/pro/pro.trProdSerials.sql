Create Or Alter Trigger [pro].[fiProdSerials] On [pro].[ProdSerials] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WStoConID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WStoCon') -- CONTROL DE INGRESOS
		Declare @WRetIngID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WRetIng') -- INGRESOS RETENIDOS
		Declare @WStoManID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WStoMan') -- DISTRIBUCION
		Declare @WStoSntID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WStoSnt') -- SNT PENDIENTE
		Update [sto].[IncomesControl]
			Set StdID='',UpdUser=z.CreUser,UpdDate=z.CreDate,
				QtyIng=z.QtyIng,QtyRet=z.QtyRet
			From [sto].[IncomesControl] y,
			(Select z.DocID,i.CreUser,i.CreDate,
				QtyIng=sum(case when i.WarehID=@WRetIngID then 0 else i.UnitItem end),
				QtyRet=sum(case when i.WarehID=@WRetIngID then i.UnitItem else 0 end)
				From Inserted i
				Left Outer Join [sto].[IncomesControl] z On i.Doc=z.Ing and i.IngID=z.IngID
					and i.ProductID=z.ProductID and i.BatchID=z.BatchID
					and i.CreUser=z.CreUser and i.CreDate=z.CreDate
				Where z.DocID Is Not Null
				Group By z.DocID,i.CreUser,i.CreDate) z
			Where y.DocID=z.DocID
		Insert Into [sto].[IncomesControl]
			(StockID,WarehID,DocDate,ProductID,BatchID,Ing,IngID,Serialized,QtyIng,QtyRet,CreDate,CreUser)
			Select i.StockID,WarehID=case when y.SntInf=1 then @WStoSntID else @WStoManID end,
				i.CreDate,i.ProductID,i.BatchID,i.Doc,i.IngID,Serialized=1,
				QtyIng=sum(case when i.WarehID=@WRetIngID then 0 else i.UnitItem end),
				QtyRet=sum(case when i.WarehID=@WRetIngID then i.UnitItem else 0 end),
				i.CreDate,i.CreUser
				From Inserted i
				Left Outer Join [sto].[IncomesControl] z On i.Doc=z.Ing and i.IngID=z.IngID
					and i.ProductID=z.ProductID and i.BatchID=z.BatchID
					and i.CreUser=z.CreUser and i.CreDate=z.CreDate
				Left Outer Join [pro].[Products] y On z.ProductID=y.ProductID 
				Where z.DocID Is Null
				Group By i.StockID,y.SntInf,i.ProductID,i.BatchID,i.Doc,i.IngID,i.CreDate,i.CreUser

		Update [sto].[Transactions]	
			Set Quantity=y.Quantity-z.Quantity
			From [sto].[Transactions] y,
			(Select Doc=z.DocTyp,z.DocID,Quantity=Sum(i.UnitItem)
				From Inserted i
				Left Outer Join [sto].[IncomesControl] z On i.Doc=z.Ing and i.IngID=z.IngID
					and i.ProductID=z.ProductID and i.BatchID=z.BatchID
					and i.CreUser=z.CreUser and i.CreDate=z.CreDate
				Group By z.DocTyp,z.DocID) z
			Where y.Doc=z.Doc and y.DocID=z.DocID
		Insert Into [sto].[Transactions]
			(UpdDate,StockID,WarehID,ProductID,BatchID,SerialID,Doc,DocID,DocTyp,DocTypID,Quantity)
			Select i.CreDate,z.StockID,@WStoConID,i.ProductID,i.BatchID,SerialID=0,
				z.DocTyp,z.DocID,i.Doc,i.IngID,Sum(i.UnitItem)*-1
				From Inserted i
				Left Outer Join [sto].[IncomesControl] z On i.Doc=z.Ing and i.IngID=z.IngID
					and i.ProductID=z.ProductID and i.BatchID=z.BatchID
					and i.CreUser=z.CreUser and i.CreDate=z.CreDate
				Left Outer Join [sto].[Transactions] x On z.DocTyp=x.Doc 
					and z.DocID=x.DocID and x.SerialID=0
				Where x.DocID Is Null
				Group By i.CreDate,z.StockID,i.ProductID,i.BatchID,z.DocTyp,z.DocID,i.Doc,i.IngID
		Insert Into [sto].[Transactions]
			(UpdDate,StockID,WarehID,ProductID,BatchID,SerialID,Doc,DocID,DocTyp,DocTypID,Quantity,SNTInf)
			Select DateAdd(s,1,i.CreDate),i.StockID,i.WarehID,i.ProductID,
				i.BatchID,SerialID,z.DocTyp,z.DocID,i.Doc,i.IngID,UnitItem,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[IncomesControl] z On z.Ing=i.Doc and z.IngID=i.IngID
					and z.ProductID=i.ProductID and z.BatchID=i.BatchID
					and z.CreUser=i.CreUser and z.CreDate=i.CreDate

		Update [pur].[ReceivingsDetail] 
			Set QtyIng=y.QtyIng+z.QtyIng,QtyRet=y.QtyRet+z.QtyRet
			From [pur].[ReceivingsDetail] y,
			(Select a.IngID,a.ProductID,a.BatchID,
				QtyIng=Sum(case when a.WarehID=@WRetIngID then 0 else a.UnitItem end),
				QtyRet=Sum(case when a.WarehID=@WRetIngID then a.UnitItem else 0 end)
				From Inserted a
				Where a.Doc='IC'
				Group By a.IngID,a.ProductID,a.BatchID) z
			Where y.DocID=z.IngID and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID		
		Update [sto].[InventoriesDetail] 
			Set QtyIng=y.QtyIng+z.QtyIng,QtyRet=y.QtyRet+z.QtyRet
			From [sto].[InventoriesDetail] y,
			(Select a.IngID,a.ProductID,a.BatchID,
				QtyIng=Sum(case when a.WarehID=@WRetIngID then 0 else a.UnitItem end),
				QtyRet=Sum(case when a.WarehID=@WRetIngID then a.UnitItem else 0 end)
				From Inserted a
				Where a.Doc='IN'
				Group By a.IngID,a.ProductID,a.BatchID) z
			Where y.DocID=z.IngID and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID

		Update [pur].[ReceivingsDetail] 
			Set Controlled=1,ConUser=z.CreUser,ConDate=z.CreDate
			From [pur].[ReceivingsDetail] y,
			(Select a.IngID,a.ProductID,a.BatchID,a.CreUser,a.CreDate
				From Inserted a
				Left Outer Join [pur].[ReceivingsDetail] b On a.IngID=b.DocID
					and a.ProductID=b.ProductID and a.BatchID=b.BatchID
				Where a.Doc='IC' and b.QtyRem=b.QtyIng and b.QtyRet=0
				Group By a.IngID,a.ProductID,a.BatchID,a.CreUser,a.CreDate) z
			Where y.DocID=z.IngID and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID		
		Update [sto].[InventoriesDetail] 
			Set Controlled=1,ConUser=z.CreUser,ConDate=z.CreDate
			From [sto].[InventoriesDetail] y,
			(Select a.IngID,a.ProductID,a.BatchID,a.CreUser,a.CreDate
				From Inserted a
				Left Outer Join [sto].[InventoriesDetail] b On a.IngID=b.DocID
					and a.ProductID=b.ProductID and a.BatchID=b.BatchID
				Where a.Doc='IN' and b.QtyInv=b.QtyIng and b.QtyRet=0
				Group By a.IngID,a.ProductID,a.BatchID,a.CreUser,a.CreDate) z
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

Create Or Alter Trigger [pro].[fdProdSerials] On [pro].[ProdSerials] For Delete
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WRetIngID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WRetIng') -- INGRESOS RETENIDOS
		--FALTA CONTROLAR QUE NO SE ELIMINEN SERIES CON MOVIMIENTOS POSTERIORES AL SERIALZADO
		Delete From [sto].[Transactions]
			Where SerialID In (Select SerialID From Deleted)
		--elimina movimiento de CI que ya no tengan series
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select Doc=z.DocTyp,z.DocID
				From Deleted d
				Left Outer Join [sto].[IncomesControl] z On d.Doc=z.Ing and d.IngID=z.IngID
					and d.ProductID=z.ProductID and d.BatchID=z.BatchID
					and d.CreUser=z.CreUser and d.CreDate=z.CreDate
				Left Outer Join [sto].[Transactions] x On z.DocTyp=x.Doc 
					and z.DocID=x.DocID and x.SerialID=0
				Group By z.DocTyp,z.DocID,x.Quantity
				Having sum(d.UnitItem)*-1=x.Quantity) z
			Where y.Doc=z.Doc and y.DocID=z.DocID and y.SerialID=0
		--descuenta unidades del movimiento de OS que siguen teniendo series
		Update [sto].[Transactions]
			Set Quantity=y.Quantity+z.Quantity
			From [sto].[Transactions] y,
			(Select Doc=z.DocTyp,z.DocID,Quantity=sum(d.UnitItem)
				From Deleted d
				Left Outer Join [sto].[IncomesControl] z On d.Doc=z.Ing and d.IngID=z.IngID
					and d.ProductID=z.ProductID and d.BatchID=z.BatchID
					and d.CreUser=z.CreUser and d.CreDate=z.CreDate
				Group By z.DocTyp,z.DocID) z
			Where y.Doc=z.Doc and y.DocID=z.DocID and y.SerialID=0

		Delete [sto].[IncomesControl] Where DocID In
			(Select a.DocID
				From [sto].[IncomesControl] a
				Left Outer Join [sto].[Transactions] b On b.Doc='CI'
					and a.DocID=b.DocID
				Where b.DocID is null)

		Update [sto].[InventoriesDetail] 
			Set QtyIng=y.QtyIng-z.QtyIng,QtyRet=y.QtyRet-z.QtyRet,
				Controlled=0,ConUser=0,ConDate=null
			From [sto].[InventoriesDetail] y,
			(Select a.IngID,a.ProductID,a.BatchID,
				QtyIng=Sum(case when a.WarehID=@WRetIngID then a.UnitItem else 0 end),
				QtyRet=Sum(case when a.WarehID=@WRetIngID then 0 else a.UnitItem end)
				From Deleted a
				Where a.Doc='IN'
				Group By a.IngID,a.ProductID,a.BatchID) z
			Where y.DocID=z.IngID and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID
		Update [pur].[ReceivingsDetail] 
			Set QtyIng=y.QtyIng-z.QtyIng,QtyRet=y.QtyRet-z.QtyRet,
				Controlled=0,ConUser=0,ConDate=null
			From [pur].[ReceivingsDetail] y,
			(Select a.IngID,a.ProductID,a.BatchID,
				QtyIng=Sum(case when a.WarehID=@WRetIngID then a.UnitItem else 0 end),
				QtyRet=Sum(case when a.WarehID=@WRetIngID then 0 else a.UnitItem end)
				From Deleted a
				Where a.Doc='IC'
				Group By a.IngID,a.ProductID,a.BatchID) z
			Where y.DocID=z.IngID and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID		
		If Update(PackID)
			Update [pro].[ProdPacks]
				Set UnitPack=z.UnitPack
				From [pro].[ProdPacks] y,
				(Select d.PackID,UnitPack=isnull(sum(p.UnitItem),0)
					From Deleted d 
					Left Outer Join [pro].[ProdSerials] p On d.PackID=p.PackID
					Where d.PackID<>0
					Group By d.PackID) z
				Where y.PackID=z.PackID				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO


Create Or Alter Trigger [pro].[fuProdSerials] On [pro].[ProdSerials] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(active) or Update(stockid) or UPDATE(WarehID)
			Update [pro].[ProdPacks]
				Set StockID=b.StockID,WarehID=b.WarehID,
					Active=b.Active
				From [pro].[ProdPacks] a,
				(Select PackID,StockID,WarehID,Active
					From Inserted 
					Where PackID<>0
					Group By PackID,StockID,WarehID,Active) b
				Where a.PackID=b.PackID	
		If Update(PackID)
			Update [pro].[ProdPacks]
				Set UnitPack=z.UnitPack
				From [pro].[ProdPacks] y,
				(Select d.PackID,UnitPack=isnull(sum(p.UnitItem),0)
					From Inserted i
					Left Outer Join Deleted d On i.PackID=d.PackID
					Left Outer Join [pro].[ProdSerials] p On d.PackID=p.PackID
					Where i.PackID=0 and d.PackID<>0
					Group By d.PackID) z
				Where y.PackID=z.PackID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
