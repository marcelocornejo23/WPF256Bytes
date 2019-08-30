IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdCustomerGroups]'))
	Drop Trigger [sal].[fdCustomerGroups]
GO

Create Trigger [sal].[fdCustomerGroups] On [sal].[CustomerGroups] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[CustomerGroupsDetail] Where GroupID In 
			(Select GroupID From Deleted)
		Delete From [sal].[CustomerGroupsUserAccess] Where GroupID In 
			(Select GroupID From Deleted)
		Delete From [sal].[CustomerGroupsProfileAccess] Where GroupID In 
			(Select GroupID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO