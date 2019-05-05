IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetBSTransTDocID]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetBSTransTDocID]
GO

Create Procedure [fin].[uspGetBSTransTDocID] 
(
	@DocID int,@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TBankID,a.BankID,a.BankDate,b.BankName,a.TypeID,
			b.TTypeID,b.TTypeName,b.BExpID,b.Idc,
			b.AccountID,b.AccountName,b.Amount,b.Note,
			AmountDebCre=sum(case when a.IsDebit=0 then a.Amount else a.Amount*-1 end),
			IsLocked=case when b.DocIDO=0 then 0 else 1 end,
			MsgLocked=case when b.DocIDO=0 then '' else b.DocO+' '+
				Convert(nvarchar(MAX), b.DocDate, 3) end
			From [fin].[BankBook] a
			Left Outer Join [fin].[vTransTBook] b On a.TBankID=b.TBankID
			Where a.DocID=@DocID and a.TypeID=3
			Group By a.TBankID,a.BankID,a.BankDate,b.BankName,a.TypeID,
				b.TTypeID,b.TTypeName,
				b.BExpID,b.Idc,b.AccountID,b.AccountName,b.Amount,b.Note,
				b.DocIDO,b.DocO,b.DocDate
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
