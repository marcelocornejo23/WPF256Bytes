IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuAccounts]'))
	Drop Trigger [pur].[fuAccounts]
GO

Create Trigger [pur].[fuAccounts] On [pur].[Accounts] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(AmountDoc) OR Update(AmountPay) OR Update(AmountPan)
			Begin
				Update [pur].[Accounts]
					Set State=y.State
					From [pur].[Accounts] x,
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