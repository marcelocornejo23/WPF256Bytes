IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuAccounts]'))
	Drop Trigger [sal].[fuAccounts]
GO

Create Trigger [sal].[fuAccounts] On [sal].[Accounts] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(AmountDoc) OR Update(AmountPay) OR Update(AmountPan)
			Begin
				Update [sal].[Accounts]
					Set State=y.State
					From [sal].[Accounts] x,
					(Select DocID,State=case when AmountPay+AmountPan>=AmountDoc then 'X' else ' ' end
						From Inserted) y
					Where x.DocID=y.DocID	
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