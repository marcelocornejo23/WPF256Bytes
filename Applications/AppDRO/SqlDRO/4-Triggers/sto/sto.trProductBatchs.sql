IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiProductBatchs]'))
	Drop Trigger [sto].[fiProductBatchs]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdProductBatchs]'))
	Drop Trigger [sto].[fdProductBatchs]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuProductBatchs]'))
	Drop Trigger [sto].[fuProductBatchs]
GO

Create Trigger [sto].[fiProductBatchs] On [sto].[ProductBatchs] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProdExpBatchs] 
			Set Units=y.Units+z.Units,WStoCon=y.WStoCon+z.WStoCon,
				WStoEti=y.WStoEti+z.WStoEti,WStoSer=y.WStoSer+z.WStoSer,
				WStoSnt=y.WStoSnt+z.WStoSnt,WStoRep=y.WStoRep+z.WStoRep,
				WStoRev=y.WStoRev+z.WStoRev,WStoAut=y.WStoAut+z.WStoAut,
				WRetDev=y.WRetDev+z.WRetDev,WRetSnv=y.WRetSnv+z.WRetSnv,
				WRetDec=y.WRetDec+z.WRetDec,WRetFal=y.WRetFal+z.WRetFal,
				WRetRdv=y.WRetRdv+z.WRetRdv,WRetSnt=y.WRetSnt+z.WRetSnt
			From [sto].[ProdExpBatchs] y,
			(Select StockID,ProductID,ExpDate,
				Units=sum(Units),WStoCon=sum(WStoCon),
				WStoEti=sum(WStoEti),WStoSer=sum(WStoSer),
				WStoSnt=sum(WStoSnt),WStoRep=sum(WStoRep),
				WStoRev=sum(WStoRev),WStoAut=sum(WStoAut),
				WRetDev=sum(WRetDev),WRetSnv=sum(WRetSnv),
				WRetDec=sum(WRetDec),WRetDes=sum(WRetDes),
				WRetFal=sum(WRetFal),WRetIng=sum(WRetIng),
				WRetRdv=sum(WRetRdv),WRetSnt=sum(WRetSnt)
				From Inserted 
				Group By StockID,ProductID,ExpDate) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID
				and y.ExpDate=z.ExpDate
		Insert Into [sto].[ProdExpBatchs] 
			(stockid,productid,expdate,
				units,wstocon,wstoeti,wstoser,
				wstosnt,wstorep,wstorev,wstoaut,
				wretdev,wretsnv,wretdec,wretdes,
				wretfal,wreting,wretrdv,wretsnt)
			Select i.StockID,i.ProductID,i.ExpDate,
				Units=sum(i.Units),WStoCon=sum(i.WStoCon),
				WStoEti=sum(i.WStoEti),WStoSer=sum(i.WStoSer),
				WStoSnt=sum(i.WStoSnt),WStoRep=sum(i.WStoRep),
				WStoRev=sum(i.WStoRev),WStoAut=sum(i.WStoAut),
				WRetDev=sum(i.WRetDev),WRetSnv=sum(i.WRetSnv),
				WRetDec=sum(i.WRetDec),WRetDes=sum(i.WRetDes),
				WRetFal=sum(i.WRetFal),WRetIng=sum(i.WRetIng),
				WRetRdv=sum(i.WRetRdv),WRetSnt=sum(i.WRetSnt)
				From Inserted i
				Left Outer Join [sto].[ProdExpBatchs] p On
					i.StockID=p.StockID and i.ProductID=p.ProductID
					and i.ExpDate=p.ExpDate
				Where p.StockID is null
				Group By i.StockID,i.ProductID,i.ExpDate
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdProductBatchs] On [sto].[ProductBatchs] For Delete
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProdExpBatchs] 
			Set Units=y.Units-z.Units,WStoCon=y.WStoCon-z.WStoCon,
				WStoEti=y.WStoEti-z.WStoEti,WStoSer=y.WStoSer-z.WStoSer,
				WStoSnt=y.WStoSnt-z.WStoSnt,WStoRep=y.WStoRep-z.WStoRep,
				WStoRev=y.WStoRev-z.WStoRev,WStoAut=y.WStoAut-z.WStoAut,
				WRetDev=y.WRetDev-z.WRetDev,WRetSnv=y.WRetSnv-z.WRetSnv,
				WRetDec=y.WRetDec-z.WRetDec,WRetFal=y.WRetFal-z.WRetFal,
				WRetRdv=y.WRetRdv-z.WRetRdv,WRetSnt=y.WRetSnt-z.WRetSnt
			From [sto].[ProdExpBatchs] y,
			(Select StockID,ProductID,ExpDate,
				Units=sum(Units),WStoCon=sum(WStoCon),
				WStoEti=sum(WStoEti),WStoSer=sum(WStoSer),
				WStoSnt=sum(WStoSnt),WStoRep=sum(WStoRep),
				WStoRev=sum(WStoRev),WStoAut=sum(WStoAut),
				WRetDev=sum(WRetDev),WRetSnv=sum(WRetSnv),
				WRetDec=sum(WRetDec),WRetDes=sum(WRetDes),
				WRetFal=sum(WRetFal),WRetIng=sum(WRetIng),
				WRetRdv=sum(WRetRdv),WRetSnt=sum(WRetSnt)
				From Deleted 
				Group By StockID,ProductID,ExpDate) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID
				and y.ExpDate=z.ExpDate
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuProductBatchs] On [sto].[ProductBatchs] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(expdate)
			Begin
				Update [sto].[ProdExpBatchs] Set Expdate=i.expdate
					From Inserted i
					Left Outer Join Deleted d
						On i.productid=d.productid and i.batchid=d.batchid
					Left Outer Join [sto].[ProdExpBatchs] x
						On i.productid=x.productid and d.expdate=x.expdate
							and i.units=x.units
					Where i.productid=x.productid and d.expdate=x.expdate
							and i.units=x.units
			End
		If Update(Units)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set Units=y.Units+z.Units
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							Units=sum(i.Units-d.Units)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WStoCon)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WStoCon=y.WStoCon+z.WStoCon
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WStoCon=sum(i.WStoCon-d.WStoCon)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WStoEti)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WStoEti=y.WStoEti+z.WStoEti
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WStoEti=sum(i.WStoEti-d.WStoEti)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WStoSer)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WStoSer=y.WStoSer+z.WStoSer
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WStoSer=sum(i.WStoSer-d.WStoSer)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WStoSnt)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WStoSnt=y.WStoSnt+z.WStoSnt
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WStoSnt=sum(i.WStoSnt-d.WStoSnt)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WStoRep)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WStoRep=y.WStoRep+z.WStoRep
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WStoRep=sum(i.WStoRep-d.WStoRep)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WStoRev)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WStoRev=y.WStoRev+z.WStoRev
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WStoRev=sum(i.WStoRev-d.WStoRev)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WStoAut)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WStoAut=y.WStoAut+z.WStoAut
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WStoAut=sum(i.WStoAut-d.WStoAut)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WRetDev)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WRetDev=y.WRetDev+z.WRetDev
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WRetDev=sum(i.WRetDev-d.WRetDev)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WRetSnv)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WRetSnv=y.WRetSnv+z.WRetSnv
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WRetSnv=sum(i.WRetSnv-d.WRetSnv)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WRetDec)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WRetDec=y.WRetDec+z.WRetDec
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WRetDec=sum(i.WRetDec-d.WRetDec)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WRetFal)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WRetFal=y.WRetFal+z.WRetFal
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WRetFal=sum(i.WRetFal-d.WRetFal)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WRetRdv)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WRetRdv=y.WRetRdv+z.WRetRdv
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WRetRdv=sum(i.WRetRdv-d.WRetRdv)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WRetSnt)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WRetSnt=y.WRetSnt+z.WRetSnt
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WRetSnt=sum(i.WRetSnt-d.WRetSnt)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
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