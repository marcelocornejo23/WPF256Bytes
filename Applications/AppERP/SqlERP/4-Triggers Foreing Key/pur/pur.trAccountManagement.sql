IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[idAccountManagement]'))
	Drop Trigger [pur].[idAccountManagement]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiAccountManagementDocs]'))
	Drop Trigger [pur].[fiAccountManagementDocs]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdAccountManagementDocs]'))
	Drop Trigger [pur].[fdAccountManagementDocs]
GO

Create Trigger [pur].[idAccountManagement] On [pur].[AccountManagement] Instead Of Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[AccountManagementDocs] Where DocID In 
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

Create Trigger [pur].[fiAccountManagementDocs] On [pur].[AccountManagementDocs] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Accounts]
			Set State=y.State
			From [pur].[Accounts] x,
			(Select a.DocID,b.State From Inserted a
				Left Outer Join [pur].[AccountManagement] b	On a.ManageID=b.ManageID) y
			Where x.DocID=y.DocID			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fdAccountManagementDocs] On [pur].[AccountManagementDocs] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Accounts]
			Set State=case when AmountPay+AmountPan>=AmountDoc then 'X' else ' ' end
			From [pur].[Accounts] x,
			(Select a.DocID,b.State From Deleted a
				Left Outer Join [pur].[AccountManagement] b	On a.ManageID=b.ManageID) y
			Where x.DocID=y.DocID			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO