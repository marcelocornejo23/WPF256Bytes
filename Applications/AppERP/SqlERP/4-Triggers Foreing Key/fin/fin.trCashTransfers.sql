IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[fin].[fiCashTransfers]'))
	Drop Trigger [fin].[fiCashTransfers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[fin].[fdCashTransfers]'))
	Drop Trigger [fin].[fdCashTransfers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[fin].[fuCashTransfers]'))
	Drop Trigger [fin].[fuCashTransfers]
GO

Create Trigger [fin].[fiCashTransfers] On [fin].[CashTransfers] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [fin].[CashBook]
			(CashID,Amount,DocID,DocDate,Doc)
			Select i.CashID,i.Amount,i.DocID,i.DocDate,
				i.DocTyp+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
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

Create Trigger [fin].[fdCashTransfers] On [fin].[CashTransfers] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [gen].[Documents] Where DocID In 
			(Select docid From Deleted)
		Update [fin].[CheckTBook]
			Set DocO='',DocIDO=0,DepoDate=CheckDate
			From [fin].[CheckTBook] Where DocIDO In
			(Select docid From Deleted)	
		Delete From [fin].[CheckPBook] Where DocID In 
			(Select docid From Deleted)	
		Delete From [fin].[TransPBook] Where DocID In 
			(Select docid From Deleted)				
		Delete From [fin].[CashBook] Where DocID In 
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

Create Trigger [fin].[fuCashTransfers] On [fin].[CashTransfers] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(DocTyp) OR Update(DocPto) OR Update(DocNum) OR Update(CashID)		
			OR Update(DocDate)
			Begin
				Update [gen].[Documents]
					Set Doc=i.DocTyp+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2)
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [acc].[Entries]
					Set EntDesc=i.DocTyp+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)+
						' ('+Right('00000'+Convert(varchar(5),CashID),5)+') '+i.CashName,
						EntDate=i.DocDate
					From [acc].[Entries] a,(Select y.DocID,y.DocTyp,y.DocLet,y.DocPto,y.DocNum,
						y.DocDate,y.CashID,CashName=isnull(z.Name,'') From Inserted y
						Left Outer Join [fin].[Cash] z On y.CashID=z.CashID) i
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
					Update [fin].[CheckTBook]
						Set DocO='',DocIDO=0,DepoDate=CheckDate
						From [fin].[CheckTBook] Where DocIDO In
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
					Update [fin].[CashTransfers]
						Set Amount=0
						From [fin].[CashTransfers]
						Where DocID In 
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

