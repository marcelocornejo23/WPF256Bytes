Create Or Alter Trigger [pur].[fiReceivings] On [pur].[Receivings] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[DispatchNotes]
			(SupplierID,DocLet,DocPto,DocNum)
			Select i.SupplierID,i.RemLet,i.RemPto,i.RemNum
				From Inserted i
				Left Outer Join [pur].[DispatchNotes] r On i.SupplierID=r.SupplierID
					and i.RemLet=r.DocLet and i.RemPto=r.DocPto and i.RemNum=r.DocNum
				Where i.RemNum>0 and i.StdID<>'A' and r.DocID is null
				Group By i.SupplierID,i.RemLet,i.RemPto,i.RemNum
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [pur].[fdReceivings] On [pur].[Receivings] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[ReceivingsDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[OrdersCancel] Where DocID In
			(Select docid From Deleted)	
		Delete From [sal].[SegOrders] Where DocID In
			(Select docid From Deleted)		
		Delete From [pur].[DispatchNotes] Where DocID in
			(Select a.DocID
				From Deleted a
				Left Outer Join [pur].[DispatchNotes] b On a.SupplierID=b.SupplierID
					and a.RemLet=b.DocLet and a.RemPto=b.DocPto and a.RemNum=b.DocNum
				Left Outer Join [pur].[Receivings] c On a.SupplierID=c.SupplierID
					and a.RemLet=c.RemLet and a.RemPto=c.RemPto and a.RemNum=c.RemNum
					and a.DocID<>c.DocID
				Where c.DocID is null)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [pur].[fuReceivings] On [pur].[Receivings] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StockID)
			Begin
				Update [sto].[Transactions]
					Set StockID=z.StockID
					From [sto].[Transactions] y,
					(Select DocID,StockID From Inserted) z
					Where y.Doc='IC' and y.DocID=z.DocID
			End
		If Update(StdID)
			Begin
				Delete From [pur].[OrdersCancel] Where DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
				Delete From [sal].[SegOrders] Where DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
				Delete From [sto].[Transactions] Where Doc='IC' and DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
				Delete From [sto].[Transactions] Where DocTyp='IC' and DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
				Delete From [pur].[DispatchNotes] Where DocID in
					(Select i.DocID 
						From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Left Outer Join [pur].[DispatchNotes] b On i.SupplierID=b.SupplierID
							and i.RemLet=b.DocLet and i.RemPto=b.DocPto and i.RemNum=b.DocNum
						Left Outer Join [pur].[Receivings] c On i.SupplierID=c.SupplierID
							and i.RemLet=c.RemLet and i.RemPto=c.RemPto and i.RemNum=c.RemNum
							and i.DocID<>c.DocID
						Where i.StdID='A' and d.StdID<>'A' and c.DocID is null)
			End
		If Update(RemLet) or Update(RemPto) or Update(RemNum) or Update(SupplierID)
			Update [pur].[DispatchNotes]
				Set SupplierID=z.SupplierID,DocLet=z.RemLet,
					DocPto=z.RemPto,DocNum=z.RemNum
				From [pur].[DispatchNotes] y,
				(Select r.DocID,i.RemLet,i.RemPto,i.RemNum,i.SupplierID
					From Inserted i
					Left Outer Join Deleted d On i.DocID=d.DocID
					Left Outer Join [pur].[DispatchNotes] r On 
						d.SupplierID=r.SupplierID and d.RemLet=r.DocLet
						and d.RemPto=r.DocPto and d.RemNum=r.DocNum) z
				Where y.DocID=z.DocID
		If Update(InvLet) or Update(InvPto) or Update(InvNum) 
			or Update(SupplierID) or Update(SuppPayID)
			Update [pur].[Invoices]
				Set DocLet=z.InvLet,DocPto=z.InvPto,DocNum=z.InvNum,
					SupplierID=z.SupplierID,SuppPayID=z.SuppPayID
				From [pur].[Invoices] y,
				(Select r.DocID,i.InvLet,i.InvPto,i.InvNum,
					i.SupplierID,i.SuppPayID
					From Inserted i
					Left Outer Join Deleted d On i.DocID=d.DocID
					Left Outer Join [pur].[Invoices] r On 
						d.SupplierID=r.SupplierID and d.DocDate=r.DocDate
						and d.InvPto=r.DocPto and d.InvNum=r.DocNum) z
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


Create Or Alter Trigger [pur].[fiReceivingsDetail] On [pur].[ReceivingsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Declare @WStoConID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WStoCon') -- CONTROL DE INGRESO
	Begin Try
		Insert Into [sto].[Transactions]
			(StockID,WarehID,ProductID,BatchID,Doc,DocID,Quantity,UpdDate,SNTInf)
			Select a.StockID,@WStoConID,i.ProductID,i.BatchID,a.DocTyp,i.DocID,
				i.QtyRem,a.CreDate,i.SNTInf
				From Inserted i
				Left Outer Join [pur].[Receivings] a On i.DocID=a.DocID
				Where a.StdID<>'R'
		Update [pur].[Receivings]
			Set StdID=z.StdID
			From [pur].[Receivings] y,
			(Select a.DocID,StdID=case 
					when sum(a.QtyRem)>Sum(a.QtyIng) then ' '
					when sum(a.QtyIng)>sum(case 
					when b.SntInf=1 then a.QtySnt 
					when b.Serialized=1 then a.QtySer else a.QtyIng end)
				then ' ' else 'X' end
				From [pur].[ReceivingsDetail] a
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

Create Or Alter Trigger [pur].[fdReceivingsDetail] On [pur].[ReceivingsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	DocID,ProductID,BatchID
				From Deleted
				Group By DocID,ProductID,BatchID) z
			Where y.Doc='IC' and y.DocID=z.DocID and 
				y.ProductID=z.ProductID	and y.BatchID=z.BatchID

		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	DocID,ProductID,BatchID
				From Deleted
				Group By DocID,ProductID,BatchID) z
			Where y.DocTyp='IC' and y.DocTypID=z.DocID and 
				y.ProductID=z.ProductID	and y.BatchID=z.BatchID

		Update [pur].[Receivings]
			Set StdID=z.StdID
			From [pur].[Receivings] y,
			(Select a.DocID,StdID=case 
					when sum(a.QtyRem)>Sum(a.QtyIng) then ' '
					when sum(a.QtyIng)>sum(case 
					when b.SntInf=1 then a.QtySnt 
					when b.Serialized=1 then a.QtySer else a.QtyIng end)
				then ' ' else 'X' end
				From [pur].[ReceivingsDetail] a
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

Create Or Alter Trigger [pur].[fuReceivingsDetail] On [pur].[ReceivingsDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyRem)
			Begin
				Update [sto].[Transactions]
					Set Quantity=z.QtyRem
					From [sto].[Transactions] y,
					(Select	Doc='IC',DocID,ProductID,BatchID,QtyRem
						From Inserted) z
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
				Declare @WStoConID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WStoCon') -- CONTROL DE INGRESO
				Declare @WRetIngID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WRetIng') -- INGRESO RETENIDO
				Declare @WStoManID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WStoMan') -- DISTRIBUCION
				Insert Into [sto].[Transactions]
					(StockID,ProductID,BatchID,Doc,DocID,Quantity,UpdDate,DocTyp,DocTypID,WarehID,SNTInf)
					Select a.StockID,i.ProductID,i.BatchID,'CI',
						i.DocID,i.QtyRem*-1,i.ConDate,'IC',i.DocID,@WStoConID,i.SNTInf
						From Inserted i 
						Left Outer Join Deleted d On i.DocID=d.DocID
							and i.ProductID=d.ProductID
							and i.BatchID=d.BatchID
						Left Outer Join [pur].[Receivings] a On i.DocID=a.DocID
						Where i.Controlled=1 and d.Controlled=0 and i.Serialized=0
				Insert Into [sto].[Transactions]
					(StockID,ProductID,BatchID,Doc,DocID,Quantity,UpdDate,DocTyp,DocTypID,WarehID,SNTInf)
					Select a.StockID,i.ProductID,i.BatchID,'CI',
						i.DocID,i.QtyIng,DateAdd(s,1,i.ConDate),'IC',i.DocID,
						case when i.Retained=1 then @WRetIngID else @WStoManID end,i.SNTInf
						From Inserted i 
						Left Outer Join Deleted d On i.DocID=d.DocID
							and i.ProductID=d.ProductID
							and i.BatchID=d.BatchID
						Left Outer Join [pur].[Receivings] a On i.DocID=a.DocID
						Where i.Controlled=1 and d.Controlled=0 and i.Serialized=0
			End

		Update [pur].[Receivings]
			Set StdID=z.StdID
			From [pur].[Receivings] y,
			(Select a.DocID,StdID=case 
					when sum(a.QtyRem)>Sum(a.QtyIng) then ' '
					when sum(a.QtyIng)>sum(case 
					when b.SntInf=1 then a.QtySnt 
					when b.Serialized=1 then a.QtySer else a.QtyIng end)
				then ' ' else 'X' end
				From [pur].[ReceivingsDetail] a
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

