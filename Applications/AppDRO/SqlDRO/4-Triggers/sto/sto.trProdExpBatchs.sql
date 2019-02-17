IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiProdExpBatchs]'))
	Drop Trigger [sto].[fiProdExpBatchs]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdProdExpBatchs]'))
	Drop Trigger [sto].[fdProdExpBatchs]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuProdExpBatchs]'))
	Drop Trigger [sto].[fuProdExpBatchs]
GO

Create Trigger [sto].[fiProdExpBatchs] On [sto].[ProdExpBatchs] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductStock]
			Set Units=y.Units+z.Units,WStoAut=y.WStoAut+z.WStoAut,
				WStoCon=y.WStoCon+z.WStoCon,WStoEti=y.WStoEti+z.WStoEti,
				WStoSer=y.WStoSer+z.WStoSer,WStoSnt=y.WStoSnt+z.WStoSnt,
				WStoRep=y.WStoRep+z.WStoRep,WStoRev=y.WStoRev+z.WStoRev,
				WRetDev=y.WRetDev+z.WRetDev,WRetSnv=y.WRetSnv+z.WRetSnv,
				WRetDec=y.WRetDec+z.WRetDec,WRetDes=y.WRetDes+z.WRetDes,
				WRetFal=y.WRetFal+z.WRetFal,WRetIng=y.WRetIng+z.WRetIng,
				WRetRdv=y.WRetRdv+z.WRetRdv,WRetSnt=y.WRetSnt+z.WRetSnt,
				QtySAdj=y.QtySAdj+z.QtySAdj,
				QtySRes=y.QtySRes+z.QtySRes,QtySSeg=y.QtySSeg+z.QtySSeg,
				QtyPMan=y.QtyPMan+z.QtyPMan,QtyPAut=y.QtyPAut+z.QtyPAut
			From [sto].[ProductStock] y,
			(Select i.StockID,i.ProductID,
				Units=sum(i.Units),WStoAut=sum(i.WStoAut),
				WStoCon=sum(i.WStoCon),WStoEti=sum(i.WStoEti),
				WStoSer=sum(i.WStoSer),WStoSnt=sum(i.WStoSnt),
				WStoRep=sum(i.WStoRep),WStoRev=sum(i.WStoRev),
				WRetDev=sum(i.WRetDev),WRetSnv=sum(i.WRetSnv),
				WRetDec=sum(i.WRetDec),WRetDes=sum(i.WRetDes),
				WRetFal=sum(i.WRetFal),WRetIng=sum(i.WRetIng),
				WRetRdv=sum(i.WRetRdv),WRetSnt=sum(i.WRetSnt),
				QtySAdj=sum(i.QtySAdj),
				QtySRes=sum(i.QtySRes),QtySSeg=sum(i.QtySSeg),
				QtyPMan=sum(i.QtyPMan),QtyPAut=sum(i.QtyPAut)
				From Inserted i
				Group By i.StockID,i.ProductID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID
		Insert Into [sto].[ProductStock] 
			(stockid,productid,
				units,wstocon,wstoeti,wstoser,
				wstosnt,wstorep,wstorev,wstoaut,
				wretdev,wretsnv,wretdec,wretdes,
				wretfal,wreting,wretrdv,wretsnt)
			Select i.StockID,i.ProductID,
				Units=sum(i.Units),WStoCon=sum(i.WStoCon),
				WStoEti=sum(i.WStoEti),WStoSer=sum(i.WStoSer),
				WStoSnt=sum(i.WStoSnt),WStoRep=sum(i.WStoRep),
				WStoRev=sum(i.WStoRev),WStoAut=sum(i.WStoAut),
				WRetDev=sum(i.WRetDev),WRetSnv=sum(i.WRetSnv),
				WRetDec=sum(i.WRetDec),WRetDes=sum(i.WRetDes),
				WRetFal=sum(i.WRetFal),WRetIng=sum(i.WRetIng),
				WRetRdv=sum(i.WRetRdv),WRetSnt=sum(i.WRetSnt)
				From Inserted i
				Left Outer Join [sto].[ProductStock] p On
					i.StockID=p.StockID and i.ProductID=p.ProductID
				Where p.StockID is null
				Group By i.StockID,i.ProductID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdProdExpBatchs] On [sto].[ProdExpBatchs] For Delete
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductStock]
			Set Units=y.Units-z.Units,WStoAut=y.WStoAut-z.WStoAut,
				WStoCon=y.WStoCon-z.WStoCon,WStoEti=y.WStoEti-z.WStoEti,
				WStoSer=y.WStoSer-z.WStoSer,WStoSnt=y.WStoSnt-z.WStoSnt,
				WStoRep=y.WStoRep-z.WStoRep,WStoRev=y.WStoRev-z.WStoRev,
				WRetDev=y.WRetDev-z.WRetDev,WRetSnv=y.WRetSnv-z.WRetSnv,
				WRetDec=y.WRetDec-z.WRetDec,WRetDes=y.WRetDes-z.WRetDes,
				WRetFal=y.WRetFal-z.WRetFal,WRetIng=y.WRetIng-z.WRetIng,
				WRetRdv=y.WRetRdv-z.WRetRdv,WRetSnt=y.WRetSnt-z.WRetSnt,
				QtySAdj=y.QtySAdj-z.QtySAdj,
				QtySRes=y.QtySRes-z.QtySRes,QtySSeg=y.QtySSeg-z.QtySSeg,
				QtyPMan=y.QtyPMan+z.QtyPMan,QtyPAut=y.QtyPAut-z.QtyPAut
			From [sto].[ProductStock] y,
			(Select d.StockID,d.ProductID,
				Units=sum(d.Units),WStoAut=sum(d.WStoAut),
				WStoCon=sum(d.WStoCon),WStoEti=sum(d.WStoEti),
				WStoSer=sum(d.WStoSer),WStoSnt=sum(d.WStoSnt),
				WStoRep=sum(d.WStoRep),WStoRev=sum(d.WStoRev),
				WRetDev=sum(d.WRetDev),WRetSnv=sum(d.WRetSnv),
				WRetDec=sum(d.WRetDec),WRetDes=sum(d.WRetDes),
				WRetFal=sum(d.WRetFal),WRetIng=sum(d.WRetIng),
				WRetRdv=sum(d.WRetRdv),WRetSnt=sum(d.WRetSnt),
				QtySAdj=sum(d.QtySAdj),
				QtySRes=sum(d.QtySRes),QtySSeg=sum(d.QtySSeg),
				QtyPMan=sum(d.QtyPMan),QtyPAut=sum(d.QtyPAut)
				From Deleted d
				Group By d.StockID,d.ProductID) z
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

Create Trigger [sto].[fuProdExpBatchs] On [sto].[ProdExpBatchs] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(Units)
			Update [sto].[ProductStock]
				Set Units=y.Units+z.Units
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,Units=sum(i.Units-d.Units)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WStoAut)
			Update [sto].[ProductStock]
				Set WStoAut=y.WStoAut+z.WStoAut
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WStoAut=sum(i.WStoAut-d.WStoAut)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WStoCon)
			Update [sto].[ProductStock]
				Set WStoCon=y.WStoCon+z.WStoCon
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WStoCon=sum(i.WStoCon-d.WStoCon)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WStoEti)
			Update [sto].[ProductStock]
				Set WStoEti=y.WStoEti+z.WStoEti
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WStoEti=sum(i.WStoEti-d.WStoEti)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WStoSer)
			Update [sto].[ProductStock]
				Set WStoSer=y.WStoSer+z.WStoSer
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WStoSer=sum(i.WStoSer-d.WStoSer)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WStoSnt)
			Update [sto].[ProductStock]
				Set WStoSnt=y.WStoSnt+z.WStoSnt
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WStoSnt=sum(i.WStoSnt-d.WStoSnt)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WStoRep)
			Update [sto].[ProductStock]
				Set WStoRep=y.WStoRep+z.WStoRep
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WStoRep=sum(i.WStoRep-d.WStoRep)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WStoRev)
			Update [sto].[ProductStock]
				Set WStoRev=y.WStoRev+z.WStoRev
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WStoRev=sum(i.WStoRev-d.WStoRev)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetDev)
			Update [sto].[ProductStock]
				Set WRetDev=y.WRetDev+z.WRetDev
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetDev=sum(i.WRetDev-d.WRetDev)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetSnv)
			Update [sto].[ProductStock]
				Set WRetSnv=y.WRetSnv+z.WRetSnv
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetSnv=sum(i.WRetSnv-d.WRetSnv)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetDec)
			Update [sto].[ProductStock]
				Set WRetDec=y.WRetDec+z.WRetDec
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetDec=sum(i.WRetDec-d.WRetDec)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetDes)
			Update [sto].[ProductStock]
				Set WRetDes=y.WRetDes+z.WRetDes
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetDes=sum(i.WRetDes-d.WRetDes)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetFal)
			Update [sto].[ProductStock]
				Set WRetFal=y.WRetFal+z.WRetFal
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetFal=sum(i.WRetFal-d.WRetFal)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetIng)
			Update [sto].[ProductStock]
				Set WRetIng=y.WRetIng+z.WRetIng
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetIng=sum(i.WRetIng-d.WRetIng)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetRdv)
			Update [sto].[ProductStock]
				Set WRetRdv=y.WRetRdv+z.WRetRdv
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetRdv=sum(i.WRetRdv-d.WRetRdv)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetSnt)
			Update [sto].[ProductStock]
				Set WRetSnt=y.WRetSnt+z.WRetSnt
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetSnt=sum(i.WRetSnt-d.WRetSnt)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(QtySAdj)
			Update [sto].[ProductStock]
				Set QtySAdj=y.QtySAdj+z.QtySAdj
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,QtySAdj=sum(i.QtySAdj-d.QtySAdj)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(QtySRes)
			Update [sto].[ProductStock]
				Set QtySRes=y.QtySRes+z.QtySRes
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,QtySRes=sum(i.QtySRes-d.QtySRes)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(QtySSeg)
			Update [sto].[ProductStock]
				Set QtySSeg=y.QtySSeg+z.QtySSeg
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,QtySSeg=sum(i.QtySSeg-d.QtySSeg)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(QtyPMan)
			Update [sto].[ProductStock]
				Set QtyPMan=y.QtyPMan+z.QtyPMan
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,QtyPMan=sum(i.QtyPMan-d.QtyPMan)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(QtyPAut)
			Update [sto].[ProductStock]
				Set QtyPAut=y.QtyPAut+z.QtyPAut
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,QtyPAut=sum(i.QtyPAut-d.QtyPAut)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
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