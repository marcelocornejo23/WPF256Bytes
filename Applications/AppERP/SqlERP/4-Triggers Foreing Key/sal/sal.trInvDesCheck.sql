IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiInvDesCheck]'))
	Drop Trigger [sal].[InvDesCheck]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdInvDesCheck]'))
	Drop Trigger [sal].[InvDesCheck]
GO

Create Trigger [sal].[fiInvDesCheck] On [sal].[InvDesCheck] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [fin].[CheckTBook] Set StdID='R'
			From [fin].[CheckTBook]
			Where TBankID In (Select TBankID From Inserted)
				and StdID<>'R'
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdInvDesCheck] On [sal].[InvDesCheck] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [fin].[CheckTBook] Set StdID=' '
			From [fin].[CheckTBook]
			Where TBankID In (Select TBankID From Inserted)
				and StdID='R'
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
