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
	OBJECT_ID(N'[dbo].[uspGetRegsKeyBindings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsKeyBindings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsKeyBindings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsKeyBindings]
GO

Create Procedure [dbo].[uspGetRegsKeyBindings] 
	(
		@UserID int,
		@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Select UserID,KeyGesture,[WriteText]
			From [dbo].[KeyBindings] 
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

Create Procedure [dbo].[uspUpdRegsKeyBindings]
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
			Delete From [dbo].[KeyBindings]
				Where UserID in 
				(Select UserID From OpenXml (@iDoc,@XmlPath,2) With (UserID int))

			Insert Into [dbo].[KeyBindings]
				(UserID,KeyGesture,[WriteText])
				Select UserID,KeyGesture,[WriteText]
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,KeyGesture varchar(20),[WriteText] varchar(250)) x
					Where [WriteText]<>''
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
	OBJECT_ID(N'[dbo].[uspGetLocations]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetLocations]
GO

Create Procedure [dbo].[uspGetLocations]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select LocationID,Name
			From [dbo].[Locations]
			Where Enabled=1 and Active=1 
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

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

Create or Alter Procedure [dbo].[uspGetFileTypesMenu]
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsMenuUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsMenuUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsMenuUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsMenuUsers]
GO

Create Procedure [dbo].[uspGetRegsMenuUsers] 
	(
		@UserID int,
		@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Select b.PadID,PadName=c.name,PadOrdNum=c.OrdNum,
			b.SubMenu,a.MenuID,MenuName=b.Header,MenuOrdNum=b.OrdNum,
			a.UserID,UserGroupID=0,
			IsShortCut=case when d.MenuID is null then 0 else 1 end,
			OrdNum=case when d.MenuID is null then 0 else d.OrdNum end,
			IsOpen=isnull(d.IsOpen,0),
			PrintTrayID=isnull(e.PrintTrayID,0),
			PrinterName=isnull(g.Name+'-'+Convert(char(1),f.Tray)+
				case when h.Name is not null then '-'+h.Name else '' end,''),
			LocationID=isnull(e.LocationID,0),
			LocationName=isnull(i.Name,'')
			From [dbo].[Permissions] a
			Left Outer Join [dbo].[Menu] b On a.MenuID=b.MenuID
			Left Outer Join [dbo].[PadMenu] c On b.PadID=c.PadID
			Left Outer Join [dbo].[MenuUsers] d On a.MenuID=d.MenuID
				and a.UserID=d.UserID 
			Left Outer Join [dbo].[PrinterMenuUsers] e On a.MenuID=e.MenuID
				and e.UserID=a.UserID
			Left Outer Join [dbo].[PrinterTrays] f On e.PrintTrayID=f.PrintTrayID
			Left Outer Join [dbo].[Printers] g On f.PrinterID=g.PrinterID
			Left Outer Join [dbo].[PrintForms] h on f.PrintFormID=h.PrintFormID
			Left Outer Join [dbo].[Locations] i On e.LocationID=i.LocationID
			Where a.UserID=@UserID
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

Create  Procedure [dbo].[uspUpdRegsMenuUsers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetail varchar(100),
	@XmlPathPrinters varchar(100),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @UserID int=(Select UserID
				From OpenXml (@idoc,@XmlPath,2)
				With (UserID int))

			Delete a From [dbo].[MenuUsers] a
				Left Outer Join OpenXml (@iDoc,@XmlPathDetail,2) 
					With (UserID int,MenuID int,OrdNum int) b
					On a.UserID=b.UserID
						and a.MenuID=b.MenuID
				Where a.UserID=@UserID and	b.MenuID is null
					
			Update [dbo].[MenuUsers]
				Set OrdNum=z.OrdNum,IsOpen=z.IsOpen
				From [dbo].[MenuUsers] y,
				(Select UserID=x.UserID,MenuID=x.MenuID,
					OrdNum=x.OrdNum,IsOpen=x.IsOpen
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (UserID int,MenuID int,OrdNum int,IsOpen bit) x) z
				Where y.UserID=z.UserID and y.MenuID=z.MenuID

			Insert Into [dbo].[MenuUsers]
				(UserID,MenuID,OrdNum,IsOpen)
				Select a.UserID,a.MenuID,a.OrdNum,a.IsOpen
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (UserID int,MenuID int,OrdNum int,IsOpen bit) a
					Left Outer Join [dbo].[MenuUsers] b On a.UserID=b.UserID 
						and a.MenuID=b.MenuID
					Where b.MenuID Is Null
			Set @Flag=@@Rowcount

			Delete a From [dbo].[PrinterMenuUsers] a
				Left Outer Join OpenXml (@iDoc,@XmlPathPrinters,2) 
					With (UserID int,MenuID int,PrintTrayID int) b
					On a.UserID=b.UserID
						and a.MenuID=b.MenuID
						and b.PrintTrayID>0
				Where a.UserID=@UserID and	b.MenuID is null

			Update [dbo].[PrinterMenuUsers]
				Set PrintTrayID=z.PrintTrayID,LocationID=z.LocationID
				From [dbo].[PrinterMenuUsers] y,
				(Select UserID=x.UserID,MenuID=x.MenuID,
					PrintTrayID=x.PrintTrayID,
					LocationID=x.LocationID
					From OpenXml (@iDoc,@XmlPathPrinters,2) 
					With (UserID int,MenuID int,PrintTrayID int,LocationID int) x) z
				Where y.UserID=z.UserID and y.MenuID=z.MenuID

			Insert Into [dbo].[PrinterMenuUsers]
				(UserID,MenuID,PrintTrayID,LocationID)
				Select a.UserID,a.MenuID,a.PrintTrayID,a.LocationID
					From OpenXml (@iDoc,@XmlPathPrinters,2) 
					With (UserID int,MenuID int,PrintTrayID int,LocationID int) a
					Left Outer Join [dbo].[PrinterMenuUsers] b On a.UserID=b.UserID 
						and a.MenuID=b.MenuID
					Where b.MenuID Is Null and a.PrintTrayID>0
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
	OBJECT_ID(N'[dbo].[uspGetPrinterTrays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPrinterTrays]
GO

Create or Alter Procedure [dbo].[uspGetPrinterTrays]
(
	@PrintFormName varchar(20),
	@ComputerName varchar(20),
	@MenuID int,
	@UserLog varchar(20)
)
As
Begin
	--PrintServer Prioridades (Computers,Location,UserGroups,Primer PrintServer)
	--PrintTrayID Prioridades (MenuID,ComputerForms,LocationForms,UserGroupForms,ComputerForms Primer Computer)
	Declare @UserID int,@UserGroupID int,@UserGroupName varchar(20),
		@PrintServerID int,@PrintServer varchar(20),
		@PrintTrayID int,@PrintFormID int,@LocationID int,
		@ComputerID int,@ComputerLocation varchar(50)
	Select @UserID=a.UserID,@UserGroupID=a.UserGroupID,@UserGroupName=b.Name
		From [dbo].[Users] a
		Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
		Where a.UserName=@UserLog
	Select @PrintFormID=PrintFormID From [dbo].[PrintForms]
		Where Name=@PrintFormName
	Select @ComputerID=a.ComputerID,@ComputerLocation=b.Name,
		@PrintServerID=a.PrintServerID,@LocationID=b.LocationID
		From [dbo].[Computers] a
		Left Outer Join [dbo].[Locations] b On a.LocationID=b.LocationID
		Left Outer Join [dbo].[PrintServers] c On c.PrintServerID=
			case when a.PrintServerID>0 then a.PrintServerID else b.PrintServerID end
		Where a.Name=@ComputerName and c.Active=1
	Set @UserID=isnull(@UserID,0)
	Set @UserGroupID=isnull(@UserGroupID,0)
	Set @UserGroupName=isnull(@UserGroupName,'')
	Set @PrintFormID=isnull(@PrintFormID,0)
	Set @ComputerID=isnull(@ComputerID,0)
	Set @ComputerLocation=isnull(@ComputerLocation,'')
	Set @LocationID=isnull(@LocationID,0)
	If isnull(@PrintServerID,0)=0
		Begin
			Select @PrintServerID=a.PrintServerID 
				From [dbo].[UserGroups] a
				Left Outer Join [dbo].[PrintServers] b On a.PrintServerID=b.PrintServerID
				Where a.Name=@UserGroupName and b.Active=1
			If isnull(@PrintServerID,0)=0
				Set @PrintServerID=(Select Top 1 PrintServerID From [dbo].[PrintServers]
					Where Enabled=1 and Active=1 Order By PrintServerID)
		End
	Select @PrintServer=Name From [dbo].[PrintServers]
		Where PrintServerID=@PrintServerID
	Set @PrintServer=isnull(@PrintServer,'')
	Select @PrintTrayID=a.PrintTrayID 
		From [dbo].[PrinterMenuUsers] a
		Left Outer Join [dbo].[Locations] b On a.LocationID=b.LocationID
		Where UserID=@UserID and MenuID=@MenuID
			and (a.LocationID=0 or @ComputerLocation=b.Name)
	If IsNull(@PrintTrayID,0)=0
		Select @PrintTrayID=PrintTrayID
			From [dbo].[ComputerForms] 
			Where ComputerID=@ComputerID and PrintFormID=@PrintFormID
	If IsNull(@PrintTrayID,0)=0
		Begin
			Select @PrintTrayID=PrintTrayID
				From [dbo].[LocationForms] 
				Where LocationID=@LocationID and PrintFormID=@PrintFormID			
			If IsNull(@PrintTrayID,0)=0
				Begin
					Select @PrintTrayID=PrintTrayID
						From [dbo].[UserGroupForms] 
						Where UserGroupID=@UserGroupID and PrintFormID=@PrintFormID
					If IsNull(@PrintTrayID,0)=0
						Select @PrintTrayID=PrintTrayID
							From [dbo].[ComputerForms] 
							Where ComputerID=1 and PrintFormID=@PrintFormID
					If @PrintTrayID Is Null Set @PrintTrayID=0
				End
		End
	Select PrintTrayID,Printer,PrinterName,Location,IsDefault=1,Tray,
		PrinterTrayName=case 
		    when LocalPrinter<>'' then '\\'+LocalPrinter+'\' 
			when @PrintServer<>'' then '\\'+@PrintServer+'\' 
			else '' end+PrinterName,
		OrdNum=case when rtrim(@ComputerLocation)=rtrim(Location)
			then 0 else 1 end,
		OrdTray=0
		From [dbo].[vPrinterTrays]
		Where PrintTrayID=@PrintTrayID and Active=1
	Union
	Select PrintTrayID,Printer,PrinterName,Location,IsDefault=0,Tray,
		PrinterTrayName=case 
		    when LocalPrinter<>'' then '\\'+LocalPrinter+'\' 
			when @PrintServer<>'' then '\\'+@PrintServer+'\' 
			else '' end+PrinterName,
		OrdNum=case when rtrim(@ComputerLocation)=rtrim(Location) then 0 else 1 end,
		OrdTray=case when PrintFormName=@PrintFormName then 0 else 1 end
		From [dbo].[vPrinterTrays]
		Where PrintFormID In (Select b.PrintFormID From [dbo].[PrintForms] a
				Left Outer Join [dbo].[PrintForms] b On a.PaperSizeID=b.PaperSizeID
					and a.Orientation=b.Orientation
				Where a.Name=@PrintFormName)
			and PrintTrayID<>@PrintTrayID 
			and Active=1 and IsPrivate=0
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
	OBJECT_ID(N'[dbo].[uspGetTemplateDetails]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetTemplateDetails]
GO

Create Procedure [dbo].[uspGetTemplateDetails]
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
			and b.TemplateID is not null
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetThemesApp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetThemesApp]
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
	OBJECT_ID(N'[dbo].[uspGetUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetUsers]
GO

Create Procedure [dbo].[uspGetUser]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.UserID,a.UserName,a.UserGroupID,a.UserProfileID,
			a.Active,a.Enabled,a.ThemeID,ThemeSkin=isnull(b.Skin,''),
			a.Resolution,a.FormZoom,a.OpenMenu
			From [dbo].[Users] a
			Left Outer Join [dbo].[Themes] b on a.ThemeID=b.ThemeID
			Where a.UserName=@UserLog
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspGetUsers]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select UserID,UserName,UserGroupID,UserProfileID,
			Active,Enabled,ThemeID,Resolution,FormZoom,OpenMenu
			From [dbo].[Users] 
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspUpdUser]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On	
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[Users]
				Set ThemeID=x.ThemeID,OpenMenu=x.OpenMenu,
					Resolution=x.Resolution,FormZoom=x.FormZoom,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Users] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,ThemeID int,
					Resolution varchar(15),FormZoom int,OpenMenu bit) x
				Where a.UserID=x.UserID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


