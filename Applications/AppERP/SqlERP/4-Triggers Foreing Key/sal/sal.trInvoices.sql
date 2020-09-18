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
			(doc,docid,docdate,duedate,CustomerID,amountdoc)
			Select Doc+DocLet+Right('00000'+Convert(varchar(5),DocPto),5)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,docdate,duedate,CustPayID,amount	
				From Inserted Where StdID<>'A'	
		Update [sal].[Invoices]
			Set StdDocID=z.DocID,StdId='C',
				UpdUser=z.CreUser,UpdDate=z.CreDate
			From [sal].[Invoices] y,
			(Select DocID,StdDocID,CreUser,CreDate From Inserted Where StdDocID>0) z
			Where y.DocID=z.StdDocID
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
		If Update(DocLet) OR Update(Doc) OR Update(DocPto) OR Update(DocNum) OR Update(CbteTipo)
			OR Update(CustomerID) OR Update(DocDate) OR Update(DueDate)
			Begin
				Update [gen].[Documents]
					Set Doc=i.Doc+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2),
						CbteTipo=i.CbteTipo
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [sal].[Accounts]
					Set Doc=i.Doc+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						DocDate=i.DocDate,DueDate=i.DueDate
					From [sal].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
				Update [sal].[AccRel]
					Set DocD=i.Doc+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [sal].[AccRel] a, Inserted i
					Where a.DocIDD=i.DocID	
				Update [sal].[AccRel]
					Set DocC=i.Doc+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [sal].[AccRel] a, Inserted i
					Where a.DocIDC=i.DocID		
				Update [acc].[Entries]
					Set EntDesc=i.Doc+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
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
				End
		If Update(DocDate) or Update(DueDate)
			Begin
				Update [sal].[Accounts] 
					Set DocDate=i.DocDate,DueDate=i.DueDate
					From [sal].[Accounts] a,
					(Select DocID,DocDate,DueDate From inserted) i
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