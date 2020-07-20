IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pla].[fdOrdPriorities]'))
	Drop Trigger [pla].[fdOrdPriorities]
GO

Create Trigger [pla].[fdOrdPriorities] On [pla].[OrdPriorities] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pla].[OrdSchedulingDetail] Where OrdPrioID In 
			(Select OrdPrioID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO