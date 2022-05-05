Create Or Alter Trigger [sto].[fdInventories] On [sto].[Inventories] For Delete As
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

Create Or Alter Trigger [sto].[fuInventories] On [sto].[Inventories] For Update As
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

Create Or Alter Trigger [sto].[fiInventoriesDetail] On [sto].[InventoriesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WStoConID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WStoCon') -- CONTROL DE INGRESO
		Insert Into [sto].[Transactions]
			(StockID,WarehID,ProductID,BatchID,SerialID,Doc,DocID,Quantity,UpdDate,SNTInf)
			Select a.StockID,@WStoConID,
				i.ProductID,i.BatchID,0,a.DocTyp,i.DocID,i.QtyInv,a.CreDate,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Inventories] a On i.DocID=a.DocID
				Where a.StdID<>'R'
		Update [sto].[Inventories]
			Set StdID=z.StdID
			From [sto].[Inventories] y,
			(Select a.DocID,StdID=case 
					when sum(a.QtyInv)>sum(case when a.Controlled=0 then a.QtyIng else a.QtyInv end) then ' '
					else 'X' end
				From [sto].[InventoriesDetail] a
				Where a.DocID In (Select DocID From Inserted)
				Group By a.DocID) z
			Where y.DocID=z.DocID
				and y.StdID<>'A'
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [sto].[fdInventoriesDetail] On [sto].[InventoriesDetail] For Delete As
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

		Delete From [pro].[Batchs]
			From [pro].[Batchs] y,
			(Select a.BatchID
				From Deleted a
				Left Outer Join [sto].[Transactions] b On a.BatchID=b.BatchID
				Where b.BatchID is null
				Group By a.BatchID) z
			Where y.BatchID=z.BatchID

		Update [sto].[Inventories]
			Set StdID=z.StdID
			From [sto].[Inventories] y,
			(Select a.DocID,StdID=case 
					when sum(a.QtyInv)>sum(case when a.Controlled=0 then a.QtyIng else a.QtyInv end) then ' '
					else 'X' end
				From [sto].[InventoriesDetail] a
				Where a.DocID In (Select DocID From Deleted)
				Group By a.DocID) z
			Where y.DocID=z.DocID
				and y.StdID<>'A'
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [sto].[fuInventoriesDetail] On [sto].[InventoriesDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyInv)
			Begin
				Update [sto].[Transactions]
					Set Quantity=z.QtyInv
					From [sto].[Transactions] y,
					(Select	Doc='IN',DocID,ProductID,BatchID,QtyInv
						From Inserted Where QtyInv>QtyIng) z
					Where y.Doc=z.Doc and y.DocID=z.DocID
						and y.ProductID=z.ProductID
						and y.BatchID=z.BatchID
			End

		Update [sto].[Inventories]
			Set StdID=z.StdID
			From [sto].[Inventories] y,
			(Select a.DocID,StdID=case 
					when sum(a.QtyInv)>sum(case when a.Controlled=0 then a.QtyIng else a.QtyInv end) then ' '
					else 'X' end
				From [sto].[InventoriesDetail] a
				Where a.DocID In (Select DocID From Inserted)
				Group By a.DocID) z
			Where y.DocID=z.DocID
				and y.StdID<>'A'
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
