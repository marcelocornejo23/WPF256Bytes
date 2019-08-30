IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdSupplierGroups]'))
	Drop Trigger [pur].[fdSupplierGroups]
GO

Create Trigger [pur].[fdSupplierGroups] On [pur].[SupplierGroups] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[SupplierGroupsDetail] Where GroupID In 
			(Select GroupID From Deleted)
		Delete From [pur].[SupplierGroupsUserAccess] Where GroupID In 
			(Select GroupID From Deleted)
		Delete From [pur].[SupplierGroupsProfileAccess] Where GroupID In 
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