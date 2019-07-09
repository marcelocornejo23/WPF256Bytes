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
			(doc,docid,docdate,expdate,SupplierID,amountdoc)
			Select Doc+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,docdate,expdate,SuppPayID,amount	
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
		Delete From [sal].[InvDesCheck] Where DocID In 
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
		If Update(SuppPayID)
			Begin
				Update [pur].[Accounts]
					Set SupplierID=i.SuppPayID
					From [pur].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
			End
		If Update(Amount)
			Begin
				Update [pur].[Accounts]
					Set AmountDoc=i.Amount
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