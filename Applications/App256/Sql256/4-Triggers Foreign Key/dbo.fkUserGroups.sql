IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboUserGroupForms_dboUserGroups_Cascade')
	ALTER TABLE [dbo].[UserGroupForms] DROP CONSTRAINT [FK_dboUserGroupForms_dboUserGroups_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserGroups' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'UserGroupForms' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[UserGroupForms]
		   ADD CONSTRAINT FK_dboUserGroupForms_dboUserGroups_Cascade
		   FOREIGN KEY (UserGroupID) REFERENCES [dbo].[UserGroups](UserGroupID) ON DELETE CASCADE
	END
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fdUserGroups]'))
	Drop Trigger [dbo].[fdUserGroups]
GO

Create Trigger [dbo].[fdUserGroups] On [dbo].[UserGroups] For Delete As
Begin
	Set NoCount On
	Begin Try
		Delete From [dbo].[PermissionGroups]
			Where UserGroupID In (Select UserGroupID From Deleted)
		Delete From [dbo].[MenuUsers] 
			Where UserGroupID In (Select UserGroupID From Deleted)
				and UserID=0
		Delete From [dbo].[KeyBindings] 
			Where UserGroupID In (Select UserGroupID From Deleted)
				and UserID=0
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO
