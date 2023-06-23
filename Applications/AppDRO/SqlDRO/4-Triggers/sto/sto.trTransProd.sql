Create Or Alter Trigger [sto].[fdTransProd] On [sto].[TransProd] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[TransProdDetail] Where DocID In 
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

Create Or Alter Trigger [sto].[fuTransProd] On [sto].[TransProd] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='TP' and DocID In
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

Create Or Alter Trigger [sto].[fiTransProdDetail] On [sto].[TransProdDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,a.ProductID1,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.Quantity*-1
				From Inserted i
				Left Outer Join [sto].[TransProd] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,i.StockID,i.WarehID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,b.UnitItem*-1
				From Inserted i
				Left Outer Join [sto].[Transfers] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdSerials] b On i.PackID=b.PackID
				Where i.PackID<>0
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,a.WarehID,a.ProductID2,i.BatchID,
				a.SerialID,PackID=0,DateAdd(s,1,a.CreDate),i.Quantity*y.Units/z.Units
				From Inserted i
				Left Outer Join [sto].[TransProd] a On i.DocID=a.DocID
				Left Outer Join [pro].[Products] y On a.ProductID1=y.ProductID
				Left Outer Join [pro].[Products] z On a.ProductID2=z.ProductID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,a.WarehID,i.ProductID,i.BatchID,
				b.SerialID,PackID=0,a.CreDate,b.UnitItem*-1*y.Units/z.Units
				From Inserted i
				Left Outer Join [sto].[Transfers] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[Products] y On a.ProductID1=y.ProductID
				Left Outer Join [pro].[Products] z On a.ProductID2=z.ProductID
				Where i.PackID<>0
		Update [pro].[ProdSerials] Set ProductID=z.ProductID,Active=1
			From [pro].[ProdSerials] y,
			(Select SerialID=i.SerialID,ProductID=a.ProductID2 
				From Inserted i
				Left Outer Join [sto].[TransProd] a On i.DocID=a.DocID
				Where i.PackID=0 and i.SerialID>0
			Union
			Select SerialID=b.SerialID,ProductID=a.ProductID2 
				From Inserted i
				Left Outer Join [sto].[Transfers] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdSerials] b On i.PackID=b.PackID
				Where i.PackID<>0) z
			Where y.SerialID=z.SerialID
		Update [pro].[ProdPacks] Set Active=0
			Where PackID In (Select PackID From Inserted Where PackID>0)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [sto].[fdTransProdDetail] On [sto].[TransProdDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d) z
			Where y.Doc='TP' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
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

