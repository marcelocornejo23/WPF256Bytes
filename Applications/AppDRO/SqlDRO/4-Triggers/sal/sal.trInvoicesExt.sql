IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiInvoicesDetail]'))
	Drop Trigger [sal].[fiInvoicesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdInvoicesDetail]'))
	Drop Trigger [sal].[fdInvoicesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiInvoicesExt]'))
	Drop Trigger [sal].[fiInvoicesExt]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdInvoicesExt]'))
	Drop Trigger [sal].[fdInvoicesExt]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuInvoicesExt]'))
	Drop Trigger [sal].[fuInvoicesExt]
GO

Create Trigger [sal].[fiInvoicesExt] On [sal].[Invoices] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[WorkOrders]
			Set UpdDate=z.UpdDate,UpdUser=z.UpdUser,
				PrnDate=case when y.PrepType=2 then z.UpdDate else y.PrnDate end,
				PrnUser=case when y.PrepType=2 then 'AUTOMATICO' else y.PrnUser end,
				PreDate=case when y.PrepType=2 then z.UpdDate else y.PreDate end,
				PreUser=case when y.PrepType=2 then 'AUTOMATICO' else y.PreUser end
			From [sal].[WorkOrders] y, Inserted z
			Where y.WorkID=z.WorkID								
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO


Create Trigger [sal].[fdInvoicesExt] On [sal].[Invoices] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[InvoicesDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[InvDesProds] Where DocID In 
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

Create Trigger [sal].[fuInvoicesExt] On [sal].[Invoices] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			If (Select Count(docid) From Inserted Where StdID='A')>0
				Begin
					Delete From [sto].[Transactions] Where Doc='FV' and DocID In
						(Select i.DocID From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Update [sal].[OrdersDetail] Set QtyInv=y.QtyInv-z.QtyInv
						From [sal].[OrdersDetail] y,
						(Select a.OrdID,a.ProductID,QtyInv=sum(a.Quantity)
							From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Left Outer Join [sal].[InvoicesDetail] a On i.DocID=a.DocID
							Where i.Doc='FC' and i.StdID='A' and d.StdID<>'A'
								and a.OrdID<>0 and a.DisID=0
								Group By a.OrdID,a.ProductID) z
						Where y.DocID=z.OrdID and y.ProductID=z.ProductID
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

Create Trigger [sal].[fiInvoicesDetail] On [sal].[InvoicesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,i.WarehID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.Quantity*-1
				From Inserted i
				Left Outer Join [sal].[Invoices] a On i.DocID=a.DocID
		Update [sal].[OrdersDetail] Set QtyInv=y.QtyInv+z.QtyInv
			From [sal].[OrdersDetail] y,
			(Select i.OrdID,i.ProductID,QtyInv=sum(i.Quantity)
				From Inserted i
				Left Outer Join [sal].[Invoices] a On i.DocID=a.DocID
				Where a.Doc='FC' and i.OrdID<>0 and i.DisID=0
				Group By i.OrdID,i.ProductID) z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
		Delete From [sal].[OrdersReserve] Where DocID In
			(Select OrdID From Inserted Where DisID=0 Group By OrdID)
		Update [sal].[DispatchNotes] Set StdID='X'
			From [sal].[DispatchNotes] Where DocID In 
			(Select DisID From Inserted Where DisID<>0 Group By DisID)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sal].[fdInvoicesDetail] On [sal].[InvoicesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d) z
			Where y.Doc='FV' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialID
		Update [sal].[OrdersDetail] Set QtyInv=y.QtyInv-z.QtyInv
			From [sal].[OrdersDetail] y,
			(Select d.OrdID,d.ProductID,QtyInv=sum(d.Quantity)
				From Deleted d
				Left Outer Join [sal].[Invoices] a On d.DocID=a.DocID
				Where a.Doc='FC' and d.OrdID<>0 and d.DisID=0
				Group By d.OrdID,d.ProductID) z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
		Update [sal].[DispatchNotes] Set StdID=' '
			From [sal].[DispatchNotes] Where DocID In 
			(Select DisID From Deleted Where DisID<>0 Group By DisID)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO