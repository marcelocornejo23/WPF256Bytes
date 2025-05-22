Create Or Alter Trigger [sal].[fdTenders] On [sal].[Tenders] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[TendersDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[TendersDatAdc] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[TendersDatCos] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
