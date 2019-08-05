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
			(doc,docid,docdate,expdate,CustomerID,amountdoc)
			Select Doc+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,docdate,expdate,CustPayID,amount	
				From Inserted Where StdID<>'A'	
		Update [sal].[Invoices]
			Set StdDocID=z.DocID,StdId='C',
				UpdUser=z.CreUser,UpdDate=z.CreDate
			From [sal].[Invoices] y,
			(Select DocID,StdDocID,CreUser,CreDate From Inserted Where StdDocID>0) z
			Where y.DocID=z.StdDocID
		Update [sal].[Invoices]
			Set SPersonID=z.SPersonID
			From [sal].[Invoices] y,
			(Select i.DocID,b.SPersonID
				From Inserted i
				Left Outer Join [sal].[Customers] b On i.CustomerID=b.CustomerID
				Where i.SPersonID=0) z
			Where y.DocID=z.DocID
		Update [sal].[Invoices]
			Set CbteTipo=case 
				when DocLet='A' and Doc='FC' then 1
				when DocLet='A' and Doc='ND' then 2
				when DocLet='A' and Doc='NC' then 3
				when DocLet='B' and Doc='FC' then 6
				when DocLet='B' and Doc='ND' then 7
				when DocLet='B' and Doc='NC' then 8 
				when DocLet='C' and Doc='FC' then 11
				when DocLet='C' and Doc='ND' then 12
				when DocLet='C' and Doc='NC' then 13
				end
			From [sal].[Invoices]
			Where DocID In (Select DocID From Inserted)
		Insert Into [sal].[AccRel]
			(DocID,DocIDD,DocD,DocIDC,DocC,Amount,UpdDate)	
			Select DocID=0,
				DocIDD=case when a.Doc='NC' then c.DocID else b.DocID end,
				DocD=case when a.Doc='NC' then c.Doc else b.Doc end,
				DocIDC=case when a.Doc='NC' then b.DocID else c.DocID end,
				DocC=case when a.Doc='NC' then b.Doc else c.Doc end,
				Amount=a.Amount,UpdDate=a.CreDate
				From Inserted a	
				Left Outer Join [sal].[Accounts] b On a.DocID=b.DocID
				Left Outer Join [sal].[Accounts] c On a.StdDocID=c.DocID
				Where a.StdDocID>0 
					and b.DocID is not null 
					and c.DocID is not null
					and c.AmountPay=0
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
		Delete From [sal].[InvoicesDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[InvDesCheck] Where DocID In 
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
		If Update(CustPayID)
			Begin
				Update [sal].[Accounts]
					Set CustomerID=i.CustPayID
					From [sal].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
			End
		If Update(Amount)
			Begin
				Update [sal].[Accounts]
					Set AmountDoc=i.Amount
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