IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[fin].[fdBankStatements]'))
	Drop Trigger [fin].[fdBankStatements]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[fin].[fuBankStatements]'))
	Drop Trigger [fin].[fuBankStatements]
GO

Create Trigger [fin].[fdBankStatements] On [fin].[BankStatements] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [fin].[BankBook] Where DocID In 
			(Select docid From Deleted)	
		Delete From [acc].[Entries] Where DocID In 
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

Create Trigger [fin].[fuBankStatements] On [fin].[BankStatements] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(DocTyp) OR Update(DocPto) OR Update(DocNum) OR Update(BankID)		
			OR Update(DocDate)
			Begin
				Update [gen].[Documents]
					Set Doc=i.DocTyp+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2)
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [acc].[Entries]
					Set EntDesc=i.DocTyp+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)+
						' ('+Right('00000'+Convert(varchar(5),BankID),5)+') '+i.BankName,
						EntDate=i.DocDate
					From [acc].[Entries] a,(Select y.DocID,y.DocTyp,y.DocLet,y.DocPto,y.DocNum,
						y.DocDate,y.BankID,BankName=isnull(z.Name,'') From Inserted y
						Left Outer Join [fin].[BankAccounts] z On y.BankID=z.BankID) i
					Where a.DocID=i.DocID																
			End
		If Update(BankID) OR Update(DocDate)
			Begin
				Update [acc].[Entries]
					Set EntDesc=i.DocTyp+Right('00000000'+Convert(varchar(8),i.DocID),8)+
						' ('+Right('00000'+Convert(varchar(5),BankID),5)+') '+i.BankName,
						EntDate=i.DocDate
					From [acc].[Entries] a,(Select y.DocID,y.DocTyp,
						y.DocDate,y.BankID,BankName=isnull(z.Name,'') From Inserted y
						Left Outer Join [fin].[BankAccounts] z On y.BankID=z.BankID) i
					Where a.DocID=i.DocID	
				Update [fin].[BankBook]
					Set BankDate=z.DocDate
					From [fin].[BankBook] y,
					(Select i.DocID,i.DocDate,OldDate=d.DocDate From Inserted i 
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.DocDate<>d.DocDate) z
					Where y.DocID=z.DocID and y.BankDate=z.OldDate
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
					Delete From [fin].[BankBook] Where DocID In 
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
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

