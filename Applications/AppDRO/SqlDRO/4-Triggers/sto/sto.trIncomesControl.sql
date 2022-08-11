Create Or Alter Trigger [sto].[fiIncomesControl] On [sto].[IncomesControl] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WStoConID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WStoCon') -- CONTROL DE INGRESOS
		Declare @WRetIngID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WRetIng') -- INGRESOS RETENIDOS
		Insert Into [sto].[Transactions]
			(UpdDate,StockID,WarehID,ProductID,BatchID,SerialID,Doc,DocID,DocTyp,DocTypID,Quantity)
			Select i.CreDate,i.StockID,@WStoConID,i.ProductID,i.BatchID,SerialID=0,
				i.DocTyp,i.DocID,i.Ing,i.IngID,(i.QtyIng+i.QtyRet)*-1
				From Inserted i
				Where i.Serialized=0
		Insert Into [sto].[Transactions]
			(UpdDate,StockID,WarehID,ProductID,BatchID,SerialID,Doc,DocID,DocTyp,DocTypID,Quantity)
			Select DateAdd(s,1,i.CreDate),i.StockID,i.WarehID,i.ProductID,
				i.BatchID,SerialID=0,i.DocTyp,i.DocID,i.Ing,i.IngID,i.QtyIng
				From Inserted i
				Where i.Serialized=0 and i.QtyIng>0
		Insert Into [sto].[Transactions]
			(UpdDate,StockID,WarehID,ProductID,BatchID,SerialID,Doc,DocID,DocTyp,DocTypID,Quantity)
			Select DateAdd(s,2,i.CreDate),i.StockID,@WRetIngID,i.ProductID,
				i.BatchID,SerialID=0,i.DocTyp,i.DocID,i.Ing,i.IngID,i.QtyRet
				From Inserted i
				Where i.Serialized=0 and i.QtyRet>0

		Update [pur].[ReceivingsDetail]
			Set QtyIng=y.QtyIng+z.QtyIng,QtyRet=y.QtyRet+z.QtyRet,ConUser=z.ConUser,ConDate=z.ConDate,
				Controlled=case 
					when y.QtyRem>0 and y.QtyIng+z.QtyIng+y.QtyRet+z.QtyRet>=QtyRem then 1
					when y.QtyRem=0 and y.QtyIng+z.QtyIng+y.QtyRet+z.QtyRet>0 then 1 
					else 0 end,
				Incidence=z.Incidence
			From [pur].[ReceivingsDetail] y,
			(Select DocID=i.IngID,ProductID=i.ProductID,BatchID=i.BatchID,
				QtyIng=i.QtyIng,QtyRet=i.QtyRet,Incidence=i.Incidence,
				ConUser=i.CreUser,ConDate=i.CreDate
				From Inserted i Where i.Ing='IC') z
			Where y.DocID=z.DocID and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID
		Update [sto].[InventoriesDetail]
			Set QtyIng=y.QtyIng+z.QtyIng,QtyRet=y.QtyRet+z.QtyRet,ConUser=z.ConUser,ConDate=z.ConDate,
				Controlled=case when QtyInv>0 and y.QtyIng+z.QtyIng+y.QtyRet+z.QtyRet>=QtyInv then 1
					when QtyInv=0 and y.QtyIng+z.QtyIng+y.QtyRet+z.QtyRet>0 then 1 else 0 end,
				Incidence=z.Incidence
			From [sto].[InventoriesDetail] y,
			(Select DocID=i.IngID,ProductID=i.ProductID,BatchID=i.BatchID,
				QtyIng=i.QtyIng,QtyRet=i.QtyRet,Incidence=i.Incidence,
				ConUser=i.CreUser,ConDate=i.CreDate
				From Inserted i Where i.Ing='IN') z
			Where y.DocID=z.DocID and y.ProductID=z.ProductID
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


Create Or Alter Trigger [sto].[fdIncomesControl] On [sto].[IncomesControl] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			Where Doc='CI' and SerialID=0
				and DocID In (Select docid From Deleted)

		Update [sto].[InventoriesDetail] 
			Set QtyIng=y.QtyIng-z.QtyIng,QtyRet=y.QtyRet-z.QtyRet,
				Controlled=0,ConUser='',ConDate=null
			From [sto].[InventoriesDetail] y,
			(Select a.IngID,a.ProductID,a.BatchID,
				QtyIng=Sum(a.QtyIng),QtyRet=Sum(a.QtyRet)
				From Deleted a
				Where a.Ing='IN' and a.Serialized=0
				Group By a.IngID,a.ProductID,a.BatchID) z
			Where y.DocID=z.IngID and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID
		Update [pur].[ReceivingsDetail] 
			Set QtyIng=y.QtyIng-z.QtyIng,QtyRet=y.QtyRet-z.QtyRet,
				Controlled=0,ConUser='',ConDate=null
			From [pur].[ReceivingsDetail] y,
			(Select a.IngID,a.ProductID,a.BatchID,
				QtyIng=Sum(a.QtyIng),QtyRet=Sum(a.QtyRet)
				From Deleted a
				Where a.Ing='IC' and a.Serialized=0
				Group By a.IngID,a.ProductID,a.BatchID) z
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