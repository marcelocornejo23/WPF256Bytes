IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fuPermissionGroups]'))
	Drop Trigger [dbo].[fuPermissionGroups]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fdPermissionGroups]'))
	Drop Trigger [dbo].[fdPermissionGroups]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fiPermissionGroups]'))
	Drop Trigger [dbo].[fiPermissionGroups]
GO

Create Trigger [dbo].[fiPermissionGroups] On [dbo].[PermissionGroups] For Insert As
Begin
	Set NoCount On
	Begin Try
		Insert Into [dbo].[Permissions]
			(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,
				TemplateID,IsEnabledQ,IsEnabledR,IsEnabledI,
				IsEnabledU,IsEnabledD,IsEnabledS)
			Select b.UserID,a.MenuID,a.IsVisible,a.IsEnabled,
				a.UserLevelID,a.TemplateID,a.IsEnabledQ,a.IsEnabledR,
				a.IsEnabledI,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where c.MenuID is not null and a.IsVisible=1
		Insert Into [dbo].[MenuUsers]
			(UserID,MenuID,OrdNum)
			Select a.UserID,b.MenuID,(d.OrdNum*1000)+c.OrdNum
				From Inserted a		
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[MenuUsers] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where c.MenuID is not null 
					and a.IsVisible=1				
					and a.IsShortCut=1
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO