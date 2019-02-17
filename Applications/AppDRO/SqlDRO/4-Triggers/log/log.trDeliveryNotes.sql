IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fdDeliveryNotes]'))
	Drop Trigger [log].[fdDeliveryNotes]
GO

Create Trigger [log].[fdDeliveryNotes] On [log].[DeliveryNotes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [log].[DeliveryNotesDocs] Where DocID In 
			(Select DocID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
