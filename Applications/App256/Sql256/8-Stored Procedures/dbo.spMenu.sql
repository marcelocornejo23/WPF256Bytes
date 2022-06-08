IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetFileTypesMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetFileTypesMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetMenuFly]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetMenuFly]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetMenuTop]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetMenuTop]
GO	

Create or Alter Procedure [dbo].[uspGetMenuFly]
	(@UserName Char(20))
As
Begin
	Declare @Active bit,@UserID int,@OpenMenu bit,@UserGroupID tinyint
	Select @Active=Active,@UserID=UserID,@OpenMenu=OpenMenu,
		@UserGroupID=UserGroupID
		From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Declare @DefaultActive bit=
		case when @UserGroupID=1 then 1 else 0 end,
			@DefaultLevel tinyint=
		case when @UserGroupID=1 then 1 else 3 end
	If @Active=1
		Select UserID=@Userid,OpenMenu=@OpenMenu,a.MenuID,a.PadOrdNum,a.PadName,a.OrdNum,a.SubMenu,a.Header,
			PadID=isnull(d.padid,0),a.AssemblyName,a.ParentControl,
			UserControl=case when e.UserControl is not null 
				then e.UserControl else a.UserControl end,
			a.Icon,a.Parameter,
			IsEnabled=case when a.MenuID=0 then 1 else isnull(b.IsEnabled,@DefaultActive) end,
			UserLevelID=isnull(b.UserLevelID,@DefaultLevel),
			TemplateID=isnull(b.TemplateID,0),
			IsEnabledQ=isnull(b.IsEnabledQ,@DefaultActive),
			IsEnabledR=isnull(b.IsEnabledR,@DefaultActive),
			IsEnabledI=isnull(b.IsEnabledI,@DefaultActive),
			IsEnabledU=isnull(b.IsEnabledU,@DefaultActive),
			IsEnabledD=isnull(b.IsEnabledD,@DefaultActive),
			IsEnabledS=isnull(b.IsEnabledS,@DefaultActive),
			Attachments=case when (Select COUNT(MenuID) From [dbo].[FileTypesMenu] Where MenuID=a.MenuID)>0 then 1 else 0 end
			From [dbo].[vPadMenu] a
			Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID 
				and b.UserID=@UserID
			Left Outer Join [dbo].[vPadPermissions] c On a.PadID=c.PadID
				and c.UserID=@UserID
			Left Outer Join [dbo].[vSubMenuPermissions] d On a.PadID=d.PadID
				and a.Header=d.SubMenu and d.UserID=@UserID and a.Icon='SubMenu'
			Left Outer Join [dbo].[Templates] e On b.TemplateID=e.TemplateID
			Where case when a.AssemblyName='Wpf256' then 0
				when a.Icon='SubMenu' and d.PadID is not null then 1
				when a.Icon<>'SubMenu' and
					(((b.UserID=@UserID and b.IsVisible=1) or @UserGroupID=1)
						OR (a.MenuID=0 and c.PadID is not null))  then 1
				else 0 end=1
End
GO

Create or Alter Procedure [dbo].[uspGetMenuTop]
	(@UserName Char(20))
As
Begin
	Declare @Active bit,@UserID int,@UserGroupID tinyint
	Select @Active=Active,@UserID=UserID,@UserGroupID=UserGroupID
		From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Declare @DefaultActive bit=
		case when @UserGroupID=1 then 1 else 0 end,
			@DefaultLevel tinyint=
		case when @UserGroupID=1 then 1 else 3 end
	If @Active=1
		Select a.MenuID,a.SubMenu,a.Header,d.OrdNum,PadName=isnull(e.Name,''),
			a.AssemblyName,a.ParentControl,
			UserControl=case when f.UserControl is not null 
				then f.UserControl else a.UserControl end,
			a.Icon,a.Parameter,
			IsEnabled=isnull(b.IsEnabled,@DefaultActive),
			UserLevelID=isnull(b.UserLevelID,@DefaultLevel),
			TemplateID=isnull(b.TemplateID,0),
			IsEnabledQ=isnull(b.IsEnabledQ,@DefaultActive),
			IsEnabledR=isnull(b.IsEnabledR,@DefaultActive),
			IsEnabledI=isnull(b.IsEnabledI,@DefaultActive),
			IsEnabledU=isnull(b.IsEnabledU,@DefaultActive),
			IsEnabledD=isnull(b.IsEnabledD,@DefaultActive),
			IsEnabledS=isnull(b.IsEnabledS,@DefaultActive),
			Attachments=case when (Select COUNT(MenuID) From [dbo].[FileTypesMenu] Where MenuID=a.MenuID)>0 then 1 else 0 end,
			IsOpen=isnull(d.IsOpen,0)
			From [dbo].[Menu] a
			Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID 
				and b.UserID=@UserID
			Left Outer Join [dbo].[ufnMenuUsers](@UserID) d On a.MenuID=d.MenuID
			Left Outer Join [dbo].[PadMenu] e On a.PadID=e.PadID
			Left Outer Join [dbo].[Templates] f On b.TemplateID=f.TemplateID
			Where d.MenuID is not null 
				and b.IsVisible=1
				and d.OrdNum is not null
End
GO

Create Procedure [dbo].[uspGetKeyBindings]
	(@UserName Char(20))
As
Begin
	Declare @UserID int
	Select @UserID=UserID From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Select UserID,KeyGesture,[WriteText]
		From [dbo].[ufnKeyBindings](@UserID) 
End
GO

Create Procedure [dbo].[uspGetFileTypesMenu]
	(@UserName Char(20))
As
Begin
	Declare @UserID int,@UserGroupID tinyint
	Select @UserID=UserID,@UserGroupID=UserGroupID
		From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Select a.MenuID,y.FileTypeID,z.Name
		From [dbo].[vPadMenu] a
		Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID 
			and b.UserID=@UserID
		Left Outer Join [dbo].[vPadPermissions] c On a.PadID=c.PadID
			and c.UserID=@UserID
		Left Outer Join [dbo].[FileTypesMenu] y On a.MenuID=y.MenuID
		Left Outer Join [dbo].[FileTypes] z On y.FileTypeID=z.FileTypeID
		Where (((b.UserID=@UserID and b.IsVisible=1) or @UserGroupID=1)
		    or (a.MenuID=0 and c.PadID is not null)) and y.MenuID Is Not Null
End
GO
