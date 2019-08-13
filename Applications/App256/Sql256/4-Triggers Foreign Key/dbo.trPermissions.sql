IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fdPermissions]'))
	Drop Trigger [dbo].[fdPermissions]
GO

Create Trigger [dbo].[fdPermissions] On [dbo].[Permissions] For Delete As
Begin
	Set NoCount On
	Begin Try
		Delete a From [dbo].[MenuUsers] a,
			(Select b.UserID,a.MenuID
				From Deleted a
				Left Outer Join [dbo].[MenuUsers] b 
					On a.UserID=b.UserID
						and a.MenuID=b.MenuID) b
			Where a.UserID=b.UserID and a.MenuID=b.MenuID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO
