Create or Alter Trigger [sal].[fdOrders] On [sal].[Orders] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		--si bien esto mismo se hace en el trigger por delete de ordersdetail
		--no funcionara al estar eliminado sal.Orders por eso debo repetirlo
		--en este trigger
		Update [sto].[ProductStock] 
			Set QtySOrd=y.QtySOrd-z.QtySOrd
			From [sto].[ProductStock]  y,
			(Select d.StockID,p.ProductID,QtySOrd=p.QtyOrd-p.QtyInv
				From Deleted d
				Left Outer Join [sal].[OrdersDetail] p On d.DocID=p.DocID
				Where d.StdID<>'A') z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID
		------------------------------------------------------------------------

		--si bien esto mismo se hace en el trigger por delete de ordersreserve
		--no funcionara al estar eliminado sal.Orders por eso debo repetirlo
		--en este trigger
		Update [sto].[ProdExpBatchs]
			Set QtySRes=y.QtySRes-z.QtySRes
			From [sto].[ProdExpBatchs] y,
			(Select d.StockID,p.ProductID,p.ExpDate,QtySRes=sum(p.Quantity)
				From Deleted d
				Left Outer Join [sal].[OrdersReserve] p On d.DocID=p.DocID
				Where d.StdID<>'A' and p.ExpDate<>''
				Group By d.StockID,p.ProductID,p.ExpDate) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID	
				and y.ExpDate=z.ExpDate
		Update [sto].[ProductStock]
			Set QtySRes=y.QtySRes-z.QtySRes
			From [sto].[ProductStock] y,
			(Select d.StockID,p.ProductID,QtySRes=sum(p.Quantity)
				From Deleted d
				Left Outer Join [sal].[OrdersReserve] p On d.DocID=p.DocID
				Where d.StdID<>'A' and p.ExpDate=''
				Group By d.StockID,p.ProductID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID
		------------------------------------------------------------------------

		--si bien esto mismo se hace en el trigger por delete de ordersprocess
		--no funcionara al estar eliminado sal.Orders por eso debo repetirlo
		--en este trigger
		Delete [sal].[WorkOrders] Where WorkID In
			(Select a.WorkID From Deleted a
				Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID
					and b.DocID Not In (Select DocID From Deleted)
				Where a.StdID<>'X' and b.WorkID is null
				Group By a.WorkID)
		Update [sto].[ProdExpBatchs]
			Set QtyPMan=y.QtyPMan-z.QtyPMan,QtyPAut=y.QtyPAut-z.QtyPAut
			From [sto].[ProdExpBatchs] y,
			(Select d.StockID,p.ProductID,p.ExpDate,
				QtyPMan=case when p.Automated=0 then sum(p.Quantity) else 0 end,
				QtyPAut=case when p.Automated=1 then sum(p.Quantity) else 0 end
				From Deleted d
				Left Outer Join [sal].[OrdersProcess] p On d.DocID=p.DocID
				Where d.StdID<>'A' and p.ExpDate<>''
				Group By d.StockID,p.ProductID,p.Automated,p.ExpDate) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID	
				and y.ExpDate=z.ExpDate
		Update [sto].[ProductStock]
			Set QtyPMan=y.QtyPMan-z.QtyPMan,QtyPAut=y.QtyPAut-z.QtyPAut
			From [sto].[ProductStock] y,
			(Select d.StockID,p.ProductID,
				QtyPMan=case when p.Automated=0 then sum(p.Quantity) else 0 end,
				QtyPAut=case when p.Automated=1 then sum(p.Quantity) else 0 end
				From Deleted d
				Left Outer Join [sal].[OrdersProcess] p On d.DocID=p.DocID
				Where d.StdID<>'A' and p.ExpDate=''
				Group By d.StockID,p.ProductID,p.Automated) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID
		------------------------------------------------------------------------

		-- borrar recetas si el pedido borrado es el unico vinculado a la misma

		Delete From [sal].[OrdersProcess] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[OrdersReserve] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[OrdersDetail] Where DocID In 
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

Create Or Alter Trigger [sal].[fuOrders] On [sal].[Orders] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(Reservar)
			Begin
				Delete From [sal].[OrdersReserve] Where DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.Reservar=0 and d.Reservar=1)
			End
		If Update(Facturar)
			Begin
				Delete From [sal].[OrdersProcess] Where DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.Facturar=0 and d.Facturar=1)
			End
		If Update(StdID)
			Begin
				Delete From [sal].[OrdersProcess] Where DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
				Delete From [sal].[OrdersReserve] Where DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
				Update [sto].[ProductStock] Set QtySOrd=y.QtySOrd-z.QtySOrd
					From [sto].[ProductStock] y,
					(Select i.StockID,a.ProductID,QtySOrd=sum(a.QtyOrd-a.QtyInv)
						From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Left Outer Join [sal].[OrdersDetail] a On i.DocID=a.DocID
						Where i.StdID='A' and d.StdID<>'A'
						Group By i.StockID,a.ProductID) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID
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

Create Or Alter Trigger [sal].[fiOrdersDetail] On [sal].[OrdersDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductStock] 
			Set QtySOrd=y.QtySOrd+(z.QtyOrd-z.QtyInv)
			From [sto].[ProductStock] y,Inserted z
			Left Outer Join [sal].[Orders] a On z.DocID=a.DocID
			Where y.StockID=a.StockID and y.ProductID=z.ProductID
		Insert Into [sto].[ProductStock]
			(StockID,ProductID,QtySOrd)
			Select a.StockID,i.ProductID,QtySOrd=sum(i.QtyOrd-i.QtyInv)
				From Inserted i 
				Left Outer Join [sal].[Orders] a On i.DocID=a.DocID
				Left Outer Join [sto].[ProductStock] b On 
					a.StockID=b.StockID and i.ProductID=b.ProductID
				Where b.ProductID is null
				Group By a.StockID,i.ProductID
		Update [sal].[Orders]
			Set ColdType=z.ColdType,Fragile=z.Fragile
			From [sal].[Orders] y,
			(Select i.DocID,ColdType=case 
				when sum(case when a.CTempID=1 then i.QtyOrd else 0 end)=sum(i.QtyOrd) then 1
				when sum(case when a.CTempID=2 then i.QtyOrd else 0 end)=sum(i.QtyOrd) then 2
				when sum(case when a.CTempID>2 then i.QtyOrd else 0 end)=sum(i.QtyOrd) then 3
				else 4 end,
				Fragile=case when sum(case when a.Fragile=1 then i.QtyOrd else 0 end)>0 then 1 
				else 0 end
				From Inserted i
				Left Outer Join [pro].[Products] a On i.ProductID=a.ProductID
				Group By i.DocID) z
			Where y.DocID=z.DocID

	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [sal].[fuOrdersDetail] On [sal].[OrdersDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyRes)
			-- se activa por delete de ordersreserve
			Update [sal].[Orders] Set ResUser='',ResDate=null,ResNum=0,
				SisCauseID=case when s.StdCauseID>0 then s.SisCauseID else 0 end
				From [sal].[Orders] s,
				(Select docid,qtyres=sum(qtyres),qtyinv=sum(qtyinv)
					From Inserted Group By docid) i
				Where s.docid=i.docid and i.qtyres=0 and i.qtyinv=0
		If Update(QtyPro)
			-- se activa por delete de ordersprocess
			Update [sal].[Orders] Set ProUser='',ProDate=null,WorkID=0
				From [sal].[Orders] s,
				(Select docid,qtypro=sum(qtypro),qtyinv=sum(qtyinv)
					From Inserted Group By docid) i
				Where s.docid=i.docid and i.qtypro=0 and i.qtyinv=0	
		If Update(QtyInv)
			Begin
				Update [sto].[ProductStock] 
					Set QtySOrd=QtySOrd-z.QtyInv
					From [sto].[ProductStock] y,
					(Select a.StockID,i.ProductID,QtyInv=sum(i.QtyInv-d.QtyInv)
						From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID 
							and i.ProductID=d.ProductID
						Left Outer Join [256DRO].[sal].[Orders] a On i.DocID=a.DocID
						Group By a.StockID,i.ProductID) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID
				Update [sal].[Orders]
					Set StdID=z.StdID,UpdUser=z.UpdUser,UpdDate=z.UpdDate
					From [sal].[Orders] y,
					(Select i.DocID,a.UpdUser,a.UpdDate,
						StdID=case when sum(i.QtyOrd)=sum(i.QtyInv) then 'X' else '' end
						From Inserted i
						Left Outer Join [256DRO].[sal].[Orders] a On i.DocID=a.DocID
						Group By i.DocID,a.StdID,a.UpdUser,a.UpdDate
						Having a.StdID<>case when sum(i.QtyOrd)=sum(i.QtyInv) then 'X' else '' end) z
					Where y.DocID=z.DocID
				Update [sal].[Orders] Set ResUser='',ResDate=null,ResNum=0
					Where DocID In (Select a.DocID
						From Inserted a
						Left Outer Join [sal].[Orders] b On a.DocID=b.DocID
						Where b.StdID='' and b.ResUser<>''
						Group By a.DocID
						Having sum(a.QtyRes)=0)
				Update [sal].[Orders] Set ProUser='',ProDate=null,WorkID=0
					Where DocID In (Select a.DocID
						From Inserted a
						Left Outer Join [sal].[Orders] b On a.DocID=b.DocID
						Where b.StdID='' and b.ProUser<>''
						Group By a.DocID
						Having sum(a.QtyPro)=0)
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

Create Or Alter Trigger [sal].[fdOrdersDetail] On [sal].[OrdersDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete a From [sal].[OrdersReserve] a
			Left Outer Join Deleted b On a.DocID=b.DocID and a.ProductID=b.ProductID
			Where a.DocID=b.DocID and a.ProductID=b.ProductID
		Update [sto].[ProductStock] 
			Set QtySOrd=QtySOrd-+(d.QtyOrd-d.QtyInv)
			From [sto].[ProductStock] p,Deleted d
			Left Outer Join [sal].[Orders] o On d.DocID=o.DocID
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

Create Or Alter Trigger [sal].[fiOrdersReserve] On [sal].[OrdersReserve] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[OrdersDetail] Set QtyRes=y.QtyRes+z.QtyRes
			From [sal].[OrdersDetail] y,
			(Select DocID,ProductID,QtyRes=sum(Quantity)
				From Inserted 
				Group By DocID,ProductID) z
			Where y.DocID=z.DocID and y.ProductID=z.ProductID
		Update [sto].[ProdExpBatchs]
			Set QtySRes=y.QtySRes+z.QtySRes
			From [sto].[ProdExpBatchs] y,
			(Select a.StockID,i.ProductID,i.ExpDate,QtySRes=sum(i.Quantity)
				From Inserted i
				Left Outer Join [sal].[Orders] a On i.DocID=a.DocID
				Where i.ExpDate<>''
				Group By a.StockID,i.ProductID,i.ExpDate) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID	
				and y.ExpDate=z.ExpDate
		Update [sto].[ProductStock]
			Set QtySRes=y.QtySRes+z.QtySRes
			From [sto].[ProductStock] y,
			(Select a.StockID,i.ProductID,QtySRes=sum(i.Quantity)
				From Inserted i
				Left Outer Join [sal].[Orders] a On i.DocID=a.DocID
				Where i.ExpDate=''
				Group By a.StockID,i.ProductID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID	
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [sal].[fdOrdersReserve] On [sal].[OrdersReserve] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete a From [sal].[OrdersProcess] a
			Left Outer Join Deleted b On a.DocID=b.DocID and a.ProductID=b.ProductID
			Where a.DocID=b.DocID and a.ProductID=b.ProductID
		Update [sal].[OrdersDetail] Set QtyRes=y.QtyRes-z.QtyRes
			From [sal].[OrdersDetail] y,
			(Select DocID,ProductID,QtyRes=sum(Quantity)
				From Deleted 
				Group By DocID,ProductID) z
			Where y.DocID=z.DocID and y.ProductID=z.ProductID
		Update [sto].[ProdExpBatchs]
			Set QtySRes=y.QtySRes-z.QtySRes
			From [sto].[ProdExpBatchs] y,
			(Select a.StockID,d.ProductID,d.ExpDate,QtySRes=sum(d.Quantity)
				From Deleted d
				Left Outer Join [sal].[Orders] a On d.DocID=a.DocID
				Where d.ExpDate<>''
				Group By a.StockID,d.ProductID,d.ExpDate) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID	
				and y.ExpDate=z.ExpDate
		Update [sto].[ProductStock]
			Set QtySRes=y.QtySRes-z.QtySRes
			From [sto].[ProductStock] y,
			(Select a.StockID,d.ProductID,QtySRes=sum(d.Quantity)
				From Deleted d
				Left Outer Join [sal].[Orders] a On d.DocID=a.DocID
				Where d.ExpDate=''
				Group By a.StockID,d.ProductID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID	
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [sal].[fiOrdersProcess] On [sal].[OrdersProcess] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[OrdersDetail] Set QtyPro=y.QtyPro+z.QtyPro
			From [sal].[OrdersDetail] y,
			(Select DocID,ProductID,QtyPro=sum(Quantity)
				From Inserted 
				Group By DocID,ProductID) z
			Where y.DocID=z.DocID and y.ProductID=z.ProductID
		Update [sto].[ProdExpBatchs]
			Set QtyPMan=y.QtyPMan+z.QtyPMan,QtyPAut=y.QtyPAut+z.QtyPAut
			From [sto].[ProdExpBatchs] y,
			(Select a.StockID,i.ProductID,i.ExpDate,
				QtyPMan=case when i.Automated=0 then sum(i.Quantity) else 0 end,
				QtyPAut=case when i.Automated=1 then sum(i.Quantity) else 0 end
				From Inserted i
				Left Outer Join [sal].[Orders] a On i.DocID=a.DocID
				Where i.ExpDate<>''
				Group By a.StockID,i.ProductID,i.Automated,i.ExpDate) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID	
				and y.ExpDate=z.ExpDate
		Update [sto].[ProductStock]
			Set QtyPMan=y.QtyPMan+z.QtyPMan,QtyPAut=y.QtyPAut+z.QtyPAut
			From [sto].[ProductStock] y,
			(Select a.StockID,i.ProductID,
				QtyPMan=case when i.Automated=0 then sum(i.Quantity) else 0 end,
				QtyPAut=case when i.Automated=1 then sum(i.Quantity) else 0 end
				From Inserted i
				Left Outer Join [sal].[Orders] a On i.DocID=a.DocID
				Where i.ExpDate=''
				Group By a.StockID,i.ProductID,i.Automated) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID	
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [sal].[fdOrdersProcess] On [sal].[OrdersProcess] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete [sal].[WorkOrders] Where WorkID In
			(Select a.WorkID From Deleted d
				Left Outer Join [sal].[Orders] a On d.DocID=a.DocID
				Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID
					and b.DocID Not In (Select DocID From Deleted)
				Where a.StdID<>'X' and b.WorkID is null
				Group By a.WorkID)
		Update [sal].[OrdersDetail] Set QtyPro=y.QtyPro-z.QtyPro
			From [sal].[OrdersDetail] y,
			(Select DocID,ProductID,QtyPro=sum(Quantity)
				From Deleted 
				Group By DocID,ProductID) z
			Where y.DocID=z.DocID and y.ProductID=z.ProductID
		Update [sto].[ProdExpBatchs]
			Set QtyPMan=y.QtyPMan-z.QtyPMan,QtyPAut=y.QtyPAut-z.QtyPAut
			From [sto].[ProdExpBatchs] y,
			(Select a.StockID,d.ProductID,d.ExpDate,
				QtyPMan=case when d.Automated=0 then sum(d.Quantity) else 0 end,
				QtyPAut=case when d.Automated=1 then sum(d.Quantity) else 0 end
				From Deleted d
				Left Outer Join [sal].[Orders] a On d.DocID=a.DocID
				Where d.ExpDate<>''
				Group By a.StockID,d.ProductID,d.Automated,d.ExpDate) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID	
				and y.ExpDate=z.ExpDate
		Update [sto].[ProductStock]
			Set QtyPMan=y.QtyPMan-z.QtyPMan,QtyPAut=y.QtyPAut-z.QtyPAut
			From [sto].[ProductStock] y,
			(Select a.StockID,d.ProductID,
				QtyPMan=case when d.Automated=0 then sum(d.Quantity) else 0 end,
				QtyPAut=case when d.Automated=1 then sum(d.Quantity) else 0 end
				From Deleted d
				Left Outer Join [sal].[Orders] a On d.DocID=a.DocID
				Where d.ExpDate=''
				Group By a.StockID,d.ProductID,d.Automated) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID		
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
