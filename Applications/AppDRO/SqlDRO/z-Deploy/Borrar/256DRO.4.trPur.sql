IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdDevolutions]'))
	Drop Trigger [pur].[fdDevolutions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuDevolutions]'))
	Drop Trigger [pur].[fuDevolutions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiDevolutionsDetail]'))
	Drop Trigger [pur].[fiDevolutionsDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdDevolutionsDetail]'))
	Drop Trigger [pur].[fdDevolutionsDetail]
GO

Create Trigger [pur].[fdDevolutions] On [pur].[Devolutions] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[DevolutionsDetail] Where DocID In 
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

Create Trigger [pur].[fuDevolutions] On [pur].[Devolutions] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Movements] Where Doc='DC' and DocID In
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

Create Trigger [pur].[fiDevolutionsDetail] On [pur].[DevolutionsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity,SNTInf)
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.Quantity*-1,i.SNTInf
				From Inserted i
				Left Outer Join [pur].[Devolutions] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1,i.SNTInf
				From Inserted i
				Left Outer Join [pur].[Devolutions] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [pur].[DevOrdersCancel] 
			(OrdID,Doc,DocID,ProductID,BatchID,SerialID,Quantity)
			Select i.OrdID,'DC',i.DocID,i.ProductID,i.BatchID,i.SerialID,i.Quantity
				From Inserted i
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fdDevolutionsDetail] On [pur].[DevolutionsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.WareHID,d.SerialID
				From Deleted d) z
			Where y.Doc='DC' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.WareHID=z.WareHID
				and y.SerialID=z.SerialID
		Delete From [pur].[DevOrdersCancel] 
			From [pur].[DevOrdersCancel] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d
				Group By d.DocID,d.ProductID,d.BatchID,d.SerialID) z
			Where y.Doc='DC' and y.DocID=z.DocID 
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
	WHERE object_id = OBJECT_ID(N'[pur].[fiDevOrdersCancel]'))
	Drop Trigger [pur].[fiDevOrdersCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdDevOrdersCancel]'))
	Drop Trigger [pur].[fdDevOrdersCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdDevOrders]'))
	Drop Trigger [pur].[fdDevOrders]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuDevOrders]'))
	Drop Trigger [pur].[fuDevOrders]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiDevOrdersDetail]'))
	Drop Trigger [pur].[fiDevOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdDevOrdersDetail]'))
	Drop Trigger [pur].[fdDevOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuDevOrdersDetail]'))
	Drop Trigger [pur].[fuDevOrdersDetail]
GO

Create Trigger [pur].[fdDevOrders] On [pur].[DevOrders] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[DevOrdersDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[DevOrdersCancel] Where DocID In 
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

Create Trigger [pur].[fuDevOrders] On [pur].[DevOrders] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Movements] Where Doc='OD' and DocID In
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

Create Trigger [pur].[fiDevOrdersDetail] On [pur].[DevOrdersDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				i.PackID,i.SerialID,a.CreDate,i.QtyDev*-1
				From Inserted i
				Left Outer Join [pur].[DevOrders] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1
				From Inserted i
				Left Outer Join [pur].[DevOrders] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,a.WareHID,i.ProductID,i.BatchID,
				i.PackID,i.SerialID,DateAdd(s,1,a.CreDate),i.QtyDev
				From Inserted i
				Left Outer Join [pur].[DevOrders] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,a.WareHID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem
				From Inserted i
				Left Outer Join [pur].[DevOrders] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fdDevOrdersDetail] On [pur].[DevOrdersDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	a.DocID,a.ProductID,a.BatchID,a.WareHID,a.SerialID
				From Deleted a
				Left Outer Join [pur].[DevOrders] b On a.DocID=b.DocID) z
			Where y.Doc='OD' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.WareHID=z.WareHID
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

Create Trigger [pur].[fuDevOrdersDetail] On [pur].[DevOrdersDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyDev)
			Begin
				Update [pur].[DevOrders] 
					Set StdID=z.StdID
					From [pur].[DevOrders] y,
					(Select DocID,StdID=case when sum(QtyDev)>sum(QtyDes) then ' ' else 'X' end
						From [pur].[DevOrdersDetail] 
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

Create Trigger [pur].[fiDevOrdersCancel] On [pur].[DevOrdersCancel] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[DevOrdersDetail]
			Set QtyDes=y.QtyDes+z.Quantity
			From [pur].[DevOrdersDetail] y,Inserted z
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

Create Trigger [pur].[fdDevOrdersCancel] On [pur].[DevOrdersCancel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[DevOrdersDetail]
			Set QtyDes=y.QtyDes-z.Quantity
			From [pur].[DevOrdersDetail] y,Deleted z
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
	WHERE object_id = OBJECT_ID(N'[pur].[fiDispatchNotesDetail]'))
	Drop Trigger [pur].[fiDispatchNotesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdDispatchNotesDetail]'))
	Drop Trigger [pur].[fdDispatchNotesDetail]
GO

Create Trigger [pur].[fiDispatchNotesDetail] On [pur].[DispatchNotesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Receivings]
			Set StdID='R',RemPto=z.DocPto,RemNum=z.DocNum
			From [pur].[Receivings]	y,
			(Select i.IngID,a.DocPto,a.DocNum
				From Inserted i
				Left Outer Join [pur].[DispatchNotes] a On i.DocID=a.DocID
				Where i.IngID>0
				Group By i.IngID,a.DocPto,a.DocNum) z
			Where y.DocID=z.IngID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdDispatchNotesDetail] On [pur].[DispatchNotesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Receivings]
			Set StdID='X'
			From [pur].[Receivings]		
			Where DocID In (Select IngID From Deleted)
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
	WHERE object_id = OBJECT_ID(N'[pur].[fdFacTypes]'))
	Drop Trigger [pur].[fdFacTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuFacTypes]'))
	Drop Trigger [pur].[fuFacTypes]
GO

Create Trigger [pur].[fuFacTypes] On [pur].[FacTypes] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(Active)
			Begin
				Update [pur].[FacTypeSupp]
					Set Active=0
					From [pur].[FacTypeSupp]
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

Create Trigger [pur].[fdFacTypes] On [pur].[FacTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[FacTypeSupp] Where FacTypeID In 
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
	WHERE object_id = OBJECT_ID(N'[pur].[fiInvoicesDetail]'))
	Drop Trigger [pur].[fiInvoicesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdInvoicesDetail]'))
	Drop Trigger [pur].[fdInvoicesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiInvoices]'))
	Drop Trigger [pur].[fiInvoices]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdInvoices]'))
	Drop Trigger [pur].[fdInvoices]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuInvoices]'))
	Drop Trigger [pur].[fuInvoices]
GO

Create Trigger [pur].[fiInvoices] On [pur].[Invoices] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[Accounts]
			(doc,docid,invtypeid,docdate,expdate,SupplierID,amountdoc)
			Select Doc+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,invtypeid,docdate,expdate,SuppPayID,amount	
				From Inserted Where StdID<>'A'	 				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdInvoices] On [pur].[Invoices] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [gen].[Documents] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[Accounts] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[AccRel] Where DocIDD In 
			(Select docid From Deleted)
		Delete From [pur].[AccRel] Where DocIDC In 
			(Select docid From Deleted)		
		Delete From [acc].[TaxBook] Where DocID In 
			(Select docid From Deleted)		
		Delete From [acc].[Entries] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[InvDesDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[InvoicesDetail] Where DocID In 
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

Create Trigger [pur].[fuInvoices] On [pur].[Invoices] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(Doc) OR Update(DocPto) OR Update(DocNum) OR Update(SupplierID)		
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
						' ('+Right('00000'+Convert(varchar(5),SupplierID),5)+') '+i.SupplierName,
						EntDate=i.DocDate
					From [acc].[Entries] a,(Select y.DocID,y.Doc,y.DocLet,y.DocPto,y.DocNum,
						y.DocDate,y.SupplierID,SupplierName=isnull(z.Name,'') From Inserted y
						Left Outer Join [pur].[Suppliers] z On y.SupplierID=z.SupplierID) i
					Where a.DocID=i.DocID																
			End
		If Update(InvTypeID) or Update(SuppPayID)
			Begin
				Update [pur].[Accounts]
					Set InvTypeID=i.InvTypeID,SupplierID=i.SuppPayID
					From [pur].[Accounts] a, Inserted i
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
					Delete From [pur].[Accounts] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [pur].[AccRel] Where DocIDD In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [pur].[AccRel] Where DocIDC In 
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
					Delete From [pur].[InvDesDetail] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [pur].[InvoicesDetail] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
				End
		If Update(RegDate) or Update(DocDate) or Update(ExpDate)
			Begin
				Update [pur].[Accounts] 
					Set DocDate=i.DocDate,ExpDate=i.ExpDate
					From [pur].[Accounts] a,
					(Select DocID,DocDate,ExpDate From inserted) i
					Where a.DocID=i.DocID
				Update [acc].[Entries] 
					Set EntDate=i.RegDate,CreDate=i.RegDate
					From [acc].[Entries] a,
					(Select DocID,RegDate From inserted) i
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

Create Trigger [pur].[fiInvoicesDetail] On [pur].[InvoicesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[DispatchNotes] Set StdID='F'
			From [pur].[DispatchNotes] Where DocID In
			(Select DisID From Inserted a
				Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
				Where b.Doc='FC' Group By DisID)
		Update [pur].[Receivings] Set StdID='F'
			From [pur].[Receivings] Where DocID In
			(Select DisID From Inserted a
				Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
				Where b.Doc='FC' Group By DisID)
		-- ACTUALIZAR COSTOS DE PRODUCTOS
		-- CANCELAR DEVOLUCION CON NOTA DE CREDITO
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fdInvoicesDetail] On [pur].[InvoicesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[DispatchNotes] Set StdID=' '
			From [pur].[DispatchNotes] Where DocID In
			(Select DisID From Deleted a
				Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
				Where b.Doc='FC' Group By DisID)
		Update [pur].[Receivings] Set StdID='X'
			From [pur].[Receivings] Where DocID In
			(Select DisID From Deleted a
				Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
				Where b.Doc='FC' Group By DisID)
		-- ACTUALIZAR COSTOS DE PRODUCTOS
		-- CANCELAR DEVOLUCION CON NOTA DE CREDITO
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
	WHERE object_id = OBJECT_ID(N'[pur].[fdInvTypes]'))
	Drop Trigger [pur].[fdInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[idInvTypes]'))
	Drop Trigger [pur].[idInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiInvTypes]'))
	Drop Trigger [pur].[fiInvTypes]
GO

Create Trigger [pur].[fiInvTypes] On [pur].[InvTypes] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[FacTypes]
			(Name,InvTypeID,Active,UpdUser,UpdDate)
			Select rtrim(Name)+' GENERAL',InvTypeID,Active,CreUser,CreDate
				From Inserted
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[idInvTypes] On [pur].[InvTypes] Instead Of Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If (Select IsNull(Count(InvTypeID),0) From [pur].[Orders]
				Where InvTypeID In (Select InvTypeID From Deleted))=0
			and
			(Select IsNull(Count(InvTypeID),0) From [pur].[Receivings]
				Where InvTypeID In (Select InvTypeID From Deleted))=0
			and
			(Select IsNull(Count(InvTypeID),0) From [pur].[Invoices]
				Where InvTypeID In (Select InvTypeID From Deleted))=0
			Delete [pur].[InvTypes] Where InvTypeID In
				(Select InvTypeID From Deleted)
		Else
			RaisError('No Pueden Eliminarse Tipos de Compras Que Hayan Sido Utilizados',12,1)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdInvTypes] On [pur].[InvTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[FacTypes] Where InvTypeID In 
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
	WHERE object_id = OBJECT_ID(N'[pur].[fdOrders]'))
	Drop Trigger [pur].[fdOrders]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuOrders]'))
	Drop Trigger [pur].[fuOrders]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiOrdersDetail]'))
	Drop Trigger [pur].[fiOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdOrdersDetail]'))
	Drop Trigger [pur].[fdOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuOrdersDetail]'))
	Drop Trigger [pur].[fuOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiOrdersCancel]'))
	Drop Trigger [pur].[fiOrdersCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdOrdersCancel]'))
	Drop Trigger [pur].[fdOrdersCancel]	
GO

Create Trigger [pur].[fdOrders] On [pur].[Orders] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductStock] 
			Set QtyPOrd=y.QtyPOrd-z.QtyPOrd
			From [sto].[ProductStock]  y,
			(Select d.StockID,p.ProductID,QtyPOrd=p.QtySeg+p.QtyRep-p.IngSeg-p.IngRep
				From Deleted d
				Left Outer Join [pur].[OrdersDetail] p On d.DocID=p.DocID
				Where d.StdID<>'A') z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID
		Delete From [pur].[OrdersDetail] Where DocID In 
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

Create Trigger [pur].[fuOrders] On [pur].[Orders] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Update [sto].[ProductStock]
					Set QtyPOrd=QtyPOrd-(x.QtySeg+x.QtyRep-x.IngSeg-x.IngRep)
					From [sto].[ProductStock] p,[pur].[OrdersDetail] x
					Left Outer Join Inserted i On x.DocID=i.DocID
					Left Outer Join Deleted d On x.DocID=d.DocID
					Where p.StockID=i.StockID and p.ProductID=x.ProductID
						and i.StdID='A' and d.StdID<>'A'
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

Create Trigger [pur].[fiOrdersDetail] On [pur].[OrdersDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductStock] 
			Set QtyPOrd=QtyPOrd+(i.QtySeg+i.QtyRep-i.IngSeg-i.IngRep)
			From [sto].[ProductStock] p,Inserted i
			Left Outer Join [pur].[Orders] o On i.DocID=o.DocID
			Where p.StockID=o.StockID and p.ProductID=i.ProductID
		Insert Into [sto].[ProductStock]
			(StockID,ProductID,QtyPOrd)
			Select o.StockID,i.ProductID,i.QtySeg+i.QtyRep-i.IngSeg-i.IngRep
				From Inserted i 
				Left Outer Join [pur].[Orders] o On i.DocID=o.DocID
				Left Outer Join [sto].[ProductStock] p On 
					o.StockID=p.StockID and i.ProductID=p.ProductID
				Where p.ProductID is null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdOrdersDetail] On [pur].[OrdersDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductStock] 
			Set QtyPOrd=QtyPOrd-+(d.QtySeg+d.QtyRep-d.IngSeg-d.IngRep)
			From [sto].[ProductStock] p,Deleted d
			Left Outer Join [pur].[Orders] o On d.DocID=o.DocID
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

Create Trigger [pur].[fuOrdersDetail] On [pur].[OrdersDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(IngSeg) Or Update(IngRep)
			Begin
				Update [sto].[ProductStock] 
					Set QtyPOrd=QtyPOrd-(i.QtySeg+i.QtyRep-i.IngSeg-i.IngRep)
					From [sto].[ProductStock] p,Inserted i
					Left Outer Join [pur].[Orders] o On i.DocID=o.DocID
					Where p.StockID=o.StockID and p.ProductID=i.ProductID
						and o.StdID is not null and o.StdID<>'A'
				Update [pur].[Orders] 
					Set StdID=z.StdID
					From [pur].[Orders] y,
					(Select DocID,StdID=case when sum(QtySeg+QtyRep)>sum(IngSeg+IngRep) then ' ' else 'X' end
						From [pur].[OrdersDetail] 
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

Create Trigger [pur].[fiOrdersCancel] On [pur].[OrdersCancel] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[OrdersDetail]
			Set IngSeg=y.IngSeg+z.IngSeg,IngRep=y.IngRep+z.IngRep
			From [pur].[OrdersDetail] y,Inserted z
			Where y.DocID=z.OrdID and y.ProductID=z.ProductID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdOrdersCancel] On [pur].[OrdersCancel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[OrdersDetail]
			Set IngSeg=y.IngSeg-z.IngSeg,IngRep=y.IngRep-z.IngRep
			From [pur].[OrdersDetail] y,Deleted z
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
	WHERE object_id = OBJECT_ID(N'[pur].[fdQuoteRequests]'))
	Drop Trigger [pur].[fdQuoteRequests]	
GO

Create Trigger [pur].[fdQuoteRequests] On [pur].[QuoteRequests] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[QuoteRequestsDetail] Where DocID In 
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

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdReceivings]'))
	Drop Trigger [pur].[fdReceivings]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuReceivings]'))
	Drop Trigger [pur].[fuReceivings]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiReceivingsDetail]'))
	Drop Trigger [pur].[fiReceivingsDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdReceivingsDetail]'))
	Drop Trigger [pur].[fdReceivingsDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuReceivingsDetail]'))
	Drop Trigger [pur].[fuReceivingsDetail]
GO

Create Trigger [pur].[fdReceivings] On [pur].[Receivings] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[ReceivingsDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[OrdersCancel] Where DocID In
			(Select docid From Deleted)	
		Delete From [sal].[SegOrders] Where DocID In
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

Create Trigger [pur].[fuReceivings] On [pur].[Receivings] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StockID)
			Begin
				Update [sto].[Movements]
					Set StockID=z.StockID
					From [sto].[Movements] y,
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
				Delete From [sto].[Movements] Where Doc='IC' and DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
			End
		If Update(RemPto) or Update(RemNum) or Update(SupplierID)
			Update [pur].[DispatchNotes]
				Set DocPto=z.RemPto,DocNum=z.RemNum,SupplierID=z.SupplierID
				From [pur].[DispatchNotes] y,
				(Select r.DocID,i.RemPto,i.RemNum,i.SupplierID
					From Inserted i
					Left Outer Join Deleted d On i.DocID=d.DocID
					Left Outer Join [pur].[DispatchNotes] r On 
						d.SupplierID=r.SupplierID and d.DocDate=r.DocDate
						and d.RemPto=r.DocPto and d.RemNum=r.DocNum) z
				Where y.DocID=z.DocID
		If Update(InvLet) or Update(InvPto) or Update(InvNum) 
			or Update(SupplierID) or Update(SuppPayID)
			Update [pur].[Invoices]
				Set DocLet=z.InvLet,DocPto=z.InvPto,DocNum=z.InvNum,
					SupplierID=z.SupplierID,SuppPayID=z.SuppPayID
				From [pur].[Invoices] y,
				(Select r.DocID,i.InvLet,i.InvPto,i.InvNum,
					i.SupplierID,i.SuppayID
					From Inserted i
					Left Outer Join Deleted d On i.DocID=d.DocID
					Left Outer Join [inv].[Invoices] r On 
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

Create Trigger [pur].[fiReceivingsDetail] On [pur].[ReceivingsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Declare @WareHID tinyint=1 -- CONTROL DE INGRESO
	Begin Try
		Insert Into [sto].[Movements]
			(StockID,WareHID,ProductID,BatchID,Doc,DocID,Quantity,UpdDate,SNTInf)
			Select a.StockID,@WareHID,i.ProductID,i.BatchID,a.DocTyp,
				i.DocID,i.QtyRem,a.CreDate,i.SNTInf
				From Inserted i
				Left Outer Join [pur].[Receivings] a On i.DocID=a.DocID
				Where a.StdID<>'R'
		Update [pur].[Receivings]
			Set StdID=z.StdID
			From [pur].[Receivings] y,
			(Select a.DocID,StdID=case when sum(a.QtyIng)>sum(case 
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

Create Trigger [pur].[fdReceivingsDetail] On [pur].[ReceivingsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	DocID,ProductID,BatchID
				From Deleted
				Group By DocID,ProductID,BatchID) z
			Where y.Doc='IC' and y.DocID=z.DocID and 
				y.ProductID=z.ProductID	and y.BatchID=z.BatchID

		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	DocID,ProductID,BatchID
				From Deleted
				Group By DocID,ProductID,BatchID) z
			Where y.Ing='IC' and y.IngID=z.DocID and 
				y.ProductID=z.ProductID	and y.BatchID=z.BatchID

		Update [pur].[Receivings]
			Set StdID=z.StdID
			From [pur].[Receivings] y,
			(Select a.DocID,StdID=case when sum(a.QtyIng)>sum(case 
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

Create Trigger [pur].[fuReceivingsDetail] On [pur].[ReceivingsDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyRem)
			Begin
				Update [sto].[Movements]
					Set Quantity=z.QtyRem
					From [sto].[Movements] y,
					(Select	Doc='IC',DocID,ProductID,BatchID,QtyRem
						From Inserted) z
					Where y.Doc=z.Doc and y.DocID=z.DocID
						and y.ProductID=z.ProductID
						and y.BatchID=z.BatchID
			End

		If UpDate(Controlled)
			Begin
				Delete From [sto].[Movements] 
					From [sto].[Movements] y,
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
				Insert Into [sto].[Movements]
					(StockID,ProductID,BatchID,Doc,DocID,Quantity,UpdDate,SNTInf,Ing,IngID,WareHID)
					Select a.StockID,i.ProductID,i.BatchID,'CI',
						i.DocID,i.QtyRem*-1,i.ConDate,i.SNTInf,'IC',i.DocID,@WStoCon
						From Inserted i 
						Left Outer Join [pur].[Receivings] a On i.DocID=a.DocID
						Where i.Controlled=1
				Insert Into [sto].[Movements]
					(StockID,ProductID,BatchID,Doc,DocID,Quantity,UpdDate,SNTInf,Ing,IngID,WareHID)
					Select a.StockID,i.ProductID,i.BatchID,'CI',
						i.DocID,i.QtyIng,DateAdd(s,1,i.ConDate),i.SNTInf,'IC',i.DocID,
						case when i.Retained=1 then @WStoRet
							when i.Labelled=1 then @WStoEti
							when i.Serialized=1 then @WStoSer else @WStoMan end
						From Inserted i 
						Left Outer Join [pur].[Receivings] a On i.DocID=a.DocID
						Where i.Controlled=1
			End

		Update [pur].[Receivings]
			Set StdID=z.StdID
			From [pur].[Receivings] y,
			(Select a.DocID,StdID=case when sum(a.QtyIng)>sum(case 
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

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdSuppliers]'))
	Drop Trigger [pur].[fdSuppliers]
GO

Create Trigger [pur].[fdSuppliers] On [pur].[Suppliers] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[FacTypeSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
		Delete From [pur].[AdmDocSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
		Delete From [acc].[RetencionesIBSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
		Delete From [acc].[TaxesSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

