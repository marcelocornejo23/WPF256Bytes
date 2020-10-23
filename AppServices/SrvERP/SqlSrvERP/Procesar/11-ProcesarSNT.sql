Use [256DRO]
GO

Drop Trigger [sto].[fuTransactions]
Drop Trigger [snt].[fdTransacInf]
GO
Delete From [256DRO].snt.TransacInf
Delete From [256DRO].snt.TransacErr
Delete From [256DRO].snt.TransacAnn
Update [256DRO].sto.Transactions Set TransNum=0 Where TransNum>0
GO
Create Or Alter Trigger [snt].[fdTransacInf] On [snt].[TransacInf] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[Transactions]	
			Set TransNum=z.TransNum,
				WarehID=case when z.Doc='IC' or z.Doc='IN' then 4
					when z.Doc='ID' then 10 else y.WarehID end
			From [sto].[Transactions] y,
			(Select d.Doc,d.DocID,d.SerialID,d.TransNum
				From Deleted d
				Where d.TransNum>0 and d.ErrMsg='') z
			Where y.DocTyp=z.Doc and y.DocTypID=z.DocID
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
Create Or Alter Trigger [snt].[fdTransacInf] On [snt].[TransacInf] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[Transactions]	
			Set TransNum=z.TransNum,
				WarehID=case when z.Doc='IC' or z.Doc='IN' then 4
					when z.Doc='ID' then 10 else y.WarehID end
			From [sto].[Transactions] y,
			(Select d.Doc,d.DocID,d.SerialID,d.TransNum
				From Deleted d
				Where d.TransNum>0 and d.ErrMsg='') z
			Where y.DocTyp=z.Doc and y.DocTypID=z.DocID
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
Create Or Alter Trigger [sto].[fuTransactions] On [sto].[Transactions] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StockID) or Update(ProductID) or 
			Update(BatchID) or Update(Quantity)
			Begin
				Update [sto].[ProductBatchs]
					Set Units=y.Units+z.Units,WStoCon=y.WStoCon+z.WStoCon,
						WStoEti=y.WStoEti+z.WStoEti,WStoSer=y.WStoSer+z.WStoSer,
						WStoSnt=y.WStoSnt+z.WStoSnt,WStoRep=y.WStoRep+z.WStoRep,
						WStoRev=y.WStoRev+z.WStoRev,WStoAut=y.WStoAut+z.WStoAut,
						WRetDev=y.WRetDev+z.WRetDev,WRetSnv=y.WRetSnv+z.WRetSnv,
						WRetDec=y.WRetDec+z.WRetDec,WRetDes=y.WRetDes+z.WRetDes,
						WRetFal=y.WRetFal+z.WRetFal,WRetIng=y.WRetIng+z.WRetIng,
						WRetRdv=y.WRetRdv+z.WRetRdv,WRetSnt=y.WRetSnt+z.WRetSnt
					From [sto].[ProductBatchs] y,
					(Select StockID,ProductID,BatchID,
						Units=sum(Units),WStoCon=sum(WStoCon),
						WStoEti=sum(WStoEti),WStoSer=sum(WStoSer),
						WStoSnt=sum(WStoSnt),WStoRep=sum(WStoRep),
						WStoRev=sum(WStoRev),WStoAut=sum(WStoAut),
						WRetDev=sum(WRetDev),WRetSnv=sum(WRetSnv),
						WRetDec=sum(WRetDec),WRetDes=sum(WRetDes),
						WRetFal=sum(WRetFal),WRetIng=sum(WRetIng),
						WRetRdv=sum(WRetRdv),WRetSnt=sum(WRetSnt)
						From (Select i.StockID,i.ProductID,i.BatchID,Units=sum(i.Quantity-d.Quantity),
							WStoCon=case when i.WarehID=01 then sum(i.Quantity-d.Quantity) else 0 end,
							WStoEti=case when i.WarehID=02 then sum(i.Quantity-d.Quantity) else 0 end,
							WStoSer=case when i.WarehID=03 then sum(i.Quantity-d.Quantity) else 0 end,
							WStoSnt=case when i.WarehID=04 then sum(i.Quantity-d.Quantity) else 0 end,
							WStoRep=case when i.WarehID=05 then sum(i.Quantity-d.Quantity) else 0 end,
							WStoRev=case when i.WarehID=06 then sum(i.Quantity-d.Quantity) else 0 end,
							WStoAut=case when i.WarehID=08 then sum(i.Quantity-d.Quantity) else 0 end,
							WRetDev=case when i.WarehID=09 then sum(i.Quantity-d.Quantity) else 0 end,
							WRetSnv=case when i.WarehID=10 then sum(i.Quantity-d.Quantity) else 0 end,
							WRetDec=case when i.WarehID=11 then sum(i.Quantity-d.Quantity) else 0 end,
							WRetDes=case when i.WarehID=12 then sum(i.Quantity-d.Quantity) else 0 end,
							WRetFal=case when i.WarehID=13 then sum(i.Quantity-d.Quantity) else 0 end,
							WRetIng=case when i.WarehID=14 then sum(i.Quantity-d.Quantity) else 0 end,
							WRetRdv=case when i.WarehID=15 then sum(i.Quantity-d.Quantity) else 0 end,
							WRetSnt=case when i.WarehID=16 then sum(i.Quantity-d.Quantity) else 0 end
							From Inserted i
							Left Outer Join Deleted d On i.StockID=d.StockID
								and i.WarehID=d.WarehID
								and i.ProductID=d.ProductID
								and i.BatchID=d.BatchID
							Group By i.StockID,i.WarehID,i.ProductID,i.BatchID) x
						Group By StockID,ProductID,BatchID) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID		
						and y.BatchID=z.BatchID	
			End
	If Update(WareHID)
			Begin
				Update [pro].[ProdSerials]
					Set WarehID=z.WarehID,Active=z.Active
					From [pro].[ProdSerials] y,
					(Select SerialID,WarehID,
						Active=case when Quantity>0 then 1 else 0 end
						From [sto].[Transactions] 
							Where SerialID in (Select SerialID From Inserted) 
								and Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121) In 	
								(Select Max(Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121)) 
								From [sto].[Transactions] 
								Where SerialID in (Select SerialID From Inserted)
								Group By SerialID)) z
					Where y.SerialID=z.SerialID	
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



Exec [256SRV].[snt].[uspUpdFromSntTransactions] 'MC'
GO

