IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiDispatchNotesDetail]'))
	Drop Trigger [sal].[fiDispatchNotesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDispatchNotesDetail]'))
	Drop Trigger [sal].[fdDispatchNotesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiDispatchNotes]'))
	Drop Trigger [sal].[fiDispatchNotes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDispatchNotes]'))
	Drop Trigger [sal].[fdDispatchNotes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuDispatchNotes]'))
	Drop Trigger [sal].[fuDispatchNotes]
GO

Create Trigger [sal].[fiDispatchNotes] On [sal].[DispatchNotes] For Insert As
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

Create Trigger [sal].[fdDispatchNotes] On [sal].[DispatchNotes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[DispatchNotesDetail] Where DocID In 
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

Create Trigger [sal].[fuDispatchNotes] On [sal].[DispatchNotes] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			If (Select Count(docid) From Inserted Where StdID='A')>0
				Begin
					Delete From [sto].[Transactions] Where Doc='RV' and DocID In
						(Select i.DocID From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Update [sal].[OrdersDetail] Set QtyInv=y.QtyInv-z.QtyInv
						From [sal].[OrdersDetail] y,
						(Select a.OrdID,a.ProductID,QtyInv=sum(a.Quantity)
							From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Left Outer Join [sal].[DispatchNotesDetail] a On i.DocID=a.DocID
							Where i.StdID='A' and d.StdID<>'A'
							Group By a.OrdID,a.ProductID) z
						Where y.DocID=z.OrdID and y.ProductID=z.ProductID
				End
			Else
				Update [sal].[Invoices] Set StdID=z.StdID From [sal].[Invoices] y,
					(Select a.DocID,StdID=case when i.StdID='X' then ' ' else i.StdID end
						From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Left Outer Join [sal].[InvoicesDetail] a On i.DocID=a.DisID
						Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
						Where (i.StdID In ('D','V','W')) or (d.StdID In ('D','V','W'))
							and a.DocID is not null and b.StdID<>'A'
						Group By a.DocID,i.StdID) z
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

Create Trigger [sal].[fiDispatchNotesDetail] On [sal].[DispatchNotesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,UpdDate,Quantity,SNTInf,DocTyp,DocTypID)
			Select a.DocTyp,i.DocID,a.StockID,i.WarehID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.Quantity*-1,i.SNTInf,a.DocTyp,i.DocID
				From Inserted i
				Left Outer Join [sal].[DispatchNotes] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,i.WarehID,i.ProductID,i.BatchID,b.SerialID,
				a.CreDate,c.UnitItem*-1,i.SNTInf,a.DocTyp,i.DocID
				From Inserted i
				Left Outer Join [sal].[DispatchNotes] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Update [sal].[OrdersDetail] Set QtyInv=y.QtyInv+z.QtyInv
			From [sal].[OrdersDetail] y,
			(Select OrdID,ProductID,QtyInv=sum(Quantity)
				From Inserted Group By OrdID,ProductID) z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
		Delete From [sal].[OrdersReserve] Where DocID In
			(Select OrdID From Inserted Group By OrdID)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sal].[fdDispatchNotesDetail] On [sal].[DispatchNotesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d) z
			Where y.Doc='RV' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialID
		Update [sal].[OrdersDetail] Set QtyInv=y.QtyInv-z.QtyInv
			From [sal].[OrdersDetail] y,
			(Select OrdID,ProductID,QtyInv=sum(Quantity)
				From Deleted Group By OrdID,ProductID) z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO