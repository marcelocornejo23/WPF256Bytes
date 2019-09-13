IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiPayments]'))
	Drop Trigger [pur].[fiPayments]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdPayments]'))
	Drop Trigger [pur].[fdPayments]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuPayments]'))
	Drop Trigger [pur].[fuPayments]
GO

Create Trigger [pur].[fiPayments] On [pur].[Payments] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[Accounts]
			(doc,docid,docdate,expdate,SupplierID,amountdoc)
			Select DocTyp+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,docdate,docdate,SuppPayID,amount	
				From Inserted Where StdID<>'A' and Amount>0			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdPayments] On [pur].[Payments] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [gen].[Documents] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[Accounts] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[AccRel] Where DocIDC In 
			(Select docid From Deleted)		
		Delete From [fin].[CheckPBook] Where DocID In 
			(Select docid From Deleted)	
		Delete From [fin].[TransPBook] Where DocID In
			(Select docid From Deleted)	
		Update [fin].[CheckTBook]
			Set DocO='',DocIDO=0
			From [fin].[CheckTBook] Where DocIDO In
			(Select docid From Deleted)
		Delete From [acc].[TaxBook] Where DocID In 
			(Select docid From Deleted)		
		Delete From [fin].[CashBook] Where DocID In 
			(Select docid From Deleted)	
		Delete From [acc].[Entries] Where DocID In 
			(Select docid From Deleted)
		Update [acc].[RetPasGanancias]
			Set StdID='A'
			From [acc].[RetPasGanancias]
			Where DocID In (Select docid From Deleted)	
		Update [acc].[RetPasIngBrutos]
			Set StdID='A'
			From [acc].[RetPasIngBrutos]
			Where DocID In (Select docid From Deleted)	
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fuPayments] On [pur].[Payments] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(DocTyp) OR Update(DocPto) OR Update(DocNum) OR Update(SupplierID)		
			OR Update(DocDate)
			Begin
				Update [gen].[Documents]
					Set Doc=i.DocTyp+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2)
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [pur].[Accounts]
					Set Doc=i.DocTyp+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						DocDate=i.DocDate,ExpDate=i.DocDate
					From [pur].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
				Update [pur].[AccRel]
					Set DocC=i.DocTyp+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [pur].[AccRel] a, Inserted i
					Where a.DocIDC=i.DocID		
				Update [acc].[Entries]
					Set EntDesc=i.DocTyp+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)+
						' ('+Right('00000'+Convert(varchar(5),SupplierID),5)+') '+i.SupplierName,
						EntDate=i.DocDate
					From [acc].[Entries] a,(Select y.DocID,y.DocTyp,y.DocLet,y.DocPto,y.DocNum,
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
					Delete From [pur].[AccRel] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [fin].[CheckPBook] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')	
					Delete From [fin].[TransPBook] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')	
					Update [fin].[CheckTBook]
						Set DocO='',DocIDO=0
						From [fin].[CheckTBook] Where DocIDO In
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')	
					Delete From [acc].[TaxBook] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')	
					Delete From [fin].[CashBook] Where DocID In 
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
					Update [pur].[Payments]
						Set Amount=0,AmountVar=0
						From [pur].[Payments]
						Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Update [acc].[RetPasGanancias]
						Set StdID='A'
						From [acc].[RetPasGanancias]
						Where DocID in 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Update [acc].[RetPasIngBrutos]
						Set StdID='A'
						From [acc].[RetPasIngBrutos]
						Where DocID in 
						(Select i.docid From Inserted i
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
