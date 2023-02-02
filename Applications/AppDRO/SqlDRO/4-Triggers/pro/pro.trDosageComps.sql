Create Or Alter Trigger [pro].[fdDosageComps] On [pro].[DosageComps] For Delete
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete [pro].[DosageCompForms] Where DosageCompID In
			(Select DosageCompID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
