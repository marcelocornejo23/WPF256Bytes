Create Or Alter Trigger [pur].[fdLabPricesList] On [pur].[LabPricesList] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[LabPricesListProducts] Where DocID In 
			(Select DocID From Deleted)
		Delete From [pur].[LabPricesListColsDefs] Where DocID In 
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
