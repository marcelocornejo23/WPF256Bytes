IF EXISTS(SELECT 1 from sys.views where name='vMenu' and type='v')
	DROP VIEW [dbo].[vMenu]
GO

Create View [dbo].[vMenu]
As
Select a.MenuID,a.PadID,PadName=b.Name,PadIcon=b.Icon,PadOrdNum=b.OrdNum,
	a.SubMenu,a.Header,a.AssemblyName,a.ParentControl,a.UserControl,a.Icon,
	a.Parameter,a.OrdNum
	From [dbo].[Menu] a
	Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPadMenu' and type='v')
	DROP VIEW [dbo].[vPadMenu]
IF EXISTS(SELECT 1 from sys.views where name='vPadPermissions' and type='v')
	DROP VIEW [dbo].[vPadPermissions]
GO

Create View [dbo].[vPadMenu]
As
	Select PadID,PadOrdNum=OrdNum,PadName=Name,MenuID=0,SubMenu='',
		Header=Name,AssemblyName='',ParentControl='',UserControl='',
		Icon,Parameter='',OrdNum=0
		From [dbo].[PadMenu]
	Union	
	Select a.PadID,PadOrdNum=b.OrdNum,PadName=b.Name,a.MenuID,
		a.SubMenu,a.Header,a.AssemblyName,a.ParentControl,a.UserControl,
		a.Icon,a.Parameter,a.OrdNum
		From [dbo].[Menu] a
		Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
	Union	
	Select a.PadID,PadOrdNum=b.OrdNum,PadName=b.Name,MenuID=0,SubMenu='',
		Header=SubMenu,AssemblyName='',ParentControl='',UserControl='',
		Icon='SubMenu',Parameter='',OrdNum=99
		From [dbo].[Menu] a
		Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
		Where a.SubMenu<>''		
GO

Create View [dbo].[vPadPermissions]
As
Select a.PadID,b.UserID
	From [dbo].[Menu] a
	Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID
	Where b.IsEnabled=1
	Group By a.PadID,b.UserID
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetMenuFly]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetMenuFly]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetMenuTop]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetMenuTop]
GO	

IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[dbo].[ufnMenuUsers]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[ufnMenuUsers]
GO

Create Function [dbo].[ufnMenuUsers]
	(
		@UserID int
	)
Returns Table
As
Return
(	
	Select UserID,MenuID,IsOpen,OrdNum
		From [dbo].[MenuUsers]
		Where UserID=@UserID
	Union
	Select UserID,MenuID,IsOpen,OrdNum
		From [dbo].[MenuUsers]
		Where UserID=0 and UserGroupID=(Select UserGroupID From [dbo].[Users] Where UserID=@UserID)
			and MenuID Not In (Select MenuID From [dbo].[MenuUsers] Where UserID=@UserID)
	Union
	Select UserID,MenuID,IsOpen,OrdNum
		From [dbo].[MenuUsers]
		Where UserID=0 and UserGroupID=0
			and MenuID Not In (Select MenuID From [dbo].[MenuUsers] Where UserID=@UserID)
			and MenuID Not In (Select MenuID From [dbo].[MenuUsers]	Where UserID=0 
				and UserGroupID=(Select UserGroupID From [dbo].[Users] Where UserID=@UserID)
				and MenuID Not In (Select MenuID From [dbo].[MenuUsers] Where UserID=@UserID))
)
GO

IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[dbo].[ufnKeyBindings]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[ufnKeyBindings]
GO

Create Function [dbo].[ufnKeyBindings]
	(
		@UserID int
	)
Returns Table
As
Return
(	
	Select UserGroupID,UserID,KeyGesture,[WriteText]
		From [dbo].[KeyBindings]
		Where UserID=@UserID
	Union
	Select UserGroupID,UserID,KeyGesture,[WriteText]
		From [dbo].[KeyBindings]
		Where UserID=0 and UserGroupID=(Select UserGroupID From [dbo].[Users] Where UserID=@UserID)
			and KeyGesture Not In (Select KeyGesture From [dbo].[KeyBindings] Where UserID=@UserID)
	Union
	Select UserGroupID,UserID,KeyGesture,[WriteText]
		From [dbo].[KeyBindings]
		Where UserID=0 and UserGroupID=0
			and KeyGesture Not In (Select KeyGesture From [dbo].[KeyBindings] Where UserID=@UserID)
			and KeyGesture Not In (Select KeyGesture From [dbo].[KeyBindings]	Where UserID=0 
				and UserGroupID=(Select UserGroupID From [dbo].[Users] Where UserID=@UserID)
				and KeyGesture Not In (Select KeyGesture From [dbo].[KeyBindings] Where UserID=@UserID))
)
GO



Create Procedure [dbo].[uspGetMenuFly]
	(@UserName Char(20))
As
Begin
	Declare @Active bit,@UserID int,@UserGroupID tinyint,@UserLevelID tinyint
	Select @Active=Active,@UserID=UserID,
		@UserGroupID=UserGroupID,@UserLevelID=UserLevelID 
		From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Declare @DefaultActive bit=
		case when @UserGroupID=1 and @UserLevelID=1 then 1 else 0 end,
			@DefaultLevel tinyint=
		case when @UserGroupID=1 and @UserLevelID=1 then 1 else 5 end
	If @Active=1
		Select a.MenuID,a.PadOrdNum,a.PadName,a.OrdNum,a.SubMenu,a.Header,
			a.AssemblyName,a.ParentControl,a.UserControl,a.Icon,a.Parameter,
			IsEnabled=case when a.MenuID=0 then 1 else isnull(b.IsEnabled,@DefaultActive) end,
			UserLevelID=case when a.MenuID=0 then @UserLevelID else isnull(b.UserLevelID,@DefaultLevel) end,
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
			Where ((b.UserID=@UserID and b.IsVisible=1) or (@UserGroupID=1 and @UserLevelID=1))
				OR (a.MenuID=0 and c.PadID is not null)
End
GO

Create Procedure [dbo].[uspGetMenuTop]
	(@UserName Char(20))
As
Begin
	Declare @Active bit,@UserID int,@UserGroupID tinyint,@UserLevelID tinyint
	Select @Active=Active,@UserID=UserID,
		@UserGroupID=UserGroupID,@UserLevelID=UserLevelID 
		From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Declare @DefaultActive bit=
		case when @UserGroupID=1 and @UserLevelID=1 then 1 else 0 end,
			@DefaultLevel tinyint=
		case when @UserGroupID=1 and @UserLevelID=1 then 1 else 5 end
	If @Active=1
		Select a.MenuID,a.SubMenu,a.Header,d.OrdNum,PadName=isnull(e.Name,''),
			a.AssemblyName,a.ParentControl,a.UserControl,a.Icon,a.Parameter,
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
			Where d.MenuID is not null 
				and b.IsVisible=1
				and d.OrdNum is not null
End
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetKeyBindings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetKeyBindings]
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetProcess]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetProcFolder]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetProcFolder]
GO


Create Procedure [dbo].[uspGetProcFolder]
	(@ProcName varchar(100),@RetVal varchar(100) output)
As
Begin
	Select @RetVal=Folder
		From [dbo].[Process]
		Where upper(rtrim(Name))=upper(rtrim(@ProcName))
	If @RetVal is null Set @RetVal=''
End	
GO

Create Procedure [dbo].[uspGetProcess]
As
Begin
	Select ProcID,Name,Folder
		From [dbo].[Process]
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetTemplate]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetTemplate]
GO

Create Procedure [dbo].[uspGetTemplate]
	(@TemplateID int)
As
Begin
	Select a.TemplateID,b.PageNo,b.OrdNum,b.Field,b.Label,b.AssemblyName,
		b.ClassName,b.StyleName,b.CntAddRow,b.CntIsGridQuery,
		b.CntIsRequired,b.CntTipNote,b.CntIsReadOnly,
		b.CntVerticalOrientation,b.LblAlignment,b.LblBackGround,
		b.LblFontSize,b.LblFontStyle,b.LblForeGround,b.LblWidth,
		b.ValBinding,b.ValFontSize,b.ValWidth,
		b.TxtAlignment,b.TxtCharacterCasing,b.TxtDataType,b.TxtMask,
		b.TxtMaxLength,b.TxtStringFormatDisabled,b.TxtStringFormatEnabled,
		b.TxtValidationRule
		From [dbo].[Templates] a
		Left Outer Join [dbo].[TemplateDetails] b On a.TemplateID=b.TemplateID
		Where a.TemplateID=@TemplateID and Active=1
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetThemesApp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetThemes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetThemeByUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetThemeByUser]
GO

Create Procedure [dbo].[uspGetThemesApp]
As
Begin
	Select ThemeID,Name,Skin,Active
		From [dbo].[Themes] 
End	
GO

Create Procedure [dbo].[uspGetThemeByUser] 
	(
		@UserName Char(20),
		@RetVal VarChar(40) OutPut
	)
With Encryption
As
Begin
	Set Xact_Abort,  NoCount On
	Declare @ThemeID int,@Skin varchar(20),
		@Resolution varchar(15),@FormZoom int
	Select @ThemeID=ThemeID,@Resolution=Resolution,@FormZoom=FormZoom
		From [dbo].[Users] Where rtrim(UserName)=rtrim(@UserName)
	Select @Skin=Skin From [dbo].[Themes] Where ThemeID=@ThemeID
	Set @RetVal=isnull(@Skin,'')+'*'+
		isnull(@Resolution,'')+'*'+
		Convert(char(3),isnull(@FormZoom,0))
End
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdFilesVar]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdFilesVar]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetFilesVar]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetFilesVar]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetFiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetFiles]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdFiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdFiles]
GO	

Create Procedure [dbo].[uspGetFiles]
	(@MenuID int, @ParentID int, @UserLog varchar(20))
As
Begin
	Begin Try
		Select a.FileID,a.Name,a.Extension,
			a.FileTypeID,FileTypeName=isnull(b.Name,''),
			a.DataBinary,a.MenuID,a.ParentID,a.CreUser,a.CreDate
			From [dbo].[Files] a
			Left Outer Join [dbo].[FileTypes] b On a.FileTypeID=b.FileTypeID
			Where a.MenuID=@MenuID and a.ParentID=@ParentID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

CREATE Procedure [dbo].[uspUpdFiles]
(
	@FileID int,@Name varchar(100),@Extension varchar(10),
	@DataBinary varbinary(max),@MenuID int,@FileTypeID int,
	@ParentID int,@FlagDelete bit,@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Declare @ParentSchema varchar(3),@ParentTable varchar(20)
			Select @ParentSchema=ParentSchema,@ParentTable=ParentTable
				From [dbo].[FileTablesMenu] Where MenuID=@MenuID
			Delete From [dbo].[Files]
				Where FileID=@FileID and @FlagDelete=1
			If @FileID=0 and @FlagDelete=0
				Insert Into [dbo].[Files]
					(Name,Extension,ParentID,ParentSchema,ParentTable,
						FileTypeID,DataBinary,MenuID,CreUser)
						Values (@Name,@Extension,@ParentID,
							isnull(@ParentSchema,''),
							isnull(@ParentTable,''),
							@FileTypeID,@DataBinary,@MenuID,@UserLog)
			Set @Flag=@@Rowcount
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspGetFilesVar]
	(@MenuID int, @ParentIDList varchar(max),
		@UserLog varchar(20))
As
Begin
	Begin Try
		If @ParentIDList Is Null
			Select a.FileID,a.Name,a.Extension,
				a.FileTypeID,FileTypeName=isnull(b.Name,''),
				a.DataBinary,a.MenuID,a.ParentID,a.CreUser,a.CreDate
				From [dbo].[Files] a
				Left Outer Join [dbo].[FileTypes] b On a.FileTypeID=b.FileTypeID
				Left Outer Join dbo.ufnSplitList(@ParentIDList) z ON a.ParentID = z.Value
				Where a.MenuID=@MenuID and z.Value Is Not Null
		Else
			Select a.FileID,a.Name,a.Extension,
				a.FileTypeID,FileTypeName=isnull(b.Name,''),
				a.DataBinary,a.MenuID,a.ParentID,a.CreUser,a.CreDate
				From [dbo].[Files] a
				Left Outer Join [dbo].[FileTypes] b On a.FileTypeID=b.FileTypeID
				Where a.MenuID=@MenuID
		End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

CREATE Procedure [dbo].[uspUpdFilesVar]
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
			Delete From [dbo].[Files]
				Where FileID In (Select FileID 
					From OpenXml (@iDoc,@XmlPath,2) 
					With (FileID int, FlagDelete bit)
					Where FlagDelete=1)
			Insert Into [dbo].[Files]
				(Name,Extension,ParentID,ParentSchema,ParentTable,
					FileTypeID,DataBinary,MenuID,CreUser)
				Select x.Name,x.Extension,x.ParentID,y.ParentSchema,
					y.ParentTable,x.FileTypeID,
					x.DataBinary,x.MenuID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (FileID int,Name varchar(100),Extension varchar(100),
						DataBinary varbinary(max),MenuID int,
						ParentID int,FileTypeID int,FlagDelete bit) x
					Left Outer Join [dbo].[FileTablesMenu] y 
						On x.MenuID=y.MenuID
					Where x.FileID=0 and x.FlagDelete=0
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetFileTypesMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetFileTypesMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetKeyBindings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetKeyBindings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetMenuFly]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetMenuFly]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetMenuTop]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetMenuTop]
GO	

Create Procedure [dbo].[uspGetMenuFly]
	(@UserName Char(20))
As
Begin
	Declare @Active bit,@UserID int,@OpenMenu bit,
		@UserGroupID tinyint,@UserLevelID tinyint
	Select @Active=Active,@UserID=UserID,@OpenMenu=OpenMenu,
		@UserGroupID=UserGroupID,@UserLevelID=UserLevelID 
		From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Declare @DefaultActive bit=
		case when @UserGroupID=1 and @UserLevelID=1 then 1 else 0 end,
			@DefaultLevel tinyint=
		case when @UserGroupID=1 and @UserLevelID=1 then 1 else 5 end
	If @Active=1
		Select OpenMenu=@OpenMenu,a.MenuID,a.PadOrdNum,a.PadName,a.OrdNum,a.SubMenu,a.Header,
			a.AssemblyName,a.ParentControl,a.UserControl,a.Icon,a.Parameter,
			IsEnabled=case when a.MenuID=0 then 1 else isnull(b.IsEnabled,@DefaultActive) end,
			UserLevelID=case when a.MenuID=0 then @UserLevelID else isnull(b.UserLevelID,@DefaultLevel) end,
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
			Where ((b.UserID=@UserID and b.IsVisible=1) or (@UserGroupID=1 and @UserLevelID=1))
				OR (a.MenuID=0 and c.PadID is not null)
End
GO

Create Procedure [dbo].[uspGetMenuTop]
	(@UserName Char(20))
As
Begin
	Declare @Active bit,@UserID int,@UserGroupID tinyint,@UserLevelID tinyint
	Select @Active=Active,@UserID=UserID,
		@UserGroupID=UserGroupID,@UserLevelID=UserLevelID 
		From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Declare @DefaultActive bit=
		case when @UserGroupID=1 and @UserLevelID=1 then 1 else 0 end,
			@DefaultLevel tinyint=
		case when @UserGroupID=1 and @UserLevelID=1 then 1 else 5 end
	If @Active=1
		Select a.MenuID,a.SubMenu,a.Header,d.OrdNum,PadName=isnull(e.Name,''),
			a.AssemblyName,a.ParentControl,a.UserControl,a.Icon,a.Parameter,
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
	Declare @UserID int,@UserGroupID tinyint,@UserLevelID tinyint
	Select @UserID=UserID,@UserGroupID=UserGroupID,
		@UserLevelID=UserLevelID From [dbo].[Users]
		Where RTRIM(UserName)=RTRIM(@UserName)
	Select a.MenuID,y.FileTypeID,z.Name
		From [dbo].[vPadMenu] a
		Left Outer Join [dbo].[Permissions] b On a.MenuID=b.MenuID 
			and b.UserID=@UserID
		Left Outer Join [dbo].[vPadPermissions] c On a.PadID=c.PadID
			and c.UserID=@UserID
		Left Outer Join [dbo].[FileTypesMenu] y On a.MenuID=y.MenuID
		Left Outer Join [dbo].[FileTypes] z On y.FileTypeID=z.FileTypeID
		Where (((b.UserID=@UserID and b.IsVisible=1)
			or (@UserGroupID=1 and @UserLevelID=1))
		    or (a.MenuID=0 and c.PadID is not null)) and y.MenuID Is Not Null
End
GO
