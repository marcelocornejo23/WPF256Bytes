IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdCustomers]'))
	Drop Trigger [sal].[fdCustomers]
GO

Create Trigger [sal].[fdCustomers] On [sal].[Customers] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[FacTypeCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [sal].[AdmDocCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [acc].[PercepcionesIBCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [acc].[TaxesCust] Where CustomerID In 
			(Select CustomerID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevolutions]'))
	Drop Trigger [sal].[fdDevolutions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuDevolutions]'))
	Drop Trigger [sal].[fuDevolutions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiDevolutionsDetail]'))
	Drop Trigger [sal].[fiDevolutionsDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevolutionsDetail]'))
	Drop Trigger [sal].[fdDevolutionsDetail]
GO

Create Trigger [sal].[fdDevolutions] On [sal].[Devolutions] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[DevolutionsDetail] Where DocID In 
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

Create Trigger [sal].[fuDevolutions] On [sal].[Devolutions] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Movements] Where Doc='DV' and DocID In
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

Create Trigger [sal].[fiDevolutionsDetail] On [sal].[DevolutionsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WRetDevID int=(Select WareHID From [sto].[WareHouses] Where ColName='WRetDev')
		Declare @WStoManID int=(Select WareHID From [sto].[WareHouses] Where ColName='WStoMan')
		Declare @WStoRevID int=(Select WareHID From [sto].[WareHouses] Where ColName='WStoRev')
		Declare @WRetRdvID int=(Select WareHID From [sto].[WareHouses] Where ColName='WRetRdv')
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,@WRetDevID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.QtyDev*-1 From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyApp>0
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,@WStoManID,i.ProductID,i.BatchID,i.SerialID,
				DateAdd(s,1,a.CreDate),i.QtyApp From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyApp>0
			Union
			Select a.DocTyp,i.DocID,a.StockID,@WStoRevID,i.ProductID,i.BatchID,i.SerialID,
				DateAdd(s,1,a.CreDate),i.QtyRev	From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyRev>0
			Union
			Select a.DocTyp,i.DocID,a.StockID,@WRetRdvID,i.ProductID,i.BatchID,i.SerialID,
				DateAdd(s,1,a.CreDate),i.QtyRdv	From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyRdv>0
		Insert Into [sal].[DevOrdersCancel] 
			(OrdID,Doc,DocID,ProductID,BatchID,SerialID,QtyRdv,QtyApp,QtyDev)
			Select a.OrdID,a.DocTyp,i.DocID,i.ProductID,i.BatchID,i.SerialPD,
				i.QtyRdv,i.QtyApp+i.QtyRev,(i.QtyRdv+i.QtyApp+i.QtyRev)*-1
				From Inserted i
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sal].[fdDevolutionsDetail] On [sal].[DevolutionsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d) z
			Where y.Doc='DV' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialID
		Delete From [sal].[DevOrdersCancel] 
			From [sal].[DevOrdersCancel] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialPD
				From Deleted d
				Group By d.DocID,d.ProductID,d.BatchID,d.SerialPD) z
			Where y.Doc='DV' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialPD
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiDevOrdersCancel]'))
	Drop Trigger [sal].[fiDevOrdersCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevOrdersCancel]'))
	Drop Trigger [sal].[fdDevOrdersCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuDevOrdersDetail]'))
	Drop Trigger [sal].[fuDevOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevOrders]'))
	Drop Trigger [sal].[fdDevOrders]
GO

Create Trigger [sal].[fdDevOrders] On [sal].[DevOrders] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[DevOrdersDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[DevOrdersCancel] Where DocID In 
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

Create Trigger [sal].[fuDevOrdersDetail] On [sal].[DevOrdersDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyRdv) Or Update(QtySnv) or Update(QtyDev) or Update(QtyApp)
			Begin
				Update [sal].[DevOrders] 
					Set StdID=z.StdID
					From [sal].[DevOrders] y,
					(Select DocID,StdID=case when sum(QtyOrd)>sum(QtyRdv+QtySnv+QtyDev+QtyApp) then ' ' 
						when sum(QtyOrd)=sum(QtyRdv+QtySnv+QtyDev) then 'T'
						else 'X' end
						From [sal].[DevOrdersDetail] 
						Where DocID In (Select DocID From Inserted Group By DocID)
						Group By DocID) z
					Where y.DocID=z.DocID and y.StdID<>'A'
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

Create Trigger [sal].[fiDevOrdersCancel] On [sal].[DevOrdersCancel] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[DevOrdersDetail]
			Set QtyRdv=y.QtyRdv+z.QtyRdv,QtySnv=y.QtySnv+z.QtySnv,
				QtyDev=y.QtyDev+z.QtyDev,QtyApp=y.QtyApp+z.QtyApp
			From [sal].[DevOrdersDetail] y,Inserted z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sal].[fdDevOrdersCancel] On [sal].[DevOrdersCancel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[DevOrdersDetail]
			Set QtyRdv=y.QtyRdv-z.QtyRdv,QtySnv=y.QtySnv-z.QtySnv,
				QtyDev=y.QtyDev-z.QtyDev,QtyApp=y.QtyApp-z.QtyApp
			From [sal].[DevOrdersDetail] y,Deleted z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevReceivings]'))
	Drop Trigger [sal].[fdDevReceivings]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuDevReceivings]'))
	Drop Trigger [sal].[fuDevReceivings]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiDevReceivingsDetail]'))
	Drop Trigger [sal].[fiDevReceivingsDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevReceivingsDetail]'))
	Drop Trigger [sal].[fdDevReceivingsDetail]
GO

Create Trigger [sal].[idDevReceivings] On [sal].[DevReceivings] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[DevReceivingsDetail] Where DocID In 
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

Create Trigger [sal].[fuDevReceivings] On [sal].[DevReceivings] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Movements] Where Doc='ID' and DocID In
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

Create Trigger [sal].[fiDevReceivingsDetail] On [sal].[DevReceivingsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WRetDevID int=(Select WareHID From [sto].[WareHouses] Where ColName='WRetDev')
		Declare @WRetSnvID int=(Select WareHID From [sto].[WareHouses] Where ColName='WRetSnv')
		Declare @WRetRdvID int=(Select WareHID From [sto].[WareHouses] Where ColName='WRetRdv')
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,@WRetDevID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.QtyDev	From Inserted i 
				Left Outer Join [sal].[DevReceivings] a On i.DocID=a.DocID
				Where i.QtyDev>0
			Union
			Select a.DocTyp,i.DocID,a.StockID,@WRetSnvID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.QtySnv	From Inserted i 
				Left Outer Join [sal].[DevReceivings] a On i.DocID=a.DocID
				Where i.QtySnv>0
			Union
			Select a.DocTyp,i.DocID,a.StockID,@WRetRdvID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.QtyRdv	From Inserted i 
				Left Outer Join [sal].[DevReceivings] a On i.DocID=a.DocID
				Where i.QtyRdv>0
		Insert Into [sal].[DevOrdersCancel] 
			(OrdID,Doc,DocID,ProductID,BatchID,SerialID,QtyRdv,QtySnv,QtyDev)
			Select a.OrdID,a.DocTyp,i.DocID,i.ProductID,i.BatchID,i.SerialPD,
				i.QtyRdv,i.QtySnv,i.QtyDev
				From Inserted i
				Left Outer Join [sal].[DevReceivings] a On i.DocID=a.DocID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sal].[fdDevReceivingsDetail] On [sal].[DevReceivingsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d) z
			Where y.Doc='ID' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialID
		Delete From [sal].[DevOrdersCancel] 
			From [sal].[DevOrdersCancel] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialPD
				From Deleted d
				Group By d.DocID,d.ProductID,d.BatchID,d.SerialPD) z
			Where y.Doc='ID' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialPD
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevRejected]'))
	Drop Trigger [sal].[fdDevRejected]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuDevRejected]'))
	Drop Trigger [sal].[fuDevRejected]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiDevRejectedDetail]'))
	Drop Trigger [sal].[fiDevRejectedDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevRejectedDetail]'))
	Drop Trigger [sal].[fdDevRejectedDetail]
GO

Create Trigger [sal].[fdDevRejected] On [sal].[DevRejected] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[DevRejectedDetail] Where DocID In 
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

Create Trigger [sal].[fuDevRejected] On [sal].[DevRejected] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Movements] Where Doc='RD' and DocID In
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

Create Trigger [sal].[fiDevRejectedDetail] On [sal].[DevRejectedDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WareHID int=(Select WareHID From [sto].[WareHouses] Where ColName='WRetRdv')
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,@WareHID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.Quantity*-1 From Inserted i 
				Left Outer Join [sal].[DevRejected] a On i.DocID=a.DocID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sal].[fdDevRejectedDetail] On [sal].[DevRejectedDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d) z
			Where y.Doc='RD' and y.DocID=z.DocID 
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
					Delete From [sto].[Movements] Where Doc='RV' and DocID In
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
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.Quantity*-1
				From Inserted i
				Left Outer Join [sal].[DispatchNotes] a On i.DocID=a.DocID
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
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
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

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdFacTypes]'))
	Drop Trigger [sal].[fdFacTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuFacTypes]'))
	Drop Trigger [sal].[fuFacTypes]
GO

Create Trigger [sal].[fuFacTypes] On [sal].[FacTypes] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(Active)
			Begin
				Update [sal].[FacTypeCust]
					Set Active=0
					From [sal].[FacTypeCust]
					Where FacTypeID In
						(Select FacTypeID From Inserted Where Active=0)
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

Create Trigger [sal].[fdFacTypes] On [sal].[FacTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[FacTypeCust] Where FacTypeID In 
			(Select FacTypeID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiInvoicesDetail]'))
	Drop Trigger [sal].[fiInvoicesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdInvoicesDetail]'))
	Drop Trigger [sal].[fdInvoicesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiInvoices]'))
	Drop Trigger [sal].[fiInvoices]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdInvoices]'))
	Drop Trigger [sal].[fdInvoices]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuInvoices]'))
	Drop Trigger [sal].[fuInvoices]
GO

Create Trigger [sal].[fiInvoices] On [sal].[Invoices] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sal].[Accounts]
			(doc,docid,invtypeid,docdate,expdate,CustomerID,amountdoc)
			Select Doc+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,invtypeid,docdate,expdate,CustPayID,amount	
				From Inserted Where StdID<>'A'	 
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

Create Trigger [sal].[fdInvoices] On [sal].[Invoices] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [gen].[Documents] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[Accounts] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[AccRel] Where DocIDD In 
			(Select docid From Deleted)
		Delete From [sal].[AccRel] Where DocIDC In 
			(Select docid From Deleted)		
		Delete From [acc].[TaxBook] Where DocID In 
			(Select docid From Deleted)		
		Delete From [acc].[Entries] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[InvDesDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[InvDesCheck] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[InvoicesDetail] Where DocID In 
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

Create Trigger [sal].[fuInvoices] On [sal].[Invoices] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(Doc) OR Update(DocPto) OR Update(DocNum) OR Update(CustomerID)		
			OR Update(DocDate) OR Update(ExpDate)
			Begin
				Update [gen].[Documents]
					Set Doc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2)
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [sal].[Accounts]
					Set Doc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						DocDate=i.DocDate,ExpDate=i.ExpDate
					From [sal].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
				Update [sal].[AccRel]
					Set DocD=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [sal].[AccRel] a, Inserted i
					Where a.DocIDD=i.DocID	
				Update [sal].[AccRel]
					Set DocC=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [sal].[AccRel] a, Inserted i
					Where a.DocIDC=i.DocID		
				Update [acc].[Entries]
					Set EntDesc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)+
						' ('+Right('00000'+Convert(varchar(5),CustomerID),5)+') '+i.CustomerName,
						EntDate=i.DocDate
					From [acc].[Entries] a,(Select y.DocID,y.Doc,y.DocLet,y.DocPto,y.DocNum,
						y.DocDate,y.CustomerID,CustomerName=isnull(z.Name,'') From Inserted y
						Left Outer Join [sal].[Customers] z On y.CustomerID=z.CustomerID) i
					Where a.DocID=i.DocID																	
			End
		If Update(InvTypeID) or Update(CustPayID)
			Begin
				Update [sal].[Accounts]
					Set InvTypeID=i.InvTypeID,CustomerID=i.CustPayID
					From [sal].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
			End
		If Update(StdID) or Update(StdCauseID) or Update(StdNote) or Update(StdWFlowID)
			Begin
				Insert Into [gen].[DocStates]
					(DocTyp,DocID,StdID,StdCauseID,StdNote,StdWFlowID,UpdUser,UpdDate)
					Select i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
						From Inserted i
						Left Outer Join Deleted d On i.DocID<>d.DocID
						Where i.UpdDate<>d.UpdDate OR d.UpdDate is Null
						Group By i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
			End
		If Update(StdID)
			If (Select Count(docid) From Inserted Where StdID='A')>0
				Begin
					Delete From [sal].[Accounts] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [sal].[AccRel] Where DocIDD In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [sal].[AccRel] Where DocIDC In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [acc].[TaxBook] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')	
					Update [acc].[Entries]
						Set StdID='A'
						From [acc].[Entries]
						Where DocID in 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [sto].[Movements] Where Doc='FV' and DocID In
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
		If Update(DocDate) or Update(ExpDate)
			Begin
				Update [sal].[Accounts] 
					Set DocDate=i.DocDate,ExpDate=i.ExpDate
					From [sal].[Accounts] a,
					(Select DocID,DocDate,ExpDate From inserted) i
					Where a.DocID=i.DocID
				Update [acc].[Entries] 
					Set EntDate=i.DocDate,CreDate=i.DocDate
					From [acc].[Entries] a,
					(Select DocID,DocDate From inserted) i
					Where a.DocID=i.DocID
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
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,i.SerialID,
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
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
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

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdInvTypes]'))
	Drop Trigger [sal].[fdInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[idInvTypes]'))
	Drop Trigger [sal].[idInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiInvTypes]'))
	Drop Trigger [sal].[fiInvTypes]
GO

--Create Trigger [sal].[fiInvTypes] On [sal].[InvTypes] For Insert
--As
--Begin
--	Set Xact_Abort, NoCount On
--	Begin Try
--		Insert Into [sal].[FacTypes]
--			(Name,InvTypeID,Active,UpdUser,UpdDate)
--			Select rtrim(Name)+' GENERAL',InvTypeID,Active,CreUser,CreDate
--				From Inserted
--	End Try
--	Begin Catch
--		If @@Trancount>0 Rollback Transaction
--		Declare @ErrorID int,@RaisError bit=0
--		Exec [dbo].[uspErrorLog] @ErrorID Output
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
--	End Catch
--End
--GO

Create Trigger [sal].[idInvTypes] On [sal].[InvTypes] Instead Of Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If (Select IsNull(Count(InvTypeID),0) From [sal].[Orders]
				Where InvTypeID In (Select InvTypeID From Deleted))=0
			and
			(Select IsNull(Count(InvTypeID),0) From [sal].[Invoices]
				Where InvTypeID In (Select InvTypeID From Deleted))=0
			Delete [sal].[InvTypes] Where InvTypeID In
				(Select InvTypeID From Deleted)
		Else
			RaisError('No Pueden Eliminarse Tipos de Ventas Que Hayan Sido Utilizados',12,1)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdInvTypes] On [sal].[InvTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[FacTypes] Where InvTypeID In 
			(Select InvTypeID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiOrdersProcess]'))
	Drop Trigger [sal].[fiOrdersProcess]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdOrdersProcess]'))
	Drop Trigger [sal].[fdOrdersProcess]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiOrdersReserve]'))
	Drop Trigger [sal].[fiOrdersReserve]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdOrdersReserve]'))
	Drop Trigger [sal].[fdOrdersReserve]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiOrdersDetail]'))
	Drop Trigger [sal].[fiOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdOrdersDetail]'))
	Drop Trigger [sal].[fdOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuOrdersDetail]'))
	Drop Trigger [sal].[fuOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdOrders]'))
	Drop Trigger [sal].[fdOrders]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuOrders]'))
	Drop Trigger [sal].[fuOrders]
GO

Create Trigger [sal].[fdOrders] On [sal].[Orders] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductStock] 
			Set QtySOrd=y.QtySOrd-z.QtySOrd
			From [sto].[ProductStock]  y,
			(Select d.StockID,p.ProductID,QtySOrd=p.QtyOrd-p.QtyInv
				From Deleted d
				Left Outer Join [sal].[OrdersDetail] p On d.DocID=p.DocID
				Where d.StdID<>'A') z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID
		-- borrar recetas si el pedido borrado es el unico vinculado a la misma
		Delete From [sal].[OrdersProcess] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[OrdersReserve] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[OrdersDetail] Where DocID In 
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

Create Trigger [sal].[fuOrders] On [sal].[Orders] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sal].[OrdersProcess] Where DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
				Delete From [sal].[OrdersReserve] Where DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
				Update [sto].[ProductStock] Set QtySOrd=y.QtySOrd-z.QtySOrd
					From [sto].[ProductStock] y,
					(Select i.StockID,a.ProductID,QtySOrd=sum(a.QtyOrd-a.QtyInv)
						From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Left Outer Join [sal].[OrdersDetail] a On i.DocID=a.DocID
						Where i.StdID='A' and d.StdID<>'A'
						Group By i.StockID,a.ProductID) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID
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

Create Trigger [sal].[fiOrdersDetail] On [sal].[OrdersDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductStock] 
			Set QtySOrd=y.QtySOrd+(z.QtyOrd-z.QtyInv)
			From [sto].[ProductStock] y,Inserted z
			Left Outer Join [sal].[Orders] a On z.DocID=a.DocID
			Where y.StockID=a.StockID and y.ProductID=z.ProductID
		Insert Into [sto].[ProductStock]
			(StockID,ProductID,QtySOrd)
			Select a.StockID,i.ProductID,QtySOrd=sum(i.QtyOrd-i.QtyInv)
				From Inserted i 
				Left Outer Join [sal].[Orders] a On i.DocID=a.DocID
				Left Outer Join [sto].[ProductStock] b On 
					a.StockID=b.StockID and i.ProductID=b.ProductID
				Where b.ProductID is null
				Group By a.StockID,i.ProductID
		Update [sal].[Orders]
			Set ColdType=z.ColdType,Fragile=z.Fragile
			From [sal].[Orders] y,
			(Select i.DocID,ColdType=case 
				when sum(case when a.CTempID=1 then i.QtyOrd else 0 end)=sum(i.QtyOrd) then 1
				when sum(case when a.CTempID=2 then i.QtyOrd else 0 end)=sum(i.QtyOrd) then 2
				when sum(case when a.CTempID>2 then i.QtyOrd else 0 end)=sum(i.QtyOrd) then 3
				else 4 end,
				Fragile=case when sum(case when a.Fragile=1 then i.QtyOrd else 0 end)>0 then 1 
				else 0 end
				From Inserted i
				Left Outer Join [pro].[Products] a On i.ProductID=a.ProductID
				Group By i.DocID) z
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

Create Trigger [sal].[fdOrdersDetail] On [sal].[OrdersDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductStock] 
			Set QtySOrd=QtySOrd-+(d.QtyOrd-d.QtyInv)
			From [sto].[ProductStock] p,Deleted d
			Left Outer Join [sal].[Orders] o On d.DocID=o.DocID
			Where p.StockID=o.StockID and p.ProductID=d.ProductID
				and o.StdID<>'A'
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sal].[fiOrdersReserve] On [sal].[OrdersReserve] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[OrdersDetail] Set QtyRes=y.QtyRes+z.QtyRes
			From [sal].[OrdersDetail] y,
			(Select DocID,ProductID,QtyRes=sum(Quantity)
				From Inserted 
				Group By DocID,ProductID) z
			Where y.DocID=z.DocID and y.ProductID=z.ProductID
		Update [sto].[ProdExpBatchs]
			Set QtySRes=y.QtySRes+z.QtySRes
			From [sto].[ProdExpBatchs] y,
			(Select a.StockID,i.ProductID,i.ExpDate,QtySRes=sum(i.Quantity)
				From Inserted i
				Left Outer Join [sal].[Orders] a On i.DocID=a.DocID
				Where i.ExpDate<>''
				Group By a.StockID,i.ProductID,i.ExpDate) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID	
				and y.ExpDate=z.ExpDate
		Update [sto].[ProductStock]
			Set QtySRes=y.QtySRes+z.QtySRes
			From [sto].[ProductStock] y,
			(Select a.StockID,i.ProductID,QtySRes=sum(i.Quantity)
				From Inserted i
				Left Outer Join [sal].[Orders] a On i.DocID=a.DocID
				Where i.ExpDate=''
				Group By a.StockID,i.ProductID) z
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

Create Trigger [sal].[fdOrdersReserve] On [sal].[OrdersReserve] For Delete As
Begin
	-- CORREGIR --
	Set Xact_Abort, NoCount On
	Begin Try
		Delete [sal].[WorkOrders] Where WorkID In
			(Select a.WorkID From Deleted d
				Left Outer Join [sal].[Orders] a On d.DocID=a.DocID
				Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID
				Where a.StdID<>'X' and b.WorkID is null)
		Delete [sal].[OrdersProcess] Where DocID In 
			(Select DocID From Deleted Group By DocID)
		Update [sal].[OrdersDetail] Set QtyRes=y.QtyRes-z.QtyRes
			From [sal].[OrdersDetail] y,
			(Select DocID,ProductID,QtyRes=sum(Quantity)
				From Deleted 
				Group By DocID,ProductID) z
			Where y.DocID=z.DocID and y.ProductID=z.ProductID
		Update [sto].[ProdExpBatchs]
			Set QtySRes=y.QtySRes-z.QtySRes
			From [sto].[ProdExpBatchs] y,
			(Select a.StockID,d.ProductID,d.ExpDate,QtySRes=sum(d.Quantity)
				From Deleted d
				Left Outer Join [sal].[Orders] a On d.DocID=a.DocID
				Where d.ExpDate<>''
				Group By a.StockID,d.ProductID,d.ExpDate) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID	
				and y.ExpDate=z.ExpDate
		Update [sto].[ProductStock]
			Set QtySRes=y.QtySRes-z.QtySRes
			From [sto].[ProductStock] y,
			(Select a.StockID,d.ProductID,QtySRes=sum(d.Quantity)
				From Deleted d
				Left Outer Join [sal].[Orders] a On d.DocID=a.DocID
				Where d.ExpDate=''
				Group By a.StockID,d.ProductID) z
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

Create Trigger [sal].[fiOrdersProcess] On [sal].[OrdersProcess] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[OrdersDetail] Set QtyPro=y.QtyPro+z.QtyPro
			From [sal].[OrdersDetail] y,
			(Select DocID,ProductID,QtyPro=sum(Quantity)
				From Inserted 
				Group By DocID,ProductID) z
			Where y.DocID=z.DocID and y.ProductID=z.ProductID
		Update [sto].[ProdExpBatchs]
			Set QtyPMan=y.QtyPMan+z.QtyPMan,QtyPAut=y.QtyPAut+z.QtyPAut
			From [sto].[ProdExpBatchs] y,
			(Select a.StockID,i.ProductID,i.ExpDate,
				QtyPMan=case when i.Automated=0 then sum(i.Quantity) else 0 end,
				QtyPAut=case when i.Automated=1 then sum(i.Quantity) else 0 end
				From Inserted i
				Left Outer Join [sal].[Orders] a On i.DocID=a.DocID
				Where i.ExpDate<>''
				Group By a.StockID,i.ProductID,i.Automated,i.ExpDate) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID	
				and y.ExpDate=z.ExpDate
		Update [sto].[ProductStock]
			Set QtyPMan=y.QtyPMan+z.QtyPMan,QtyPAut=y.QtyPAut+z.QtyPAut
			From [sto].[ProductStock] y,
			(Select a.StockID,i.ProductID,
				QtyPMan=case when i.Automated=0 then sum(i.Quantity) else 0 end,
				QtyPAut=case when i.Automated=1 then sum(i.Quantity) else 0 end
				From Inserted i
				Left Outer Join [sal].[Orders] a On i.DocID=a.DocID
				Where i.ExpDate=''
				Group By a.StockID,i.ProductID,i.Automated) z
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

Create Trigger [sal].[fdOrdersProcess] On [sal].[OrdersProcess] For Delete As
Begin
	-- CORREGIR --
	Set Xact_Abort, NoCount On
	Begin Try
		Delete [sal].[WorkOrders] Where WorkID In
			(Select a.WorkID From Deleted d
				Left Outer Join [sal].[Orders] a On d.DocID=a.DocID
				Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID
				Where a.StdID<>'X' and b.WorkID is null)
		Update [sal].[OrdersDetail] Set QtyPro=y.QtyPro-z.QtyPro
			From [sal].[OrdersDetail] y,
			(Select DocID,ProductID,QtyPro=sum(Quantity)
				From Deleted 
				Group By DocID,ProductID) z
			Where y.DocID=z.DocID and y.ProductID=z.ProductID
		Update [sto].[ProdExpBatchs]
			Set QtyPMan=y.QtyPMan-z.QtyPMan,QtyPAut=y.QtyPAut-z.QtyPAut
			From [sto].[ProdExpBatchs] y,
			(Select a.StockID,d.ProductID,d.ExpDate,
				QtyPMan=case when d.Automated=0 then sum(d.Quantity) else 0 end,
				QtyPAut=case when d.Automated=1 then sum(d.Quantity) else 0 end
				From Deleted d
				Left Outer Join [sal].[Orders] a On d.DocID=a.DocID
				Where d.ExpDate<>''
				Group By a.StockID,d.ProductID,d.Automated,d.ExpDate) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID	
				and y.ExpDate=z.ExpDate
		Update [sto].[ProductStock]
			Set QtyPMan=y.QtyPMan-z.QtyPMan,QtyPAut=y.QtyPAut-z.QtyPAut
			From [sto].[ProductStock] y,
			(Select a.StockID,d.ProductID,
				QtyPMan=case when d.Automated=0 then sum(d.Quantity) else 0 end,
				QtyPAut=case when d.Automated=1 then sum(d.Quantity) else 0 end
				From Deleted d
				Left Outer Join [sal].[Orders] a On d.DocID=a.DocID
				Where d.ExpDate=''
				Group By a.StockID,d.ProductID,d.Automated) z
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

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdSegOrders]'))
	Drop Trigger [sal].[fdSegOrders]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuSegOrdersDetail]'))
	Drop Trigger [sal].[fuSegOrdersDetail]
GO

Create Trigger [sal].[fdSegOrders] On [sal].[SegOrders] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[SegOrdersDetail] Where DocID In 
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

Create Trigger [sal].[fuSegOrdersDetail] On [sal].[SegOrdersDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtySeg)
			Begin
				Update [sal].[SegOrders] 
					Set StdID=z.StdID
					From [sal].[SegOrders] y,
					(Select DocID,StdID=case when sum(QtyOrd)>sum(QtySeg) then ' ' else 'X' end
						From [sal].[SegOrdersDetail] 
						Where DocID In (Select DocID From Inserted Group By DocID)
						Group By DocID) z
					Where y.DocID=z.DocID and y.StdID<>'A'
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



