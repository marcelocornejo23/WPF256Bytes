
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdInventories]'))
	Drop Trigger [sto].[fdInventories]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuInventories]'))
	Drop Trigger [sto].[fuInventories]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiInventoriesDetail]'))
	Drop Trigger [sto].[fiInventoriesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdInventoriesDetail]'))
	Drop Trigger [sto].[fdInventoriesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuInventoriesDetail]'))
	Drop Trigger [sto].[fuInventoriesDetail]
GO


Create Trigger [sto].[fdInventories] On [sto].[Inventories] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[InventoriesDetail] Where DocID In 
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

Create Trigger [sto].[fuInventories] On [sto].[Inventories] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='IN' and DocID In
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

Create Trigger [sto].[fiInventoriesDetail] On [sto].[InventoriesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WarehID tinyint=1 -- CONTROL DE INGRESO
		Insert Into [sto].[Transactions]
			(StockID,WarehID,ProductID,BatchID,SerialID,Doc,DocID,Quantity,UpdDate,SNTInf)
			Select a.StockID,@WarehID,
				i.ProductID,i.BatchID,0,a.DocTyp,i.DocID,i.QtyInv,a.CreDate,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Inventories] a On i.DocID=a.DocID
				Where a.StdID<>'R'
		Update [sto].[Inventories]
			Set StdID=z.StdID
			From [sto].[Inventories] y,
			(Select a.DocID,StdID=case when sum(a.QtyInv)>sum(case 
					when b.Serialized=1 then a.QtySer else a.QtyInv end)
				then ' ' else 'X' end
				From [sto].[InventoriesDetail] a
				Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
				Where a.DocID In (Select DocID From Inserted)
				Group By a.DocID) z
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

Create Trigger [sto].[fdInventoriesDetail] On [sto].[InventoriesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	DocID,ProductID,BatchID	From Deleted) z
			Where y.Doc='IN' and y.DocID=z.DocID and 
				y.ProductID=z.ProductID	and y.BatchID=z.BatchID

		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	DocID,ProductID,BatchID	From Deleted) z
			Where y.DocTyp='IN' and y.DocTypID=z.DocID and 
				y.ProductID=z.ProductID	and y.BatchID=z.BatchID

		Update [sto].[Inventories]
			Set StdID=z.StdID
			From [sto].[Inventories] y,
			(Select a.DocID,StdID=case when sum(a.QtyInv)>sum(case 
				when b.Serialized=1 then a.QtySer else a.QtyInv end)
				then ' ' else 'X' end
				From [sto].[InventoriesDetail] a
				Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
				Where a.DocID In (Select DocID From Deleted)
				Group By a.DocID) z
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

Create Trigger [sto].[fuInventoriesDetail] On [sto].[InventoriesDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyInv)
			Begin
				Update [sto].[Transactions]
					Set Quantity=z.QtyInv
					From [sto].[Transactions] y,
					(Select	Doc='IN',DocID,ProductID,BatchID,QtyInv
						From Inserted Where QtyInv>QtySer) z
					Where y.Doc=z.Doc and y.DocID=z.DocID
						and y.ProductID=z.ProductID
						and y.BatchID=z.BatchID
			End

		If UpDate(Controlled)
			Begin
				Delete From [sto].[Transactions] 
					From [sto].[Transactions] y,
					(Select	DocID,ProductID,BatchID
						From Inserted 
						Where Controlled=0
						Group By DocID,ProductID,BatchID) z
					Where y.Doc='CI' and y.DocID=z.DocID and 
						y.ProductID=z.ProductID	and y.BatchID=z.BatchID
				Declare @WStoCon tinyint=01 -- CONTROL DE INGRESO
				Declare @WStoRet tinyint=14 -- INGRESO RETENIDO
				Declare @WStoEti tinyint=02	-- ETIQUETADO
				Declare @WStoSer tinyint=03 -- SERIALIZADO
				Declare @WStoMan tinyint=07 -- DISTRIBUCION
				Insert Into [sto].[Transactions]
					(StockID,ProductID,BatchID,Doc,DocID,Quantity,UpdDate,SNTInf,DocTyp,DocTypID,WarehID)
					Select a.StockID,i.ProductID,i.BatchID,'CI',
						i.DocID,i.QtyInv*-1,i.ConDate,i.SNTInf,'IN',i.DocID,@WStoCon
						From Inserted i 
						Left Outer Join [sto].[Inventories] a On i.DocID=a.DocID
						Where i.Controlled=1
				Insert Into [sto].[Transactions]
					(StockID,ProductID,BatchID,Doc,DocID,Quantity,UpdDate,SNTInf,DocTyp,DocTypID,WarehID)
					Select a.StockID,i.ProductID,i.BatchID,'CI',
						i.DocID,i.QtyInv,DateAdd(s,1,i.ConDate),i.SNTInf,'IN',i.DocID,
						case when i.Retained=1 then @WStoRet
							when i.Labelled=1 then @WStoEti
							when i.Serialized=1 then @WStoSer else @WStoMan end
						From Inserted i 
						Left Outer Join [sto].[Inventories] a On i.DocID=a.DocID
						Where i.Controlled=1
			End

		Update [sto].[Inventories]
			Set StdID=z.StdID
			From [sto].[Inventories] y,
			(Select a.DocID,StdID=case when sum(a.QtyInv)>sum(case 
 					when b.Serialized=1 then a.QtySer else a.QtyInv end)
				then ' ' else 'X' end
				From [sto].[InventoriesDetail] a
				Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
				Where a.DocID In (Select DocID From Inserted)
				Group By a.DocID) z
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