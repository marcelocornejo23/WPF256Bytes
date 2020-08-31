Create Or Alter Trigger [pla].[fdOrdScheduling] On [pla].[OrdScheduling] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pla].[OrdSchedulingDetail] Where ScheduleID In 
			(Select ScheduleID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO