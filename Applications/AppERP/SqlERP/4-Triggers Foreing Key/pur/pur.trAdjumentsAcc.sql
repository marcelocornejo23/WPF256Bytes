IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiAdjustmentsAcc]'))
	Drop Trigger [pur].[fiAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdAdjustmentsAcc]'))
	Drop Trigger [pur].[fdAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuAdjustmentsAcc]'))
	Drop Trigger [pur].[fuAdjustmentsAcc]
GO

Create Trigger [pur].[fiAdjustmentsAcc] On [pur].[AdjustmentsAcc] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[Accounts]
			(doc,docid,docdate,expdate,supplierid,amountdoc)
			Select Doc+DocLet+Right('00000'+Convert(varchar(5),DocPto),5)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,docdate,docdate,supplierid,amount	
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

Create Trigger [pur].[fdAdjustmentsAcc] On [pur].[AdjustmentsAcc] For Delete As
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
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fuAdjustmentsAcc] On [pur].[AdjustmentsAcc] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(Doc) OR Update(DocPto) OR Update(DocNum) OR Update(DocDate)			
			Begin
				Update [gen].[Documents]
					Set Doc='AC'+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2)
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [pur].[Accounts]
					Set Doc=i.Doc+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						DocDate=i.DocDate,ExpDate=i.DocDate
					From [pur].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
				Update [pur].[AccRel]
					Set DocD=i.Doc+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [pur].[AccRel] a, Inserted i
					Where a.DocIDD=i.DocID	
				Update [pur].[AccRel]
					Set DocC=i.Doc+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [pur].[AccRel] a, Inserted i
					Where a.DocIDC=i.DocID														
			End
		If Update(SupplierID)
			Begin
				Update [pur].[Accounts]
					Set SupplierID=i.SupplierID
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
						Where i.UpdDate<>d.UpdDate
			End
		If Update(StdID)
			If (Select Count(docid) From Inserted Where StdID='A')>0
				Delete From [pur].[Accounts] Where DocID In 
					(Select i.docid From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO