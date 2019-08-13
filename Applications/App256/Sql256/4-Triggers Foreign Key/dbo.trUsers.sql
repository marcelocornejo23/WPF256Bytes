IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fuUsers]'))
	Drop Trigger [dbo].[fuUsers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fdUsers]'))
	Drop Trigger [dbo].[fdUsers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fiUsers]'))
	Drop Trigger [dbo].[fiUsers]
GO

Create Trigger [dbo].[fiUsers] On [dbo].[Users] For Insert As
Begin
	Set NoCount On
	Begin Try
		Insert Into [dbo].[Permissions]
			(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,
				TemplateID,IsEnabledQ,IsEnabledR,IsEnabledI,
				IsEnabledU,IsEnabledD,IsEnabledS)
			Select a.UserID,b.MenuID,b.IsVisible,b.IsEnabled,
				b.UserLevelID,b.TemplateID,b.IsEnabledQ,b.IsEnabledR,
				b.IsEnabledI,b.IsEnabledU,b.IsEnabledD,b.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[PermissionGroups] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Where b.MenuID is not null and b.IsVisible=1	
		Insert Into [dbo].[MenuUsers]
			(UserID,MenuID,OrdNum)
			Select a.UserID,b.MenuID,(d.OrdNum*1000)+c.OrdNum
				From Inserted a
				Left Outer Join [dbo].[PermissionGroups] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Menus] c On b.MenuID=c.MenuID
				Left Outer Join [dbo].[PadMenu] d On c.PadID=d.PadID
				Where b.IsShortCut=1 and b.IsVisible=1						
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

Create Trigger [dbo].[fdUsers] On [dbo].[Users] For Delete As
Begin
	Set NoCount On
	Begin Try
		Delete From [dbo].[Permissions]
			Where UserID In (Select UserID From Deleted)
		Delete From [dbo].[MenuUsers] 
			Where UserID In (Select UserID From Deleted)
		Delete From [dbo].[KeyBindings] 
			Where UserID In (Select UserID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

Create Trigger [dbo].[fuUsers] On [dbo].[Users] For Update As
Begin
	Set NoCount On
	Begin Try
		If Update(UserProfileID)
			Begin
				Delete From [dbo].[Permissions] Where UserID In
					(Select UserID From Deleted)
				Delete From [dbo].[MenuUsers] Where UserID In
					(Select UserID From Deleted)
				Insert Into [dbo].[Permissions]
					(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,
						TemplateID,IsEnabledQ,IsEnabledR,IsEnabledI,
						IsEnabledU,IsEnabledD,IsEnabledS)
					Select a.UserID,b.MenuID,b.IsVisible,b.IsEnabled,
						b.UserLevelID,b.TemplateID,b.IsEnabledQ,b.IsEnabledR,
						b.IsEnabledI,b.IsEnabledU,b.IsEnabledD,b.IsEnabledS
						From Inserted a
						Left Outer Join [dbo].[PermissionGroups] b 
							On a.UserGroupID=b.UserGroupID 
								and a.UserProfileID=b.UserProfileID
						Where b.MenuID is not null and b.IsVisible=1		
				Insert Into [dbo].[MenuUsers]
					(UserID,MenuID,OrdNum)
					Select a.UserID,b.MenuID,(d.OrdNum*1000)+c.OrdNum
						From Inserted a
						Left Outer Join [dbo].[PermissionGroups] b 
							On a.UserGroupID=b.UserGroupID 
								and a.UserProfileID=b.UserProfileID
						Left Outer Join [dbo].[Menus] c On b.MenuID=c.MenuID
						Left Outer Join [dbo].[PadMenu] d On c.PadID=d.PadID
						Where b.IsShortCut=1 and b.IsVisible=1	
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO