IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspRepPermissionGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepPermissionGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsPermissionGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsPermissionGroups]
GO

Create Procedure [dbo].[uspRepPermissionGroups]
(
	@UserGroupID tinyint,@UserProfileID tinyint,
	@PadID Tinyint,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.UserGroupID,UserGroupName=isnull(f.Name,''),
			a.UserProfileID,UserProfileName=isnull(g.Name,''),
			b.SubMenu,a.MenuID,MenuName=b.Header,b.OrdNum,b.Note,
			PadName=isnull(c.Name,''),PadOrdNum=isnull(c.OrdNum,0),
			UserLevelID=a.UserLevelID,UserLevelName=isnull(d.Name,''),
			TemplateID=a.TemplateID,TemplateName=isnull(e.Name,''),
			a.IsVisible,a.IsEnabled,a.IsShortCut,
			a.IsEnabledQ,a.IsEnabledR,a.IsEnabledI,
			a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
			From [dbo].[PermissionGroups] a
			Left Outer Join [dbo].[Menu] b On a.MenuID=b.MenuID
			Left Outer Join [dbo].[PadMenu] c On b.PadID=c.PadID
			Left Outer Join [dbo].[UserLevels] d On a.UserLevelID=d.UserLevelID
			Left Outer Join [dbo].[Templates] e On a.TemplateID=e.TemplateID
			Left Outer Join [dbo].[UserGroups] f On a.UserGroupID=f.UserGroupID
			Left Outer Join [dbo].[UserProfiles] g On a.UserProfileID=g.UserProfileID
			Where (a.UserGroupID=@UserGroupID or @UserGroupID=0)
				and (a.UserProfileID=@UserProfileID or @UserProfileID=0)
				and (b.PadID=@PadID OR @PadID=0)
				and a.MenuID In (Select MenuID From [dbo].[ufnGetUserMenu](@UserLog))
				and a.UserGroupID In (Select UserGroupID From [dbo].[ufnGetUserGroupAdmins](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspGetRegsPermissionGroups] 
	(
		@UserGroupID int,@UserProfileID int,
		@SUserGroupID int,@SUserProfileID int,
		@PadID int,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
			a.SubMenu,a.MenuID,MenuName=a.Header,a.OrdNum,
			a.Note,a.ParentControl,
			UserGroupID=@UserGroupID,
			UserProfileID=@UserProfileID,
			UserLevelID=isnull(c.UserLevelID,3),
			UserLevelName=isnull(d.Name,''),
			c.IsVisible,c.IsEnabled,c.IsShortCut,
			TemplateID=ISNULL(c.TemplateID,0),
			TemplateName=ISNULL(e.Name,''),
			c.IsEnabledQ,c.IsEnabledR,c.IsEnabledI,	
			c.IsEnabledU,c.IsEnabledD,c.IsEnabledS
			From [dbo].[Menu] a
			Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
			Left Outer Join [dbo].[PermissionGroups] c On a.MenuID=c.MenuID
				and c.UserGroupID=@SUserGroupID
				and c.UserProfileID=@SUserProfileID
			Left Outer Join [dbo].[UserLevels] d On isnull(c.UserLevelID,3)=d.UserLevelID
			Left Outer Join [dbo].[Templates] e On e.TemplateID=c.TemplateID
			Where a.PadID=@PadID or @PadID=0
				and a.MenuID In (Select MenuID From [dbo].[ufnGetUserMenu](@UserLog))
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsPermissionGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsPermissionGroups]
GO
Create Procedure [dbo].[uspUpdRegsPermissionGroups]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete a From [dbo].[PermissionGroups] a,
				(Select UserGroupID,UserProfileID,MenuID
					From OpenXml (@iDoc,@XmlPath,2)
						With (UserGroupID int,UserProfileID int,MenuID int,IsVisible bit)
					Where IsVisible=0) b
				Where a.UserGroupID=b.UserGroupID 
					and a.UserProfileID=b.UserProfileID
					and a.MenuID=b.MenuID

			Update [dbo].[PermissionGroups]
				Set IsVisible=z.IsVisible,IsEnabled=z.IsEnabled,
					UserLevelID=z.UserLevelID,TemplateID=z.TemplateID,
					IsEnabledQ=z.IsEnabledQ,IsEnabledR=z.IsEnabledR,
					IsEnabledI=z.IsEnabledI,IsEnabledU=z.IsEnabledU,
					IsEnabledD=z.IsEnabledD,IsEnabledS=z.IsEnabledS,
					IsShortCut=z.IsShortCut
				From [dbo].[PermissionGroups] y,
				(Select UserGroupID,UserProfileID,MenuID,IsVisible,IsEnabled,
					UserLevelID,TemplateID,IsShortCut,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserProfileID int,MenuID int,IsVisible bit,IsEnabled bit,
						IsShortCut bit,UserLevelID int,TemplateID int,IsEnabledQ bit,IsEnabledR bit,
						IsEnabledI bit,IsEnabledU bit,IsEnabledD bit,IsEnabledS bit)) z
				Where y.UserGroupID=z.UserGroupID and y.UserProfileID=z.UserProfileID
					and y.MenuID=z.MenuID

			Insert Into [dbo].[PermissionGroups]
				(UserGroupID,UserProfileID,MenuID,IsVisible,IsEnabled,
					UserLevelID,TemplateID,IsShortCut,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)
				Select x.UserGroupID,x.UserProfileID,x.MenuID,x.IsVisible,x.IsEnabled,
					x.UserLevelID,x.TemplateID,x.IsShortCut,
					x.IsEnabledQ,x.IsEnabledR,x.IsEnabledI,x.IsEnabledU,x.IsEnabledD,x.IsEnabledS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserProfileID int,MenuID int,IsVisible bit,IsEnabled bit,
						IsShortCut bit,UserLevelID int,TemplateID int,IsEnabledQ bit,IsEnabledR bit,
						IsEnabledI bit,IsEnabledU bit,IsEnabledD bit,IsEnabledS bit) x
					Left Outer Join [dbo].[PermissionGroups] y On x.UserGroupID=y.UserGroupID
						and x.UserProfileID=y.UserProfileID and x.MenuID=y.MenuID
					Where y.MenuID Is Null and x.IsVisible=1
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
