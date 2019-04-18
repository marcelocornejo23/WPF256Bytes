IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[fin].[fiTransTBook]'))
	Drop Trigger [fin].[fiTransTBook]
GO

Create Trigger [fin].[fiTransTBook] On [fin].[TransTBook] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [fin].[BankBook]
			(DocID,TypeID,TBankID,BankID,BankDate,IsDebit,Amount)
			Select DocIDI,3,TBankID,BankID,BankDate,0,Amount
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
