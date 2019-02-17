IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[idAccountManagement]'))
	Drop Trigger [sal].[idAccountManagement]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiAccountManagementDocs]'))
	Drop Trigger [sal].[fiAccountManagementDocs]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdAccountManagementDocs]'))
	Drop Trigger [sal].[fdAccountManagementDocs]
GO

Create Trigger [sal].[idAccountManagement] On [sal].[AccountManagement] Instead Of Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[AccountManagementDocs] Where DocID In 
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

Create Trigger [sal].[fiAccountManagementDocs] On [sal].[AccountManagementDocs] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[Accounts]
			Set State=y.State
			From [sal].[Accounts] x,
			(Select a.DocID,b.State From Inserted a
				Left Outer Join [sal].[AccountManagement] b	On a.ManageID=b.ManageID) y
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

Create Trigger [sal].[fdAccountManagementDocs] On [sal].[AccountManagementDocs] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[Accounts]
			Set State=case when AmountPay+AmountPan>=AmountDoc then 'X' else ' ' end
			From [sal].[Accounts] x,
			(Select a.DocID,b.State From Deleted a
				Left Outer Join [sal].[AccountManagement] b	On a.ManageID=b.ManageID) y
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