IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[dbo].[ufnGetUserMenu]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[ufnGetUserMenu]
GO
Create Function [dbo].[ufnGetUserMenu]
(
	@UserLog varchar(20)
)
Returns Table
As
Return
(	
	Select a.MenuID
		From [dbo].[Menu] a
		Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID
			and UserID=(Select UserID From [dbo].[Users] Where rtrim(UserName)=@UserLog)
		Where (Select case when UserGroupID=1 and UserProfileID=1 then 1 else 0 end  
			From [dbo].[Users] Where rtrim(UserName)=@UserLog)=1
			or isnull(b.IsVisible,0)=1
)
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspRepPermissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepPermissions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsPermissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsPermissions]
	IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsPermisAdmin]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsPermisAdmin]
GO

Create Procedure [dbo].[uspRepPermissions]
(
	@UserID int,
	@UserGroupID tinyint,@UserProfileID tinyint,
	@PadID Tinyint,@IsCustom bit,@UserLog varchar(20)
)
--EXEC [dbo].[uspRepPermissions] 0,0,0,0,0,'MARCELO.CORNEJO'
--EXEC [dbo].[uspRepPermissions] 0,0,0,0,0,'CLAUDIA.MARSHALL'
--EXEC [dbo].[uspRepPermissions] 0,0,0,0,1,'CLAUDIA.MARSHALL'

As
Begin
	Begin Try
		Select a.UserID,UserName=isnull(f.UserName,''),
			f.UserGroupID,UserGroupName=isnull(g.Name,''),
			f.UserProfileID,UserProfileName=isnull(h.Name,''),
			b.SubMenu,a.MenuID,MenuName=b.Header,b.OrdNum,b.Note,
			PadName=isnull(c.Name,''),PadOrdNum=isnull(c.OrdNum,0),
			UserLevelID=a.UserLevelID,UserLevelName=isnull(d.Name,''),
			TemplateID=a.TemplateID,TemplateName=isnull(e.Name,''),
			a.IsVisible,a.IsEnabled,a.IsCustom,IsFilter=isnull(z.IsFilter,0),
			IsShortCut=case when i.MenuID=null then 0 else 1 end,
			a.IsEnabledQ,a.IsEnabledR,a.IsEnabledI,
			a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
			From [dbo].[Permissions] a
			Left Outer Join [dbo].[Menu] b On a.MenuID=b.MenuID
			Left Outer Join [dbo].[PadMenu] c On b.PadID=c.PadID
			Left Outer Join [dbo].[UserLevels] d On a.UserLevelID=d.UserLevelID
			Left Outer Join [dbo].[Templates] e On a.TemplateID=e.TemplateID
			Left Outer Join [dbo].[Users] f On a.UserID=f.UserID
			Left Outer Join [dbo].[UserGroups] g On f.UserGroupID=g.UserGroupID
			Left Outer Join [dbo].[UserProfiles] h On f.UserProfileID=h.UserProfileID
			Left Outer Join [dbo].[MenuUsers] i On a.UserID=i.UserID
				and a.MenuID=i.MenuID
			Left Outer Join [dbo].[vUsersAccessFilters] z On a.UserID=z.UserID
				and b.AccessFilterID=z.AccessFilterID
			Where (a.UserID=@UserID or @UserID=0)
				and (f.UserGroupID=@UserGroupID or @UserGroupID=0)
				and (f.UserProfileID=@UserProfileID or @UserProfileID=0)
				and (b.PadID=@PadID OR @PadID=0)
				and a.MenuID In (Select MenuID From [dbo].[ufnGetUserMenu](@UserLog))
				and a.UserID in (Select UserID From [dbo].[ufnGetUserAdmins](@UserLog))
				and (a.IsCustom=@IsCustom or @IsCustom=0)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspGetRegsPermissions] 
(
	@UserID int,@SUserID int,
	@PadID int,@UserLog varchar(20)
)
As
--EXEC [dbo].[uspGetRegsPermissions] 2,2,0,'MARCELO.CORNEJO'
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @UserGroupID int,@UserProfileID int
		Select @UserGroupID=UserGroupID,@UserProfileID=UserProfileID
			From [dbo].[Users] Where UserID=@UserID
		Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
			a.SubMenu,a.MenuID,MenuName=a.Header,a.OrdNum,
			a.Note,a.ParentControl,
			UserID=@UserID,
			UserGroupID=0,
			UserProfileID=0,
			UserLevelID=isnull(c.UserLevelID,3),
			UserLevelName=isnull(d.Name,''),
			c.IsVisible,c.IsEnabled,
			IsShortCut=case when c.IsVisible is null then null 
				when f.MenuID is null then 0 else 1 end,
			TemplateID=ISNULL(c.TemplateID,0),
			TemplateName=ISNULL(e.Name,''),
			c.IsEnabledQ,c.IsEnabledR,c.IsEnabledI,	
			c.IsEnabledU,c.IsEnabledD,c.IsEnabledS,
			IsFilter=isnull(y.IsFilter,0),MenuIsFilter=isnull(z.IsFilter,0),
			IsCustom=isnull(c.IsCustom,0)
			From [dbo].[Menu] a
			Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
			Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
				and c.UserID=@SUserID
			Left Outer Join [dbo].[UserLevels] d On isnull(c.UserLevelID,3)=d.UserLevelID
			Left Outer Join [dbo].[Templates] e On e.TemplateID=c.TemplateID
			Left Outer Join [dbo].[MenuUsers] f On a.MenuID=f.MenuID
				and f.UserID=@SUserID
			Left Outer Join [dbo].[vUsersAccessFilters] y On c.UserID=y.UserID
				and a.AccessFilterID=y.AccessFilterID
			Left Outer Join [dbo].[vUsersAccessFilters] z On @SUserID=z.UserID
				and a.AccessFilterID=z.AccessFilterID
			Where a.PadID=@PadID or @PadID=0
				and a.MenuID In (Select MenuID From [dbo].[ufnGetUserMenu](@UserLog))
		Union
		Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
			a.SubMenu,a.MenuID,MenuName=a.Header,a.OrdNum,
			a.Note,a.ParentControl,
			UserID=0,
			UserGroupID=@UserGroupID,
			UserProfileID=@UserProfileID,
			UserLevelID=isnull(c.UserLevelID,3),
			UserLevelName=isnull(d.Name,''),
			c.IsVisible,c.IsEnabled,c.IsShortCut,
			TemplateID=ISNULL(c.TemplateID,0),
			TemplateName=ISNULL(e.Name,''),
			c.IsEnabledQ,c.IsEnabledR,c.IsEnabledI,	
			c.IsEnabledU,c.IsEnabledD,c.IsEnabledS,
			IsFilter=0,MenuIsFilter=0,IsCustom=0
			From [dbo].[Menu] a
			Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
			Left Outer Join [dbo].[PermissionGroups] c On a.MenuID=c.MenuID
				and c.UserGroupID=@UserGroupID
				and c.UserProfileID=@UserProfileID
			Left Outer Join [dbo].[UserLevels] d On c.UserLevelID=d.UserLevelID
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

Create Procedure [dbo].[uspGetRegsPermisAdmin] 
(
	@UserLog varchar(20)
)
As
--EXEC [dbo].[uspGetRegsPermisAdmin] 'MARCELO.CORNEJO'
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @UserID int=(Select Top 1 UserID From [dbo].[Users] Where rtrim(UserName)=@UserLog)
		If @UserID=1
			Select MenuID,IsVisible=1,IsEnabled=1,
				IsEnabledQ=1,IsEnabledR=1,IsEnabledI=1,IsEnabledU=1,IsEnabledS=1,IsEnabledD=1
				From [dbo].[Menu]
		Else
			Select MenuID,IsVisible,IsEnabled,
				IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledS,IsEnabledD
				From [dbo].[Permissions]
				Where UserID=@UserID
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
	OBJECT_ID(N'[dbo].[uspUpdRegsPermissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsPermissions]
GO
Create Procedure [dbo].[uspUpdRegsPermissions]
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
			Delete a From [dbo].[Permissions] a,
				(Select UserID,MenuID
					From OpenXml (@iDoc,@XmlPath,2)
						With (UserID int,MenuID int,IsVisible bit)
					Where IsVisible=0) b
				Where a.UserID=b.UserID and a.MenuID=b.MenuID

			Update [dbo].[Permissions]
				Set IsVisible=z.IsVisible,IsEnabled=z.IsEnabled,
					UserLevelID=z.UserLevelID,TemplateID=z.TemplateID,
					IsEnabledQ=z.IsEnabledQ,IsEnabledR=z.IsEnabledR,
					IsEnabledI=z.IsEnabledI,IsEnabledU=z.IsEnabledU,
					IsEnabledD=z.IsEnabledD,IsEnabledS=z.IsEnabledS,
					IsCustom=z.IsCustom
				From [dbo].[Permissions] y,
				(Select UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,IsCustom,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,MenuID int,IsVisible bit,IsEnabled bit,IsCustom bit,
						UserLevelID int,TemplateID int,IsEnabledQ bit,IsEnabledR bit,
						IsEnabledI bit,IsEnabledU bit,IsEnabledD bit,IsEnabledS bit)) z
				Where y.UserID=z.UserID and y.MenuID=z.MenuID

			Insert Into [dbo].[Permissions]
				(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,IsCustom,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)
				Select x.UserID,x.MenuID,x.IsVisible,x.IsEnabled,x.UserLevelID,x.TemplateID,x.IsCustom,
					x.IsEnabledQ,x.IsEnabledR,x.IsEnabledI,x.IsEnabledU,x.IsEnabledD,x.IsEnabledS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,MenuID int,IsVisible bit,IsEnabled bit,IsCustom bit,
						UserLevelID int,TemplateID int,IsEnabledQ bit,IsEnabledR bit,
						IsEnabledI bit,IsEnabledU bit,IsEnabledD bit,IsEnabledS bit) x
					Left Outer Join [dbo].[Permissions] y On y.UserID=x.UserID
						and y.MenuID=x.MenuID
					Where y.MenuID is null and x.IsVisible=1

			Insert Into [dbo].[MenuUsers]
				(UserID,MenuID,OrdNum,IsOpen)
				Select a.UserID,a.MenuID,(d.OrdNum*1000)+c.OrdNum,0
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,MenuID int,IsVisible bit,IsShortCut bit) a
					Left Outer Join [dbo].[MenuUsers] b On a.UserID=b.UserID
						and a.MenuID=b.MenuID
					Left Outer Join [dbo].[Menu] c On a.MenuID=c.MenuID
					Left Outer Join [dbo].[PadMenu] d On c.PadID=d.PadID
					Where a.IsVisible=1 and a.IsShortCut=1 
						and b.UserID is null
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

