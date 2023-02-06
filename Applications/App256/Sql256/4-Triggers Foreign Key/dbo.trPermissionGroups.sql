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
				Where b.UserID is not null
					and c.MenuID is null and a.IsVisible=1

		Update [dbo].[Permissions]
			Set IsVisible=z.IsVisible,IsEnabled=z.IsEnabled,
				UserLevelID=z.UserLevelID,TemplateID=z.TemplateID,
				IsEnabledQ=z.IsEnabledQ,IsEnabledR=z.IsEnabledR,
				IsEnabledI=z.IsEnabledI,IsEnabledU=z.IsEnabledU,
				IsEnabledD=z.IsEnabledD,IsEnabledS=z.IsEnabledS
			From [dbo].[Permissions] y,
			(Select b.UserID,a.MenuID,a.IsVisible,a.IsEnabled,
				a.UserLevelID,a.TemplateID,a.IsEnabledQ,a.IsEnabledR,
				a.IsEnabledI,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where a.IsVisible=1	and c.IsCustom=0) z
			Where y.UserID=z.UserID and y.MenuID=z.MenuID

		Update [dbo].[Permissions]
			Set IsCustom=0
			From [dbo].[Permissions] y,
			(Select b.UserID,a.MenuID,a.IsVisible,a.IsEnabled,
				a.UserLevelID,a.TemplateID,a.IsEnabledQ,a.IsEnabledR,
				a.IsEnabledI,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where a.IsVisible=1
					and c.IsCustom=1
					and a.IsVisible=c.IsVisible
					and a.IsEnabled=c.IsEnabled
					and a.UserLevelID=c.UserLevelID
					and a.TemplateID=c.TemplateID
					and a.IsEnabledQ=c.IsEnabledQ
					and a.IsEnabledR=c.IsEnabledR
					and a.IsEnabledI=c.IsEnabledI
					and a.IsEnabledU=c.IsEnabledU
					and a.IsEnabledD=c.IsEnabledD
					and a.IsEnabledS=c.IsEnabledS) z
			Where y.UserID=z.UserID and y.MenuID=z.MenuID

		Insert Into [dbo].[MenuUsers]
			(UserID,MenuID,OrdNum,IsOpen)
			Select b.UserID,a.MenuID,(e.OrdNum*1000)+d.OrdNum,0
				From Inserted a		
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[MenuUsers] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Left Outer Join [dbo].[Menu] d On a.MenuID=d.MenuID
				Left Outer Join [dbo].[PadMenu] e On d.PadID=e.PadID
				Where b.UserID is not null
					and c.MenuID is null 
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

Create Trigger [dbo].[fuPermissionGroups] On [dbo].[PermissionGroups] For Update As
Begin
	Set NoCount On
	Begin Try
		Delete a From [dbo].[Permissions] a,
			(Select b.UserID,a.MenuID
				From Deleted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where a.IsVisible=0
					and c.MenuID is not null 
					and c.IsCustom=0) b
			Where a.UserID=b.UserID and a.MenuID=b.MenuID

		Update [dbo].[Permissions]
			Set IsVisible=z.IsVisible,IsEnabled=z.IsEnabled,
				UserLevelID=z.UserLevelID,TemplateID=z.TemplateID,
				IsEnabledQ=z.IsEnabledQ,IsEnabledR=z.IsEnabledR,
				IsEnabledI=z.IsEnabledI,IsEnabledU=z.IsEnabledU,
				IsEnabledD=z.IsEnabledD,IsEnabledS=z.IsEnabledS
			From [dbo].[Permissions] y,
			(Select b.UserID,a.MenuID,a.IsVisible,a.IsEnabled,
				a.UserLevelID,a.TemplateID,a.IsEnabledQ,a.IsEnabledR,
				a.IsEnabledI,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where a.IsVisible=1	and c.IsCustom=0) z
			Where y.UserID=z.UserID and y.MenuID=z.MenuID

		Update [dbo].[Permissions]
			Set IsCustom=0
			From [dbo].[Permissions] y,
			(Select b.UserID,a.MenuID,a.IsVisible,a.IsEnabled,
				a.UserLevelID,a.TemplateID,a.IsEnabledQ,a.IsEnabledR,
				a.IsEnabledI,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where c.MenuID is not null and a.IsVisible=1
					and c.IsCustom=1
					and a.IsVisible=c.IsVisible
					and a.IsEnabled=c.IsEnabled
					and a.UserLevelID=c.UserLevelID
					and a.TemplateID=c.TemplateID
					and a.IsEnabledQ=c.IsEnabledQ
					and a.IsEnabledR=c.IsEnabledR
					and a.IsEnabledI=c.IsEnabledI
					and a.IsEnabledU=c.IsEnabledU
					and a.IsEnabledD=c.IsEnabledD
					and a.IsEnabledS=c.IsEnabledS) z
			Where y.UserID=z.UserID and y.MenuID=z.MenuID

		Insert Into [dbo].[Permissions]
			(UserID,MenuID,IsVisible,IsEnabled,
				UserLevelID,TemplateID,IsEnabledQ,IsEnabledR,
				IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)
			Select b.UserID,a.MenuID,a.IsVisible,a.IsEnabled,
				a.UserLevelID,a.TemplateID,a.IsEnabledQ,a.IsEnabledR,
				a.IsEnabledI,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
				From Inserted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where c.MenuID is null and a.IsVisible=1
					and b.UserID is not null

		Insert Into [dbo].[MenuUsers]
			(UserID,MenuID,OrdNum,IsOpen)
			Select b.UserID,a.MenuID,(e.OrdNum*1000)+d.OrdNum,0
				From Inserted a		
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[MenuUsers] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Left Outer Join [dbo].[Menu] d On a.MenuID=d.MenuID
				Left Outer Join [dbo].[PadMenu] e On d.PadID=e.PadID
				Where c.MenuID is null 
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

Create Trigger [dbo].[fdPermissionGroups] On [dbo].[PermissionGroups] For Delete As
Begin
	Set NoCount On
	Begin Try
		Delete a From [dbo].[Permissions] a,
			(Select b.UserID,a.MenuID
				From Deleted a
				Left Outer Join [dbo].[Users] b 
					On a.UserGroupID=b.UserGroupID 
						and a.UserProfileID=b.UserProfileID
				Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
					and b.UserID=c.UserID
				Where a.IsVisible=0
					and c.MenuID is not null 
					and c.IsCustom=0) b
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
