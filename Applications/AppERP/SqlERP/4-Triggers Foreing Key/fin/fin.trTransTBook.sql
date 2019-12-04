IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[fin].[fiTransTBook]'))
	Drop Trigger [fin].[fiTransTBook]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[fin].[fuTransTBook]'))
	Drop Trigger [fin].[fuTransTBook]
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

Create Trigger [fin].[fuTransTBook] On [fin].[TransTBook] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(Amount)
			Begin
				Update [fin].[BankBook]
					Set Amount=i.Amount
					From [fin].[BankBook] a, Inserted i
					Where a.TBankID=i.TBankID
						and a.TypeID=3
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
