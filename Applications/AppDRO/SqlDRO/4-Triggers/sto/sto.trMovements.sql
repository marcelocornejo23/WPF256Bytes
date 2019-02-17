IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiMovements]'))
	Drop Trigger [sto].[fiMovements]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdMovements]'))
	Drop Trigger [sto].[fdMovements]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuMovements]'))
	Drop Trigger [sto].[fuMovements]
GO

Create Trigger [sto].[fiMovements] On [sto].[Movements] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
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
				From (Select i.StockID,i.ProductID,i.BatchID,Units=sum(i.Quantity),
					WStoCon=case when i.WareHID=01 then sum(i.Quantity) else 0 end,
					WStoEti=case when i.WareHID=02 then sum(i.Quantity) else 0 end,
					WStoSer=case when i.WareHID=03 then sum(i.Quantity) else 0 end,
					WStoSnt=case when i.WareHID=04 then sum(i.Quantity) else 0 end,
					WStoRep=case when i.WareHID=05 then sum(i.Quantity) else 0 end,
					WStoRev=case when i.WareHID=06 then sum(i.Quantity) else 0 end,
					WStoAut=case when i.WareHID=08 then sum(i.Quantity) else 0 end,
					WRetDev=case when i.WareHID=09 then sum(i.Quantity) else 0 end,
					WRetSnv=case when i.WareHID=10 then sum(i.Quantity) else 0 end,
					WRetDec=case when i.WareHID=11 then sum(i.Quantity) else 0 end,
					WRetDes=case when i.WareHID=12 then sum(i.Quantity) else 0 end,
					WRetFal=case when i.WareHID=13 then sum(i.Quantity) else 0 end,
					WRetIng=case when i.WareHID=14 then sum(i.Quantity) else 0 end,
					WRetRdv=case when i.WareHID=15 then sum(i.Quantity) else 0 end,
					WRetSnt=case when i.WareHID=16 then sum(i.Quantity) else 0 end
					From Inserted i
					Group By i.StockID,i.WareHID,i.ProductID,i.BatchID) x
				Group By StockID,ProductID,BatchID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID		
				and y.BatchID=z.BatchID
		Insert Into [sto].[ProductBatchs] 
			(stockid,productid,batchid,batch,expdate,
				units,wstocon,wstoeti,wstoser,
				wstosnt,wstorep,wstorev,wstoaut,
				wretdev,wretsnv,wretdec,wretdes,
				wretfal,wreting,wretrdv,wretsnt)
			Select StockID,ProductID,BatchID,Batch,ExpDate,
				Units=sum(Units),WStoCon=sum(WStoCon),
				WStoEti=sum(WStoEti),WStoSer=sum(WStoSer),
				WStoSnt=sum(WStoSnt),WStoRep=sum(WStoRep),
				WStoRev=sum(WStoRev),WStoAut=sum(WStoAut),
				WRetDev=sum(WRetDev),WRetSnv=sum(WRetSnv),
				WRetDec=sum(WRetDec),WRetDes=sum(WRetDes),
				WRetFal=sum(WRetFal),WRetIng=sum(WRetIng),
				WRetRdv=sum(WRetRdv),WRetSnt=sum(WRetSnt)
				From (Select i.stockid,i.productid,i.batchid,b.batch,
						ExpDate=Convert(varchar(4),b.VtoDate,12),Units=sum(i.Quantity),
						WStoCon=case when i.WareHID=01 then sum(i.Quantity) else 0 end,
						WStoEti=case when i.WareHID=02 then sum(i.Quantity) else 0 end,
						WStoSer=case when i.WareHID=03 then sum(i.Quantity) else 0 end,
						WStoSnt=case when i.WareHID=04 then sum(i.Quantity) else 0 end,
						WStoRep=case when i.WareHID=05 then sum(i.Quantity) else 0 end,
						WStoRev=case when i.WareHID=06 then sum(i.Quantity) else 0 end,
						WStoAut=case when i.WareHID=08 then sum(i.Quantity) else 0 end,
						WRetDev=case when i.WareHID=09 then sum(i.Quantity) else 0 end,
						WRetSnv=case when i.WareHID=10 then sum(i.Quantity) else 0 end,
						WRetDec=case when i.WareHID=11 then sum(i.Quantity) else 0 end,
						WRetDes=case when i.WareHID=12 then sum(i.Quantity) else 0 end,
						WRetFal=case when i.WareHID=13 then sum(i.Quantity) else 0 end,
						WRetIng=case when i.WareHID=14 then sum(i.Quantity) else 0 end,
						WRetRdv=case when i.WareHID=15 then sum(i.Quantity) else 0 end,
						WRetSnt=case when i.WareHID=16 then sum(i.Quantity) else 0 end
						From Inserted i
						Left Outer Join [pro].[Batchs] b On i.batchid=b.batchid
						Left Outer Join [sto].[ProductBatchs] p On i.stockid=p.stockid and 
							i.productid=p.productid and i.batchid=p.batchid
						Where p.stockid is null
						Group By i.stockid,i.warehid,i.productid,i.batchid,
							b.batch,Convert(varchar(4),b.VtoDate,12)) x
				Group By StockID,ProductID,BatchID,Batch,ExpDate
		Update [pro].[ProdSerials]
			Set WareHID=z.WareHID,Active=z.Active
			From [pro].[ProdSerials] y,
			(Select SerialID,WareHID,
				Active=case when Quantity>0 then 1 else 0 end
				From [sto].[Movements] 
					Where SerialID in (Select SerialID From Inserted) 
						and Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121) In 	
						(Select Max(Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121)) 
						From [sto].[Movements] 
						Where SerialID in (Select SerialID From Inserted)
						Group By SerialID)) z
			Where y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdMovements] On [sto].[Movements] For Delete
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductBatchs]
			Set Units=y.Units-z.Units,WStoCon=y.WStoCon-z.WStoCon,
				WStoEti=y.WStoEti-z.WStoEti,WStoSer=y.WStoSer-z.WStoSer,
				WStoSnt=y.WStoSnt-z.WStoSnt,WStoRep=y.WStoRep-z.WStoRep,
				WStoRev=y.WStoRev-z.WStoRev,WStoAut=y.WStoAut-z.WStoAut,
				WRetDev=y.WRetDev-z.WRetDev,WRetSnv=y.WRetSnv-z.WRetSnv,
				WRetDec=y.WRetDec-z.WRetDec,WRetDes=y.WRetDes-z.WRetDes,
				WRetFal=y.WRetFal-z.WRetFal,WRetIng=y.WRetIng-z.WRetIng,
				WRetRdv=y.WRetRdv-z.WRetRdv,WRetSnt=y.WRetSnt-z.WRetSnt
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
				From (Select d.StockID,d.ProductID,d.BatchID,Units=sum(d.Quantity),
					WStoCon=case when d.WareHID=01 then sum(d.Quantity) else 0 end,
					WStoEti=case when d.WareHID=02 then sum(d.Quantity) else 0 end,
					WStoSer=case when d.WareHID=03 then sum(d.Quantity) else 0 end,
					WStoSnt=case when d.WareHID=04 then sum(d.Quantity) else 0 end,
					WStoRep=case when d.WareHID=05 then sum(d.Quantity) else 0 end,
					WStoRev=case when d.WareHID=06 then sum(d.Quantity) else 0 end,
					WStoAut=case when d.WareHID=08 then sum(d.Quantity) else 0 end,
					WRetDev=case when d.WareHID=09 then sum(d.Quantity) else 0 end,
					WRetSnv=case when d.WareHID=10 then sum(d.Quantity) else 0 end,
					WRetDec=case when d.WareHID=11 then sum(d.Quantity) else 0 end,
					WRetDes=case when d.WareHID=12 then sum(d.Quantity) else 0 end,
					WRetFal=case when d.WareHID=13 then sum(d.Quantity) else 0 end,
					WRetIng=case when d.WareHID=14 then sum(d.Quantity) else 0 end,
					WRetRdv=case when d.WareHID=15 then sum(d.Quantity) else 0 end,
					WRetSnt=case when d.WareHID=16 then sum(d.Quantity) else 0 end
					From Deleted d
					Group By d.StockID,d.WareHID,d.ProductID,d.BatchID) x
				Group By StockID,ProductID,BatchID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID		
				and y.BatchID=z.BatchID
		Update [pro].[ProdSerials]
			Set WareHID=z.WareHID,Active=z.Active
			From [pro].[ProdSerials] y,
			(Select SerialID,WareHID,
				Active=case when Quantity>0 then 1 else 0 end
				From [sto].[Movements] 
					Where SerialID in (Select SerialID From Deleted) 
						and Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121) In 	
						(Select Max(Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121)) 
						From [sto].[Movements] 
						Where SerialID in (Select SerialID From Deleted)
						Group By SerialID)) z
			Where y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuMovements] On [sto].[Movements] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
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
					WStoCon=case when i.WareHID=01 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoEti=case when i.WareHID=02 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoSer=case when i.WareHID=03 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoSnt=case when i.WareHID=04 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoRep=case when i.WareHID=05 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoRev=case when i.WareHID=06 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoAut=case when i.WareHID=08 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetDev=case when i.WareHID=09 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetSnv=case when i.WareHID=10 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetDec=case when i.WareHID=11 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetDes=case when i.WareHID=12 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetFal=case when i.WareHID=13 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetIng=case when i.WareHID=14 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetRdv=case when i.WareHID=15 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetSnt=case when i.WareHID=16 then sum(i.Quantity-d.Quantity) else 0 end
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.WareHID=d.WareHID
						and i.ProductID=d.ProductID
						and i.BatchID=d.BatchID
					Group By i.StockID,i.WareHID,i.ProductID,i.BatchID) x
				Group By StockID,ProductID,BatchID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID		
				and y.BatchID=z.BatchID			
		Update [pro].[ProdSerials]
			Set WareHID=z.WareHID,Active=z.Active
			From [pro].[ProdSerials] y,
			(Select SerialID,WareHID,
				Active=case when Quantity>0 then 1 else 0 end
				From [sto].[Movements] 
					Where SerialID in (Select SerialID From Inserted) 
						and Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121) In 	
						(Select Max(Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121)) 
						From [sto].[Movements] 
						Where SerialID in (Select SerialID From Inserted)
						Group By SerialID)) z
			Where y.SerialID=z.SerialID							
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
