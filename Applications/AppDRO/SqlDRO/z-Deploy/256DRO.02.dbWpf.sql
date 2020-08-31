IF EXISTS(SELECT 1 from sys.views where name='vPermissionGroups' and type='v')
	DROP VIEW [dbo].[vPermissionGroups]
GO

Create Or Alter View [dbo].[vPermissionGroups]
As
Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
	a.MenuID,MenuName=a.Header,a.OrdNum,
	c.UserGroupID,d.UserLevelID,
	IsVisible=ISNULL(e.IsVisible,0),	
	IsEnabled=ISNULL(e.IsEnabled,0),
	IsShortCut=ISNULL(e.IsShortCut,0),
	TemplateID=ISNULL(e.TemplateID,0),
	TemplateName=ISNULL(f.Name,''),
	IsEnabledQ=ISNULL(e.IsEnabledQ,0),	
	IsEnabledR=ISNULL(e.IsEnabledR,0),	
	IsEnabledI=ISNULL(e.IsEnabledI,0),	
	IsEnabledU=ISNULL(e.IsEnabledU,0),	
	IsEnabledD=ISNULL(e.IsEnabledD,0),	
	IsEnabledS=ISNULL(e.IsEnabledS,0),
	IsExist=isnull(e.IsEnabled,0)
	From [dbo].[Menu] a
	Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
	Left Outer Join [dbo].[UserGroups] c On c.UserGroupID is not null
	Left Outer Join [dbo].[UserLevels] d On d.UserLevelID is not null
	Left Outer Join [dbo].[PermissionGroups] e On a.MenuID=e.MenuID
		and c.UserGroupID=e.UserGroupID
		and d.UserLevelID=e.UserLevelID
	Left Outer Join [dbo].[Templates] f On e.TemplateID=f.TemplateID	
GO

IF EXISTS(SELECT 1 from sys.views where name='vPermissions' and type='v')
	DROP VIEW [dbo].[vPermissions]
GO

Create Or Alter View [dbo].[vPermissions]
As
Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
	a.MenuID,MenuName=a.Header,a.OrdNum,c.UserID,
	IsVisible=ISNULL(e.IsVisible,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabled=ISNULL(e.IsEnabled,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),
	IsShortCut=case when h.MenuID is null then 0 else 1 end,
	TemplateID=ISNULL(e.TemplateID,0),
	TemplateName=ISNULL(f.Name,''),
	UserLevelID=case when e.UserLevelID is null then c.UserLevelID else e.UserLevelID end,
	UserLevelName=isnull(g.Name,''),
	IsEnabledQ=ISNULL(e.IsEnabledQ,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledR=ISNULL(e.IsEnabledR,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledI=ISNULL(e.IsEnabledI,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledU=ISNULL(e.IsEnabledU,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledD=ISNULL(e.IsEnabledD,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledS=ISNULL(e.IsEnabledS,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),
	IsExist=isnull(e.IsEnabled,0)
	From [dbo].[Menu] a
	Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
	Left Outer Join [dbo].[Users] c On c.UserID is not null
	Left Outer Join [dbo].[Permissions] e On a.MenuID=e.MenuID
		and c.UserID=e.UserID
	Left Outer Join [dbo].[Templates] f On e.TemplateID=f.TemplateID
	Left Outer Join [dbo].[UserLevels] g On 
		case when e.UserLevelID is null then c.UserLevelID else e.UserLevelID end=g.UserLevelID
	Left Outer Join [dbo].[MenuUsers] h On a.MenuID=h.MenuID
		and c.UserID=h.UserID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPrinterTrays' and type='v')
	DROP VIEW [dbo].[vPrinterTrays]
GO

Create Or Alter View [dbo].[vPrinterTrays]
As
	Select a.PrintTrayID,a.PrinterID,a.Tray,a.PrintFormID,a.Active,a.Enabled,a.IsPrivate,
		PrinterName=b.Name+
			'-'+Convert(char(1),a.Tray)+case when c.Name is not null then 
			'-'+c.Name else '' end,
		PrintFormName=isnull(c.Name,''),PaperSize=isnull(d.Name,''),
		PaperType=isnull(e.Name,''),Orientation=isnull(c.Orientation,''),
		BothSides=isnull(c.BothSides,''),PagesPerSheet=isnull(PagesPerSheet,0),
		Location=isnull(b.Location,'')
		From [dbo].[PrinterTrays] a
		Left Outer Join [dbo].[Printers] b On a.PrinterID=b.PrinterID
		Left Outer Join [dbo].[PrintForms] c on a.PrintFormID=c.PrintFormID
		Left Outer Join [dbo].[PaperSizes] d On c.PaperSizeID=d.PaperSizeID
		Left Outer Join [dbo].[PaperTypes] e On c.PaperTypeID=e.PaperTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPrintForms' and type='v')
	DROP VIEW [dbo].[vPrintForms]
GO

Create Or Alter View [dbo].[vPrintForms]
As
	Select a.PrintFormID,a.Name,a.PaperSizeID,PaperSize=isnull(b.Name,''),
		a.PaperTypeID,PaperType=isnull(c.Name,''),a.Orientation,
		a.BothSides,a.PagesPerSheet,a.Active,a.Enabled
		From [dbo].[PrintForms] a
		Left Outer Join [dbo].[PaperSizes] b On a.PaperSizeID=b.PaperSizeID
		Left Outer Join [dbo].[PaperTypes] c On a.PaperTypeID=c.PaperTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vUsers' and type='v')
	DROP VIEW [dbo].[vUsers]
GO

Create Or Alter View [dbo].[vUsers]
As
	Select a.UserID,a.UserName,a.Active,a.Enabled,a.ThemeID,
		a.Email,a.Resolution,a.FormZoom,
		a.UserLevelID,UserLevelName=isnull(b.Name,''),
		a.UserGroupID,UserGroupName=isnull(c.Name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [dbo].[Users] a
		Left Outer Join [dbo].[UserLevels] b On a.UserLevelID=b.UserLevelID
		Left Outer Join [dbo].[UserGroups] c On a.UserGroupID=c.UserGroupID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPermissionGroups' and type='v')
	DROP VIEW [dbo].[vPermissionGroups]
GO

Create Or Alter View [dbo].[vPermissionGroups]
As
Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
	a.MenuID,MenuName=a.Header,a.OrdNum,
	c.UserGroupID,d.UserLevelID,
	IsVisible=ISNULL(e.IsVisible,0),	
	IsEnabled=ISNULL(e.IsEnabled,0),
	IsShortCut=ISNULL(e.IsShortCut,0),
	TemplateID=ISNULL(e.TemplateID,0),
	TemplateName=ISNULL(f.Name,''),
	IsEnabledQ=ISNULL(e.IsEnabledQ,0),	
	IsEnabledR=ISNULL(e.IsEnabledR,0),	
	IsEnabledI=ISNULL(e.IsEnabledI,0),	
	IsEnabledU=ISNULL(e.IsEnabledU,0),	
	IsEnabledD=ISNULL(e.IsEnabledD,0),	
	IsEnabledS=ISNULL(e.IsEnabledS,0),
	IsExist=isnull(e.IsEnabled,0)
	From [dbo].[Menu] a
	Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
	Left Outer Join [dbo].[UserGroups] c On c.UserGroupID is not null
	Left Outer Join [dbo].[UserLevels] d On d.UserLevelID is not null
	Left Outer Join [dbo].[PermissionGroups] e On a.MenuID=e.MenuID
		and c.UserGroupID=e.UserGroupID
		and d.UserLevelID=e.UserLevelID
	Left Outer Join [dbo].[Templates] f On e.TemplateID=f.TemplateID	
GO

IF EXISTS(SELECT 1 from sys.views where name='vPermissions' and type='v')
	DROP VIEW [dbo].[vPermissions]
GO

Create Or Alter View [dbo].[vPermissions]
As
Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
	a.MenuID,MenuName=a.Header,a.OrdNum,c.UserID,
	IsVisible=ISNULL(e.IsVisible,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabled=ISNULL(e.IsEnabled,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),
	IsShortCut=case when h.MenuID is null then 0 else 1 end,
	TemplateID=ISNULL(e.TemplateID,0),
	TemplateName=ISNULL(f.Name,''),
	UserLevelID=case when e.UserLevelID is null then c.UserLevelID else e.UserLevelID end,
	UserLevelName=isnull(g.Name,''),
	IsEnabledQ=ISNULL(e.IsEnabledQ,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledR=ISNULL(e.IsEnabledR,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledI=ISNULL(e.IsEnabledI,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledU=ISNULL(e.IsEnabledU,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledD=ISNULL(e.IsEnabledD,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),	
	IsEnabledS=ISNULL(e.IsEnabledS,case when c.UserGroupID=1 and c.UserLevelID=1 then 1 else 0 end),
	IsExist=isnull(e.IsEnabled,0)
	From [dbo].[Menu] a
	Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
	Left Outer Join [dbo].[Users] c On c.UserID is not null
	Left Outer Join [dbo].[Permissions] e On a.MenuID=e.MenuID
		and c.UserID=e.UserID
	Left Outer Join [dbo].[Templates] f On e.TemplateID=f.TemplateID
	Left Outer Join [dbo].[UserLevels] g On 
		case when e.UserLevelID is null then c.UserLevelID else e.UserLevelID end=g.UserLevelID
	Left Outer Join [dbo].[MenuUsers] h On a.MenuID=h.MenuID
		and c.UserID=h.UserID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPrinterTrays' and type='v')
	DROP VIEW [dbo].[vPrinterTrays]
GO

Create Or Alter View [dbo].[vPrinterTrays]
As
	Select a.PrintTrayID,a.PrinterID,a.Tray,a.PrintFormID,a.Active,a.Enabled,a.IsPrivate,
		PrinterName=b.Name+
			'-'+Convert(char(1),a.Tray)+case when c.Name is not null then 
			'-'+c.Name else '' end,
		PrintFormName=isnull(c.Name,''),PaperSize=isnull(d.Name,''),
		PaperType=isnull(e.Name,''),Orientation=isnull(c.Orientation,''),
		BothSides=isnull(c.BothSides,''),PagesPerSheet=isnull(PagesPerSheet,0),
		Location=isnull(b.Location,'')
		From [dbo].[PrinterTrays] a
		Left Outer Join [dbo].[Printers] b On a.PrinterID=b.PrinterID
		Left Outer Join [dbo].[PrintForms] c on a.PrintFormID=c.PrintFormID
		Left Outer Join [dbo].[PaperSizes] d On c.PaperSizeID=d.PaperSizeID
		Left Outer Join [dbo].[PaperTypes] e On c.PaperTypeID=e.PaperTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vPrintForms' and type='v')
	DROP VIEW [dbo].[vPrintForms]
GO

Create Or Alter View [dbo].[vPrintForms]
As
	Select a.PrintFormID,a.Name,a.PaperSizeID,PaperSize=isnull(b.Name,''),
		a.PaperTypeID,PaperType=isnull(c.Name,''),a.Orientation,
		a.BothSides,a.PagesPerSheet,a.Active,a.Enabled
		From [dbo].[PrintForms] a
		Left Outer Join [dbo].[PaperSizes] b On a.PaperSizeID=b.PaperSizeID
		Left Outer Join [dbo].[PaperTypes] c On a.PaperTypeID=c.PaperTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vUsers' and type='v')
	DROP VIEW [dbo].[vUsers]
GO

Create Or Alter View [dbo].[vUsers]
As
	Select a.UserID,a.UserName,a.Active,a.Enabled,a.ThemeID,
		a.Email,a.Resolution,a.FormZoom,
		a.UserLevelID,UserLevelName=isnull(b.Name,''),
		a.UserGroupID,UserGroupName=isnull(c.Name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [dbo].[Users] a
		Left Outer Join [dbo].[UserLevels] b On a.UserLevelID=b.UserLevelID
		Left Outer Join [dbo].[UserGroups] c On a.UserGroupID=c.UserGroupID
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetAssemblyMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetAssemblyMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsAssemblyMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsAssemblyMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsAssemblyMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsAssemblyMenu]
GO

Create Or Alter Procedure [dbo].[uspGetAssemblyMenu]
As
Begin
	Select AssemblyID,Name
		From [dbo].[AssemblyMenu]
End	
GO

Create Or Alter Procedure [dbo].[uspGetRegsAssemblyMenu] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[AssemblyMenu]'
		Set @Columns='AssemblyID,name'
		Set @Sql='Select '+@Columns+' From '+@Source
		Exec(@Sql)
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

Create Or Alter Procedure [dbo].[uspUpdRegsAssemblyMenu]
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
			Delete From [dbo].[AssemblyMenu]	
				Where AssemblyID Not In (Select AssemblyID
				From OpenXml (@iDoc,@XmlPath,2) 
					With (AssemblyID int))
			Update [dbo].[AssemblyMenu]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[AssemblyMenu] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AssemblyID int,Name varchar(50)) x
				Where a.AssemblyID=x.AssemblyID	
			Insert Into [dbo].[AssemblyMenu]
				(Name)
				Select x.Name
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AssemblyID int,Name varchar(50)) x
					Left Outer Join [dbo].[AssemblyMenu] y On x.AssemblyID=y.AssemblyID
					Where y.AssemblyID Is Null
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
	OBJECT_ID(N'[dbo].[uspUpdCrudComputerForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudComputerForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudComputerForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudComputerForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspRepComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepComputers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetComputers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudComputers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudComputers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudComputers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudComputers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudComputers]
GO

Create Or Alter Procedure [dbo].[uspGetComputers]
As
Begin
	Select ComputerID,Name
		From [dbo].[Computers]
		Where Enabled=1 and Active=1 and Maintenance=0
End	
GO

Create Or Alter Procedure [dbo].[uspRepComputers]
(
	@Filter TinyInt,@UserLog varchar(20)
)
As
Begin
	Begin Try
	Select ComputerID,Name,Description,Location,Active,Maintenance
		From [dbo].[Computers]
		Where Enabled=1 and (case when @Filter=0 and Active=1 then 1
			when @Filter=1 and Active=0 then 1
			when @Filter=2 then 1 else 0 end=1)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [dbo].[uspGetCrudComputerForms] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select ComputerID=@EntityID,a.PrintFormID,PrintFormName=a.Name,
			a.PaperSize,a.PaperType,a.Orientation,a.BothSides,a.PagesPerSheet,
			PrintTrayID=isnull(c.PrintTrayID,0),PrinterName=isnull(c.PrinterName,''),
			Location=isnull(c.Location,'')
			From [dbo].[vPrintForms] a
			Left Outer Join [dbo].[ComputerForms] b On a.PrintFormID=b.PrintFormID
				and b.ComputerID=@EntityID
			Left Outer Join [dbo].[vPrinterTrays] c On b.PrintTrayID=c.PrintTrayID
			Where a.Active=1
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

Create Or Alter Procedure [dbo].[uspUpdCrudComputerForms] 
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [dbo].[ComputerForms]
				Where ComputerID=@EntityID and PrintTrayID=0
			Update [dbo].[ComputerForms]
				Set PrintTrayID=x.PrintTrayID
				From [dbo].[ComputerForms] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,PrintTrayID int) x
				Where a.ComputerID=@EntityID and a.PrintFormID=x.PrintFormID
			Insert Into [dbo].[ComputerForms]
				(ComputerID,PrintFormID,PrintTrayID)
				Select @EntityID,x.PrintFormID,x.PrintTrayID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,PrintTrayID int) x
					Left Outer Join [dbo].[ComputerForms] y On 
						@EntityID=y.ComputerID and x.PrintFormID=y.PrintFormID
					Where y.ComputerID Is Null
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

Create Or Alter Procedure [dbo].[uspAddCrudComputers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPrinterForms varchar(100),
		@UserLog varchar(20),@RetVal Varchar(100) output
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
			Insert Into [dbo].[Computers]
				(Name,Description,Active,Maintenance,PrintServerID,
					MacAddress,Location,CreUser)
				Select Name,Description,Active,Maintenance,PrintServerID,
					MacAddress,Location,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Description varchar(100),
						Active bit,Maintenance bit,
						MacAddress char(12),PrintServerID int,
						Location varchar(50))
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudComputerForms] @XmlPathPrinterForms,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [dbo].[uspUpdCrudComputers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathPrinterForms varchar(100),@UserLog varchar(20)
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
			Update [dbo].[Computers]
				Set Name=x.Name,Description=x.Description,Active=x.Active,
					Maintenance=x.Maintenance,PrintServerID=x.PrintServerID,
					MacAddress=x.MacAddress,Location=x.Location,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Computers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ComputerID int,Name varchar(20),
						Description varchar(100),Active bit,
						Maintenance bit,PrintServerID int,
						MacAddress char(12),Location varchar(50)) x
				Where a.ComputerID=x.ComputerID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select ComputerID 
				From OpenXml (@iDoc,@XmlPath,2) With (ComputerID int))
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudComputerForms] @XmlPathPrinterForms,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [dbo].[uspDelCrudComputers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[Computers]
			Where ComputerID In (Select ComputerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ComputerID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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


Create Or Alter Procedure [dbo].[uspActCrudComputers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[Computers] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[Computers]
			Where ComputerID In (Select ComputerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ComputerID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspGetCrudComputers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[Computers]'
		Set @Columns='Computerid,name,description,active,enabled,maintenance,printserverid,
			macaddress,location,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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
	OBJECT_ID(N'[dbo].[uspRepMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsMenu]
GO	

Create Or Alter Procedure [dbo].[uspRepMenu]
(
	@PadID Tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select PadID,PadName,PadOrdNum,
			MenuID,SubMenu,Header,AssemblyName,
			ParentControl,UserControl,Icon,
			Parameter,OrdNum
			From [dbo].[vMenu]
			Where PadID=@PadID OR @PadID=0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [dbo].[uspGetRegsMenu] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vMenu]'
		Set @Columns='padid,padname,padordnum,
			menuid,submenu,header,assemblyname,parentcontrol,
			usercontrol,icon,parameter,ordnum'
		If len(@Condition)>0 and @Condition<>'0'
			Set @Condition=' Where PadID='+@Condition
		Set @Sql='Select '+@Columns+' From '+@Source+@Condition
		Exec(@Sql)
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

Create Or Alter Procedure [dbo].[uspUpdRegsMenu]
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
			Delete From [dbo].[Menu] Where MenuID Not In
				(Select MenuID From OpenXml (@iDoc,@XmlPath,2) With (MenuID int))
					and PadID in (Select PadID From OpenXml (@iDoc,@XmlPath,2) With (PadID int))
			Update [dbo].[Menu]
				Set PadID=x.PadID,SubMenu=x.SubMenu,Header=x.Header,
					AssemblyName=x.AssemblyName,
					ParentControl=x.ParentControl,
					UserControl=x.UserControl,
					Icon=x.Icon,Parameter=x.Parameter,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Menu] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (MenuID int,PadID int,SubMenu varchar(50),
						Header varchar(50),AssemblyName varchar(50),
						ParentControl varchar(50),
						UserControl varchar(50),
						Icon varchar(50),Parameter varchar(20),OrdNum int) x
				Where a.MenuID=x.MenuID	
			Insert Into [dbo].[Menu]
				(PadID,SubMenu,Header,AssemblyName,ParentControl,
					UserControl,Icon,Parameter,OrdNum)
				Select x.PadID,x.SubMenu,x.Header,x.AssemblyName,
					x.ParentControl,x.UserControl,x.Icon,x.Parameter,x.OrdNum
					From OpenXml (@iDoc,@XmlPath,2) 
					With (MenuID int,PadID int,SubMenu varchar(50),
						Header varchar(50),AssemblyName varchar(50),
						ParentControl varchar(50),
						UserControl varchar(50),
						Icon varchar(50),Parameter varchar(20),OrdNum int) x
					Left Outer Join [dbo].[Menu] y On x.MenuID=y.MenuID
					Where y.MenuID Is Null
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
	OBJECT_ID(N'[dbo].[uspGetRegsMenuUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsMenuUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsMenuUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsMenuUsers]
GO

Create Or Alter Procedure [dbo].[uspGetRegsMenuUsers] 
	(
		@UserGroupID tinyint,@UserID int,
		@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		If @UserID<>0
			Select b.PadID,PadName=c.name,PadOrdNum=c.OrdNum,
				a.MenuID,MenuName=b.Header,b.OrdNum,
				a.UserID,UserGroupID=0,
				IsShortCut=case when d.MenuID is null then 0 else 1 end,
				OrderUs=case when d.MenuID is null then 0 else d.OrdNum end,
				IsOpen=isnull(d.IsOpen,0)
				From [dbo].[Permissions] a
				Left Outer Join [dbo].[Menu] b On a.MenuID=b.MenuID
				Left Outer Join [dbo].[PadMenu] c On b.PadID=c.PadID
				Left Outer Join [dbo].[MenuUsers] d On a.MenuID=d.MenuID
					and a.UserID=d.UserID and d.UserGroupID=0
				Where a.UserID=@UserID
		Else
			Begin
				If @UserGroupID=0
					Select a.PadID,PadName=b.Name,PadOrdNum=b.OrdNum,
						a.MenuID,MenuName=a.Header,a.OrdNum,
						UserID=0,c.UserGroupID,
						IsShortCut=case when c.MenuID is null then 0 else 1 end,
						OrderUs=case when c.MenuID is null then 0 else c.OrdNum end,
						IsOpen=isnull(c.IsOpen,0)
						From [dbo].[Menu] a
						Left Outer Join [dbo].[PadMenu] b On a.PadID=a.PadID
						Left Outer Join [dbo].[MenuUsers] c On a.MenuID=c.MenuID
							and c.UserGroupID=0
				Else
					Select a.PadID,PadName=b.Name,PadOrdNum=b.OrdNum,
						a.MenuID,MenuName=a.Header,a.OrdNum,
						UserID=0,c.UserGroupID,
						IsShortCut=case when c.MenuID is null then 0 else 1 end,
						OrderUs=case when c.MenuID is null then 0 else c.OrdNum end,
						IsOpen=isnull(c.IsOpen,0)
						From [dbo].[Menu] a
						Left Outer Join [dbo].[PadMenu] b On a.PadID=a.PadID
						Left Outer Join [dbo].[MenuUsers] c On a.MenuID=c.MenuID
							and c.UserGroupID=@UserGroupID
			End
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

Create Or Alter Procedure [dbo].[uspUpdRegsMenuUsers]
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
			Delete From [dbo].[MenuUsers]
				Where Right('00'+Convert(varchar(2),UserGroupID),2)+Right('0000'+Convert(varchar(4),UserID),4) in 
				(Select Right('00'+Convert(varchar(2),UserGroupID),2)+Right('0000'+Convert(varchar(4),UserID),4)
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserID int))
			Insert Into [dbo].[MenuUsers]
				(UserGroupID,UserID,MenuID,OrdNum,IsOpen)
				Select UserGroupID,UserID,MenuID,OrderUs,IsOpen
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserID int,MenuID int,OrderUs int,IsOpen bit)
					Where OrderUs<>0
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
	OBJECT_ID(N'[dbo].[uspGetPadMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPadMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsPadMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsPadMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsPadMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsPadMenu]
GO

Create Or Alter Procedure [dbo].[uspGetPadMenu]
As
Begin
	Select PadID,Name,OrdNum
		From [dbo].[PadMenu]
End	
GO

Create Or Alter Procedure [dbo].[uspGetRegsPadMenu] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[PadMenu]'
		Set @Columns='padid,name,icon,ordnum'
		Set @Sql='Select '+@Columns+' From '+@Source
		Exec(@Sql)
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

Create Or Alter Procedure [dbo].[uspUpdRegsPadMenu]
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
			Delete From [dbo].[PadMenu]	
				Where PadID Not In (Select PadID
				From OpenXml (@iDoc,@XmlPath,2) 
					With (PadID int))
			Update [dbo].[PadMenu]
				Set Name=x.Name,Icon=x.Icon,
					OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[PadMenu] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PadID int,Name varchar(50),
						Icon varchar(50),OrdNum int) x
				Where a.PadID=x.PadID	
			Insert Into [dbo].[PadMenu]
				(Name,Icon,OrdNum)
				Select x.Name,x.Icon,x.OrdNum
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PadID int,Name varchar(50),
						Icon varchar(50),OrdNum int) x
					Left Outer Join [dbo].[PadMenu] y On x.PadID=y.PadID
					Where y.PadID Is Null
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
	OBJECT_ID(N'[dbo].[uspGetPaperSizes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPaperSizes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudPaperSizes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudPaperSizes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudPaperSizes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudPaperSizes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudPaperSizes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudPaperSizes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudPaperSizes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudPaperSizes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudPaperSizes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudPaperSizes]
GO

Create Or Alter Procedure [dbo].[uspGetPaperSizes]
As
Begin
	Select PaperSizeID,Name
		From [dbo].[PaperSizes]
		Where Enabled=1 and Active=1
End	
GO

Create Or Alter Procedure [dbo].[uspAddCrudPaperSizes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[PaperSizes]
				(Name,Active,Length,Width,CreUser)
				Select Name,Active,Length,Width,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Length int,Width int,Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Or Alter Procedure [dbo].[uspUpdCrudPaperSizes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Update [dbo].[PaperSizes]
				Set Name=x.Name,Active=x.Active,
					Length=x.Length,Width=x.Width,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[PaperSizes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PaperSizeID int,Name varchar(20),
						Active bit,Length int,Width int) x
				Where a.PaperSizeID=x.PaperSizeID	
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

Create Or Alter Procedure [dbo].[uspDelCrudPaperSizes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[PaperSizes]
			Where PaperSizeID In (Select PaperSizeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PaperSizeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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


Create Or Alter Procedure [dbo].[uspActCrudPaperSizes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[PaperSizes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[PaperSizes]
			Where PaperSizeID In (Select PaperSizeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PaperSizeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspGetCrudPaperSizes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[PaperSizes]'
		Set @Columns='PaperSizeid,name,length,width,active,enabled,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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
	OBJECT_ID(N'[dbo].[uspGetPaperTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPaperTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudPaperTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudPaperTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudPaperTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudPaperTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudPaperTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudPaperTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudPaperTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudPaperTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudPaperTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudPaperTypes]
GO

Create Or Alter Procedure [dbo].[uspGetPaperTypes]
As
Begin
	Select PaperTypeID,Name
		From [dbo].[PaperTypes]
		Where Enabled=1 and Active=1
End	
GO

Create Or Alter Procedure [dbo].[uspAddCrudPaperTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[PaperTypes]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Or Alter Procedure [dbo].[uspUpdCrudPaperTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Update [dbo].[PaperTypes]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[PaperTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PaperTypeID int,Name varchar(20),
						Active bit) x
				Where a.PaperTypeID=x.PaperTypeID	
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

Create Or Alter Procedure [dbo].[uspDelCrudPaperTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[PaperTypes]
			Where PaperTypeID In (Select PaperTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PaperTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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


Create Or Alter Procedure [dbo].[uspActCrudPaperTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[PaperTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[PaperTypes]
			Where PaperTypeID In (Select PaperTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PaperTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspGetCrudPaperTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[PaperTypes]'
		Set @Columns='PaperTypeid,name,active,enabled,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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
	OBJECT_ID(N'[dbo].[uspRepPermissionGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepPermissionGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsPermissionGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsPermissionGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsPermissionGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsPermissionGroups]
GO

Create Or Alter Procedure [dbo].[uspRepPermissionGroups]
(
	@UserGroupID tinyint,@UserLevelID tinyint,
	@PadID Tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select UserGroupName=b.Name,UserLevelName=c.Name,
			TemplateName=isnull(d.Name,''),
			a.PadName,a.PadOrdNum,a.MenuID,a.MenuName,a.OrdNum,
			a.IsShortCut,a.IsVisible,a.IsEnabled,
			a.IsEnabledQ,a.IsEnabledR,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
			From [dbo].[vPermissionGroups] a
			Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
			Left Outer Join [dbo].[UserLevels] c On a.UserLevelID=c.UserLevelID
			Left Outer Join [dbo].[Templates] d On a.TemplateID=d.TemplateID
			Where (a.UserGroupID=@UserGroupID or @UserGroupID=0)
				and (a.UserLevelID=@UserLevelID or @UserLevelID=0)
				and (a.PadID=@PadID OR @PadID=0)
				and a.IsExist=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [dbo].[uspGetRegsPermissionGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vPermissionGroups]'
		Set @Columns='usergroupid,userlevelid,padid,padname,padordnum,
			menuid,menuname,ordnum,isshortcut,templateid,templatename,
			isvisible,isenabled,userlevelid,isenabledq,isenabledr,
			isenabledi,isenabledu,isenabledd,isenableds'
		If len(@Condition)>0
			Set @Condition=' Where '+@Condition
		Set @Sql='Select '+@Columns+' From '+@Source+@Condition
		Exec(@Sql)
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

Create Or Alter Procedure [dbo].[uspUpdRegsPermissionGroups]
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
			Delete From [dbo].[PermissionGroups]
				Where UserGroupID in (Select UserGroupID 
				From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int))
                and UserLevelID in (Select UserLevelID 
				From OpenXml (@iDoc,@XmlPath,2) 
					With (UserLevelID int))
				and MenuID in (Select MenuID From [dbo].[Menu]
				Where PadID in (Select PadID From OpenXml (@iDoc,@XmlPath,2)
					With (PadID int) Group By PadID))
			Insert Into [dbo].[PermissionGroups]
				(UserGroupID,UserLevelID,MenuID,IsVisible,IsEnabled,TemplateID,IsShortCut,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)
				Select UserGroupID,UserLevelID,MenuID,IsVisible,IsEnabled,TemplateID,IsShortCut,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,MenuID int,IsVisible bit,IsEnabled bit,
						IsShortCut bit,TemplateID int,IsEnabledQ bit,IsEnabledR bit,
						IsEnabledI bit,IsEnabledU bit,IsEnabledD bit,IsEnabledS bit)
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
	OBJECT_ID(N'[dbo].[uspRepPermissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepPermissions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsPermissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsPermissions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsPermissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsPermissions]
GO

Create Or Alter Procedure [dbo].[uspRepPermissions]
(
	@UserID int,
	@UserGroupID tinyint,@UserLevelID tinyint,
	@PadID Tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select b.UserName,b.UserGroupName,b.UserLevelName,
			a.PadName,a.PadOrdNum,a.MenuName,a.OrdNum,
			TemplateName=isnull(c.Name,''),
			a.IsShortCut,a.IsVisible,a.IsEnabled,
			a.IsEnabledQ,a.IsEnabledR,a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
			From [dbo].[vPermissions] a
			Left Outer Join [dbo].[vUsers] b On a.UserID=b.UserID
			Left Outer Join [dbo].[Templates] c On a.TemplateID=c.TemplateID
			Where (a.UserID=@UserID or @UserID=0)
				and (b.UserGroupID=@UserGroupID or @UserGroupID=0)
				and (b.UserLevelID=@UserLevelID or @UserLevelID=0)
				and (a.PadID=@PadID OR @PadID=0)
				and a.IsExist=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [dbo].[uspGetRegsPermissions] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vPermissions]'
		Set @Columns='userid,padid,padname,padordnum,menuid,menuname,ordnum,
			isshortcut,templateid,templatename,userlevelid,userlevelname,
			isvisible,isenabled,isenabledq,isenabledr,isenabledi,isenabledu,
			isenabledd,isenableds'
		If len(@Condition)>0
			Set @Condition=' Where '+@Condition
		Set @Sql='Select '+@Columns+' From '+@Source+@Condition
		Exec(@Sql)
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

Create Or Alter Procedure [dbo].[uspUpdRegsPermissions]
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
			Delete From [dbo].[Permissions]
				Where UserID in (Select UserID 
				From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int))
				and MenuID in (Select MenuID From [dbo].[Menu]
				Where PadID in (Select PadID From OpenXml (@iDoc,@XmlPath,2)
					With (PadID int) Group By PadID))
			Insert Into [dbo].[Permissions]
				(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)
				Select UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,MenuID int,IsVisible bit,IsEnabled bit,
						UserLevelID int,TemplateID int,IsEnabledQ bit,IsEnabledR bit,
						IsEnabledI bit,IsEnabledU bit,IsEnabledD bit,IsEnabledS bit)
			Insert Into [dbo].[MenuUsers]
				(UserID,MenuID,OrdNum,IsOpen)
				Select a.UserID,a.MenuID,99,0
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,MenuID int,IsShortCut bit) a
					Left Outer Join [dbo].[MenuUsers] b On a.UserID=b.UserID
						and a.MenuID=b.MenuID
					Where a.IsShortCut=1 and b.UserID is null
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
	OBJECT_ID(N'[dbo].[uspGetPrinterTrays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPrinterTrays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudPrinterTrays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudPrinterTrays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudPrinterTrays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudPrinterTrays]
GO

Create Or Alter Procedure [dbo].[uspGetPrinterTrays]
(
	@PrintFormName varchar(20),
	@UserLog varchar(20),@ComputerName varchar(20)
)
As
Begin
	Declare @UserGroupName varchar(20),
		@PrintServerID int,@PrintServer varchar(20),
		@UserGroupID int,@ComputerID int,
		@PrintTrayID int,@PrintFormID int
	If @UserLog<>''
		Set @UserGroupName=(Select b.Name From [dbo].[Users] a
			Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
			Where a.UserName=@UserLog)
	If @UserGroupName Is Null Set @UserGroupName=''
	Set @PrintFormID=(Select PrintFormID From [dbo].[PrintForms]
		Where Name=@PrintFormName)
	If @PrintFormID Is Null Set @PrintFormID=0
	Set @PrintServerID=(Select a.PrintServerID 
		From [dbo].[Computers] a
		Left Outer Join [dbo].[PrintServers] b On a.PrintServerID=b.PrintServerID
		Where a.Name=@ComputerName and b.Active=1)
	If @PrintServerID Is Null
		Begin
			Set @PrintServerID=(Select a.PrintServerID 
				From [dbo].[UserGroups] a
				Left Outer Join [dbo].[PrintServers] b On a.PrintServerID=b.PrintServerID
				Where a.Name=@UserGroupName and b.Active=1)
			If @PrintServerID Is Null	
				Set @PrintServerID=(Select Top 1 PrintServerID From [dbo].[PrintServers]
					Where Enabled=1 and Active=1 Order By PrintServerID)
		End
	Set @PrintServer=(Select Name From [dbo].[PrintServers]
		Where PrintServerID=@PrintServerID)
	if @PrintServer Is Null Set @PrintServer=''
	Set @UserGroupID=(Select UserGroupID From [dbo].[UserGroups]
		Where Name=@UserGroupName)
	If @UserGroupID Is Null Set @UserGroupID=0
	Set @ComputerID=(Select ComputerID From [dbo].[Computers]
		Where Name=@ComputerName)
	If @ComputerID Is Null Set @ComputerID=0
	Set @PrintTrayID=(Select PrintTrayID From [dbo].[ComputerForms]
		Where PrintFormID=@PrintFormID and ComputerID=@ComputerID)
	If @PrintTrayID Is Null Or @PrintTrayID=0
		Begin
			Set @PrintTrayID=(Select PrintTrayID From [dbo].[UserGroupForms]
				Where PrintFormID=@PrintFormID and UserGroupID=@UserGroupID)			
			If @PrintTrayID Is Null Or @PrintTrayID=0
				Begin
					Set @PrintTrayID=(Select PrintTrayID From [dbo].[ComputerForms]
						Where PrintFormID=@PrintFormID and ComputerID=1)
					If @PrintTrayID Is Null Set @PrintTrayID=0
				End
		End
	Select PrintTrayID,PrinterName,Location,IsDefault=1,
		PrinterTrayName=case when @PrintServer='' then '' else
			'\\'+@PrintServer+'\' end+PrinterName
		From [dbo].[vPrinterTrays]
		Where PrintTrayID=@PrintTrayID and Active=1
	Union
	Select PrintTrayID,PrinterName,Location,IsDefault=0,
		PrinterTrayName=case when @PrintServer='' then '' else
			'\\'+@PrintServer+'\' end+PrinterName
		From [dbo].[vPrinterTrays]
		Where PrintFormName=@PrintFormName
			and PrintTrayID<>@PrintTrayID 
			and Active=1 and IsPrivate=0
End	
GO

Create Or Alter Procedure [dbo].[uspGetCrudPrinterTrays] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @i tinyint=1,@Trays tinyint=
			(Select Trays From [dbo].[Printers] Where PrinterID=@EntityID)
		Create Table #Trays (Tray tinyint)
		While @i<=@Trays
			Begin
				Insert Into #Trays (Tray) Values (@i)
				Set @i=@i+1
			End
		Select PrinterID=@EntityID,a.Tray,
			Active=isnull(b.Active,0),IsPrivate=isnull(b.IsPrivate,0),
			PrintFormID=isnull(b.PrintFormID,0),PrintFormName=isnull(c.Name,''),
			PaperSize=isnull(c.PaperSize,''),PaperType=isnull(c.PaperType,''),
			Orientation=isnull(c.Orientation,''),BothSides=isnull(c.BothSides,''),
			PagesPerSheet=isnull(c.PagesPerSheet,0)
			From #Trays a
			Left Outer Join [dbo].[PrinterTrays] b On b.PrinterID=@EntityID
				and a.Tray=b.Tray
			Left Outer Join [dbo].[vPrintForms] c On b.PrintFormID=c.PrintFormID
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

Create Or Alter Procedure [dbo].[uspUpdCrudPrinterTrays] 
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[PrinterTrays]
				Set PrintFormID=x.PrintFormID,
					Active=x.Active,IsPrivate=x.IsPrivate
				From [dbo].[PrinterTrays] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrinterID int,Tray tinyint,PrintFormID int,
						Active bit,IsPrivate bit) x
				Where a.PrinterID=@EntityID and a.Tray=x.Tray
			Insert Into [dbo].[PrinterTrays]
				(PrinterID,Tray,PrintFormID,Active,IsPrivate)
				Select @EntityID,x.Tray,x.PrintFormID,x.Active,x.IsPrivate
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PrinterID int,Tray tinyint,PrintFormID int,
						Active bit,IsPrivate bit) x
					Left Outer Join [dbo].[PrinterTrays] y On 
						@EntityID=y.PrinterID and x.Tray=y.Tray
					Where y.PrinterID Is Null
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
	OBJECT_ID(N'[dbo].[uspGetPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPrinters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspRepPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepPrinters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudPrinters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudPrinters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudPrinters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudPrinters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudPrinters]
GO

Create Or Alter Procedure [dbo].[uspGetPrinters]
As
Begin
	Select PrinterID,Name
		From [dbo].[Printers]
		Where Enabled=1 and Active=1 and Maintenance=0
End	
GO

Create Or Alter Procedure [dbo].[uspRepPrinters]
(
	@Filter TinyInt,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select PrinterID,Name,Description,Location,Active,Maintenance
			From [dbo].[Printers]
			Where Enabled=1 and (case when @Filter=0 and Active=1 then 1
				when @Filter=1 and Active=0 then 1
				when @Filter=2 then 1 else 0 end=1)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [dbo].[uspAddCrudPrinters]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathPrinterTrays varchar(100),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[Printers]
				(Name,Description,Active,Trays,Maintenance,MacAddress,
					Location,Driver,CreUser)
				Select Name,Description,Active,Trays,Maintenance,MacAddress,
					Location,Driver,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Description varchar(100),
						Active bit,Trays tinyint,
						Maintenance bit,MacAddress char(12),
						Location varchar(50),Driver varchar(50))
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudPrinterTrays] @XmlPathPrinterTrays,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [dbo].[uspUpdCrudPrinters]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathPrinterTrays varchar(100),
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
			Update [dbo].[Printers]
				Set Name=x.Name,Description=x.Description,
					Active=x.Active,Trays=x.Trays,
					Maintenance=x.Maintenance,MacAddress=x.MacAddress,
					Location=x.Location,Driver=x.Driver,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Printers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrinterID int,Name varchar(20),
						Description varchar(100),Active bit,
						Trays tinyint,Maintenance bit,MacAddress char(12),
						Location varchar(50),Driver varchar(50)) x
				Where a.PrinterID=x.PrinterID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select PrinterID 
				From OpenXml (@iDoc,@XmlPath,2) With (PrinterID int))
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudPrinterTrays] @XmlPathPrinterTrays,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Or Alter Procedure [dbo].[uspDelCrudPrinters] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[Printers]
			Where PrinterID In (Select PrinterID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PrinterID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspActCrudPrinters] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[Printers] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[Printers]
			Where PrinterID In (Select PrinterID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PrinterID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspGetCrudPrinters] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[Printers]'
		Set @Columns='Printerid,name,description,active,enabled,trays,maintenance,macaddress,
			location,driver,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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
	OBJECT_ID(N'[dbo].[uspGetPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudPrintForms]
GO

Create Or Alter Procedure [dbo].[uspGetPrintForms]
As
Begin
	Select a.PrintFormID,a.Name,PaperSize=isnull(b.Name,''),
		PaperType=isnull(c.Name,''),a.Orientation,
		a.BothSides,a.PagesPerSheet
		From [dbo].[PrintForms] a
		Left Outer Join [dbo].[PaperSizes] b On a.PaperSizeID=b.PaperSizeID
		Left Outer Join [dbo].[PaperTypes] c On a.PaperTypeID=c.PaperTypeID
		Where a.Active=1
End	
GO

Create Or Alter Procedure [dbo].[uspAddCrudPrintForms]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[PrintForms]
				(Name,Active,PaperSizeID,PaperTypeID,Orientation,
					BothSides,PagesPerSheet,CreUser)
				Select Name,Active,PaperSizeID,PaperTypeID,Orientation,
					BothSides,PagesPerSheet,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Active bit,PaperSizeID tinyint,
						PaperTypeID tinyint,Orientation char(10),
						BothSides varchar(20),PagesPerSheet tinyint)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Or Alter Procedure [dbo].[uspUpdCrudPrintForms]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Update [dbo].[PrintForms]
				Set Name=x.Name,Active=x.Active,PaperSizeID=x.PaperSizeID,
					PaperTypeID=x.PaperTypeID,Orientation=x.Orientation,
					BothSides=x.BothSides,PagesPerSheet=x.PagesPerSheet,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[PrintForms] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,Name varchar(20),Active bit,
						PaperSizeID tinyint,PaperTypeID tinyint,
						Orientation char(10),BothSides varchar(20),
						PagesPerSheet tinyint) x
				Where a.PrintFormID=x.PrintFormID	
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

Create Or Alter Procedure [dbo].[uspDelCrudPrintForms] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[PrintForms]
			Where PrintFormID In (Select PrintFormID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PrintFormID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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


Create Or Alter Procedure [dbo].[uspActCrudPrintForms] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[PrintForms] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[PrintForms]
			Where PrintFormID In (Select PrintFormID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PrintFormID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspGetCrudPrintForms] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[PrintForms]'
		Set @Columns='PrintFormID,name,active,enabled,papersizeid,papertypeid,bothside,
			orientation,pagespersheet,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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
	OBJECT_ID(N'[dbo].[uspGetPrintServers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPrintServers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudPrintServers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudPrintServers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudPrintServers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudPrintServers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudPrintServers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudPrintServers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudPrintServers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudPrintServers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudPrintServers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudPrintServers]
GO

Create Or Alter Procedure [dbo].[uspGetPrintServers]
As
Begin
	Select PrintServerID,Name,Location
		From [dbo].[PrintServers]
		Where Enabled=1 and Active=1
End	
GO

Create Or Alter Procedure [dbo].[uspAddCrudPrintServers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[PrintServers]
				(Name,Active,Location,CreUser)
				Select Name,Active,Location,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Active bit,Location varchar(50))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Or Alter Procedure [dbo].[uspUpdCrudPrintServers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Update [dbo].[PrintServers]
				Set Name=x.Name,Active=x.Active,Location=x.Location,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[PrintServers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrintServerID int,Name varchar(20),
						Active bit,Location varchar(50)) x
				Where a.PrintServerID=x.PrintServerID	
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

Create Or Alter Procedure [dbo].[uspDelCrudPrintServers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[PrintServers]
			Where PrintServerID In (Select PrintServerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PrintServerID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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


Create Or Alter Procedure [dbo].[uspActCrudPrintServers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[PrintServers] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[PrintServers]
			Where PrintServerID In (Select PrintServerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PrintServerID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspGetCrudPrintServers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[PrintServers]'
		Set @Columns='PrintServerid,name,active,enabled,location,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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
	OBJECT_ID(N'[dbo].[uspAddCrudProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudProcess]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudProcess]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudProcess]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudProcess]
GO


Create Or Alter Procedure [dbo].[uspAddCrudProcess]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[Process]
				(Name,Folder,CreUser)
				Select Name,Folder,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(100),Folder varchar(100))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Or Alter Procedure [dbo].[uspUpdCrudProcess]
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
			Update [dbo].[Process]
				Set Name=x.Name,Folder=x.Folder,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Process] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProcID int,Name varchar(100),
						Folder varchar(100)) x
				Where a.ProcID=x.ProcID	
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

Create Or Alter Procedure [dbo].[uspDelCrudProcess] 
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
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[Process]
			Where ProcID In (Select ProcID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ProcID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspGetCrudProcess] 
	(
		@Condition varchar(200)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[Process]'
		Set @Columns='ProcID,name,Folder,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudTemplateDetails]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudTemplateDetails]
GO

Create Or Alter Procedure [dbo].[uspGetTemplates]
As
Begin
	Select TemplateID,Name
		From [dbo].[Templates]
		Where Enabled=1 and Active=1
End	
GO

Create Or Alter Procedure [dbo].[uspAddCrudTemplates]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetails varchar(50),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max),@EntityID int	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [dbo].[Templates]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Set @EntityID=(Select Scope_Identity())

			Insert Into [dbo].[TemplateDetails]
				(TemplateID,PageNo,OrdNum,Field,Label,AssemblyName,ClassName,
					StyleName,CntAddRow,CntVerticalOrientation,CntIsRequired,
					CntIsGridQuery,CntTipNote,CntIsReadOnly,LblWidth,LblFontSize,
					LblAlignment,LblFontStyle,LblForeGround,LblBackGround,
					ValWidth,ValFontSize,ValBinding,TxtAlignment,
					TxtCharacterCasing,TxtDataType,TxtMask,TxtStringFormatEnabled,
					TxtStringFormatDisabled,TxtValidationRule)
					Select @EntityID,PageNo,OrdNum,Field,Label,AssemblyName,ClassName,
					StyleName,CntAddRow,CntVerticalOrientation,CntIsRequired,
					CntIsGridQuery,CntTipNote,CntIsReadOnly,LblWidth,LblFontSize,
					LblAlignment,LblFontStyle,LblForeGround,LblBackGround,
					ValWidth,ValFontSize,ValBinding,TxtAlignment,
					TxtCharacterCasing,TxtDataType,TxtMask,TxtStringFormatEnabled,
					TxtStringFormatDisabled,TxtValidationRule
					From OpenXml (@iDoc,@XmlPathDetails,2) 
					With (PageNo tinyint,OrdNum tinyint,
					Field varchar(30),Label varchar(30),AssemblyName varchar(60),
					ClassName varchar(60),StyleName varchar(60),CntAddRow bit,
					CntVerticalOrientation bit,CntIsRequired bit,
					CntIsGridQuery bit,CntTipNote varchar(200),CntIsReadOnly bit,
					LblWidth int,LblFontSize tinyint,LblAlignment varchar(6),
					LblFontStyle varchar(50),LblForeGround varchar(20),
					LblBackGround varchar(20),ValWidth int,ValFontSize tinyint,
					ValBinding bit,TxtAlignment varchar(6),
					TxtCharacterCasing varchar(6),TxtDataType varchar(20),
					TxtMask varchar(20),TxtStringFormatEnabled varchar(20),
					TxtStringFormatDisabled varchar(20),TxtValidationRule varchar(50))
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

Create Or Alter Procedure [dbo].[uspUpdCrudTemplates]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetails varchar(50),@UserLog varchar(20)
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
			Update [dbo].[Templates]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Templates] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TemplateID int,Name char(30),Active bit) x
				Where a.TemplateID=x.TemplateID	
			Set @Flag=@@Rowcount

			Delete From [dbo].[TemplateDetails]
				Where TemplateID in (Select TemplateID From	
				OpenXml (@iDoc,@XmlPathDetails,2) With (TemplateID int)
				Group By TemplateID)
			Insert Into [dbo].[TemplateDetails]
				(TemplateID,PageNo,OrdNum,Field,Label,AssemblyName,ClassName,
					StyleName,CntAddRow,CntVerticalOrientation,CntIsRequired,
					CntIsGridQuery,CntTipNote,CntIsReadOnly,LblWidth,LblFontSize,
					LblAlignment,LblFontStyle,LblForeGround,LblBackGround,
					ValWidth,ValFontSize,ValBinding,TxtAlignment,
					TxtCharacterCasing,TxtDataType,TxtMask,TxtStringFormatEnabled,
					TxtStringFormatDisabled,TxtValidationRule)
					Select TemplateID,PageNo,OrdNum,Field,Label,AssemblyName,ClassName,
					StyleName,CntAddRow,CntVerticalOrientation,CntIsRequired,
					CntIsGridQuery,CntTipNote,CntIsReadOnly,LblWidth,LblFontSize,
					LblAlignment,LblFontStyle,LblForeGround,LblBackGround,
					ValWidth,ValFontSize,ValBinding,TxtAlignment,
					TxtCharacterCasing,TxtDataType,TxtMask,TxtStringFormatEnabled,
					TxtStringFormatDisabled,TxtValidationRule
					From OpenXml (@iDoc,@XmlPathDetails,2) 
					With (TemplateID int,PageNo tinyint,OrdNum tinyint,
					Field varchar(30),Label varchar(30),AssemblyName varchar(60),
					ClassName varchar(60),StyleName varchar(60),CntAddRow bit,
					CntVerticalOrientation bit,CntIsRequired bit,
					CntIsGridQuery bit,CntTipNote varchar(200),CntIsReadOnly bit,
					LblWidth int,LblFontSize tinyint,LblAlignment varchar(6),
					LblFontStyle varchar(50),LblForeGround varchar(20),
					LblBackGround varchar(20),ValWidth int,ValFontSize tinyint,
					ValBinding bit,TxtAlignment varchar(6),
					TxtCharacterCasing varchar(6),TxtDataType varchar(20),
					TxtMask varchar(20),TxtStringFormatEnabled varchar(20),
					TxtStringFormatDisabled varchar(20),TxtValidationRule varchar(50))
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

Create Or Alter Procedure [dbo].[uspDelCrudTemplates] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[Templates]
			Where TemplateID In (Select TemplateID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TemplateID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspActCrudTemplates] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[Templates] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[Templates]
			Where TemplateID In (Select TemplateID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TemplateID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspGetCrudTemplates] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[Templates]'
		Set @Columns='Templateid,name,active,enabled,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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

Create Or Alter Procedure [dbo].[uspGetCrudTemplateDetails] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Sql varchar(1000)
		Set @Sql='Select * From [dbo].[TemplateDetails] Where TemplateID='+
			Convert(char,@EntityID)
		Exec(@Sql)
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
	OBJECT_ID(N'[dbo].[uspAddCrudThemes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudThemes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudThemes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudThemes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudThemes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudThemes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudThemes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudThemes]
GO

Create Or Alter Procedure [dbo].[uspAddCrudThemes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[Themes]
				(Name,Skin,CreUser)
				Select Name,Skin,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Skin char(20))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Or Alter Procedure [dbo].[uspUpdCrudThemes]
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
			Update [dbo].[Themes]
				Set Name=x.Name,Skin=x.Skin,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Themes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ThemeID int,Name char(30),Skin char(20)) x
				Where a.ThemeID=x.ThemeID	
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

Create Or Alter Procedure [dbo].[uspDelCrudThemes] 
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
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[Themes]
			Where ThemeID In (Select ThemeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ThemeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspGetCrudThemes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[Themes]'
		Set @Columns='Themeid,name,skin,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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
	OBJECT_ID(N'[dbo].[uspUpdCrudUserGroupForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudUserGroupForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudUserGroupForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudUserGroupForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetUserGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudUserGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudUserGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudUserGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudUserGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudUserGroups]
GO

Create Or Alter Procedure [dbo].[uspGetCrudUserGroupForms] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select UserGroupID=@EntityID,a.PrintFormID,PrintFormName=a.Name,
			a.PaperSize,a.PaperType,a.Orientation,a.BothSides,a.PagesPerSheet,
			PrintTrayID=isnull(c.PrintTrayID,0),PrinterName=isnull(c.PrinterName,''),
			Location=isnull(c.Location,'')
			From [dbo].[vPrintForms] a
			Left Outer Join [dbo].[UserGroupForms] b On a.PrintFormID=b.PrintFormID
				and b.UserGroupID=@EntityID
			Left Outer Join [dbo].[vPrinterTrays] c On b.PrintTrayID=c.PrintTrayID
			Where a.Active=1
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

Create Or Alter Procedure [dbo].[uspUpdCrudUserGroupForms] 
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [dbo].[UserGroupForms]
				Where UserGroupID=@EntityID and PrintTrayID=0
			Update [dbo].[UserGroupForms]
				Set PrintTrayID=x.PrintTrayID
				From [dbo].[UserGroupForms] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,PrintTrayID int) x
				Where a.UserGroupID=@EntityID and a.PrintFormID=x.PrintFormID
			Insert Into [dbo].[UserGroupForms]
				(UserGroupID,PrintFormID,PrintTrayID)
				Select @EntityID,x.PrintFormID,x.PrintTrayID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,PrintTrayID int) x
					Left Outer Join [dbo].[UserGroupForms] y On 
						@EntityID=y.UserGroupID and x.PrintFormID=y.PrintFormID
					Where y.UserGroupID Is Null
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

Create Or Alter Procedure [dbo].[uspGetUserGroups]
As
Begin
	Select UserGroupID,Name,Active
		From [dbo].[UserGroups]
End	
GO

Create Or Alter Procedure [dbo].[uspAddCrudUserGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPrinterForms varchar(100),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[UserGroups]
				(Name,Active,PrintServerID,Location,CreUser)
				Select Name,Active,PrintServerID,Location,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,
						PrintServerID tinyint,Location varchar(50))
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudUserGroupForms] @XmlPathPrinterForms,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [dbo].[uspUpdCrudUserGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPrinterForms varchar(100),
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
			Update [dbo].[UserGroups]
				Set Name=x.Name,Active=x.Active,
					PrintServerID=x.PrintServerID,Location=x.Location,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[UserGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,Name char(30),Active bit,
						PrintServerID tinyint,Location varchar(50)) x
				Where a.UserGroupID=x.UserGroupID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select UserGroupID 
				From OpenXml (@iDoc,@XmlPath,2) With (UserGroupID int))
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudUserGroupForms] @XmlPathPrinterForms,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [dbo].[uspDelCrudUserGroups] 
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
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[UserGroups]
			Where UserGroupID In (Select UserGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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


Create Or Alter Procedure [dbo].[uspActCrudUserGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[UserGroups] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[UserGroups]
			Where UserGroupID In (Select UserGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspGetCrudUserGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[UserGroups]'
		Set @Columns='usergroupid,name,active,enabled,printserverid,location,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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
	OBJECT_ID(N'[dbo].[uspGetUserLevels]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetUserLevels]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudUserLevels]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudUserLevels]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudUserLevels]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudUserLevels]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudUserLevels]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudUserLevels]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudUserLevels]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudUserLevels]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudUserLevels]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudUserLevels]
GO

Create Or Alter Procedure [dbo].[uspGetUserLevels]
As
Begin
	Select UserLevelID,Name
		From [dbo].[UserLevels]
End	
GO


Create Or Alter Procedure [dbo].[uspAddCrudUserLevels]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[UserLevels]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Or Alter Procedure [dbo].[uspUpdCrudUserLevels]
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
			Update [dbo].[UserLevels]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[UserLevels] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserLevelID int,Name char(30)) x
				Where a.UserLevelID=x.UserLevelID	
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

Create Or Alter Procedure [dbo].[uspDelCrudUserLevels] 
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
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[UserLevels]
			Where UserLevelID In (Select UserLevelID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserLevelID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspGetCrudUserLevels] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[UserLevels]'
		Set @Columns='UserLevelid,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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
	OBJECT_ID(N'[dbo].[uspRepUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudUsers]
GO

Create Or Alter Procedure [dbo].[uspRepUsers]
(
	@Filter int,
	@UserGroupID tinyint,@UserLevelID tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.UserID,a.UserName,a.Active,a.Resolution,a.FormZoom,
			a.UserGroupID,UserGroupName=isnull(b.Name,''),
			a.UserLevelID,UserLevelName=isnull(c.Name,'')
			From [dbo].[Users] a
			Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
			Left Outer Join [dbo].[UserLevels] c On a.UserLevelID=c.UserLevelID
			Where a.Enabled=1 and (case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@UserGroupID=0 or @UserGroupID=a.UserGroupID)
				and (@UserLevelID=0 or @UserLevelID=a.UserLevelID))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [dbo].[uspGetUsers]
As
Begin
	Select UserID,UserName,UserGroupID,Active,UpdUser,UpdDate
		From [dbo].[Users] 
End	
GO

Create Or Alter Procedure [dbo].[uspAddCrudUsers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[Users]
				(UserName,Active,UserGroupID,UserLevelID,
					ThemeID,Email,Resolution,FormZoom,CreUser)
				Select UserName,Active,UserGroupID,UserLevelID,
					ThemeID,Email,Resolution,FormZoom,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserName char(20),Active bit,UserGroupID int,
						UserLevelID int,ThemeID int,Email varchar(50),
						Resolution varchar(15),FormZoom int)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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


Create Or Alter Procedure [dbo].[uspUpdCrudUsers]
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
				Set UserName=x.UserName,Active=x.Active,
					UserGroupID=x.UserGroupID,UserLevelID=x.UserLevelID,
					ThemeID=x.ThemeID,Email=x.Email,
					Resolution=x.Resolution,FormZoom=x.FormZoom,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Users] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,UserName char(20),Active bit,UserGroupID int,
						UserLevelID int,ThemeID int,Email varchar(50),
						Resolution varchar(15),FormZoom int) x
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

Create Or Alter Procedure [dbo].[uspDelCrudUsers] 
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
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[Users]
			Where UserID In (Select UserID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspActCrudUsers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[Users] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[Users]
			Where UserID In (Select UserID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [dbo].[uspGetCrudUsers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vUsers]'
		Set @Columns='userid,username,active,enabled,usergroupid,usergroupname,
			userlevelid,userlevelname,themeid,email,resolution,formzoom,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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
	OBJECT_ID(N'[dbo].[uspGetRegsKeyBindings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsKeyBindings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsKeyBindings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsKeyBindings]
GO

Create Or Alter Procedure [dbo].[uspGetRegsKeyBindings] 
	(
		@UserGroupID tinyint,@UserID int,
		@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		If @UserID<>0
			Select UserGroupID,UserID,KeyGesture,[WriteText]
				From [dbo].[KeyBindings]
				Where UserID=@UserID
		Else
			Begin
				If @UserGroupID=0
					Select UserGroupID,UserID,KeyGesture,[WriteText]
						From [dbo].[KeyBindings]
						Where UserGroupID=0 and UserID=0
				Else
					Select UserGroupID,UserID,KeyGesture,[WriteText]
						From [dbo].[KeyBindings]
						Where UserGroupID=@UserGroupID and UserID=0
			End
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

Create Or Alter Procedure [dbo].[uspUpdRegsKeyBindings]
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
				Where Right('00'+Convert(varchar(2),UserGroupID),2)+Right('0000'+Convert(varchar(4),UserID),4) in 
				(Select Right('00'+Convert(varchar(2),UserGroupID),2)+Right('0000'+Convert(varchar(4),UserID),4)
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserID int))
			Insert Into [dbo].[KeyBindings]
				(UserGroupID,UserID,KeyGesture,[WriteText])
				Select UserGroupID,UserID,KeyGesture,[WriteText]
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserID int,
						KeyGesture varchar(20),[WriteText] varchar(250))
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

ALTER Procedure [dbo].[uspRepPermissionGroups]
(
	@UserGroupID tinyint,@UserLevelID tinyint,
	@PadID Tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
			a.MenuID,MenuName=a.Header,a.OrdNum,
			c.UserGroupID,e.UserLevelID,
			UserGroupName=isnull(c.Name,''),
			UserLevelName=isnull(d.Name,''),
			IsVisible=ISNULL(e.IsVisible,0),	
			IsEnabled=ISNULL(e.IsEnabled,0),
			IsShortCut=ISNULL(e.IsShortCut,0),
			TemplateID=ISNULL(e.TemplateID,0),
			TemplateName=ISNULL(f.Name,''),
			IsEnabledQ=ISNULL(e.IsEnabledQ,0),	
			IsEnabledR=ISNULL(e.IsEnabledR,0),	
			IsEnabledI=ISNULL(e.IsEnabledI,0),	
			IsEnabledU=ISNULL(e.IsEnabledU,0),	
			IsEnabledD=ISNULL(e.IsEnabledD,0),	
			IsEnabledS=ISNULL(e.IsEnabledS,0),
			IsExist=isnull(e.IsEnabled,0)
			From [dbo].[Menu] a
			Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
			Left Outer Join [dbo].[PermissionGroups] e On a.MenuID=e.MenuID
			Left Outer Join [dbo].[UserGroups] c On c.UserGroupID=e.UserGroupID
			Left Outer Join [dbo].[UserLevels] d On d.UserLevelID=e.UserLevelID
			Left Outer Join [dbo].[Templates] f On e.TemplateID=f.TemplateID
			Where (c.UserGroupID=@UserGroupID or @UserGroupID=0)
				and (e.UserLevelID=@UserLevelID or @UserLevelID=0)
				and (a.PadID=@PadID or @PadID=0)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

ALTER Procedure [dbo].[uspGetRegsPermissionGroups] 
	(
		@UserGroupID int,@UserLevelID int,
		@PadID int,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		If @UserLevelID>0
			Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
				a.MenuID,MenuName=a.Header,a.OrdNum,
				c.UserGroupID,d.UserLevelID,
				IsVisible=ISNULL(e.IsVisible,0),	
				IsEnabled=ISNULL(e.IsEnabled,0),
				IsShortCut=ISNULL(e.IsShortCut,0),
				TemplateID=ISNULL(e.TemplateID,0),
				TemplateName=ISNULL(f.Name,''),
				IsEnabledQ=ISNULL(e.IsEnabledQ,0),	
				IsEnabledR=ISNULL(e.IsEnabledR,0),	
				IsEnabledI=ISNULL(e.IsEnabledI,0),	
				IsEnabledU=ISNULL(e.IsEnabledU,0),	
				IsEnabledD=ISNULL(e.IsEnabledD,0),	
				IsEnabledS=ISNULL(e.IsEnabledS,0),
				IsExist=isnull(e.IsEnabled,0)
				From [dbo].[Menu] a
				Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
				Left Outer Join [dbo].[UserGroups] c On c.UserGroupID is not null
				Left Outer Join [dbo].[UserLevels] d On d.UserLevelID is not null
				Left Outer Join [dbo].[PermissionGroups] e On a.MenuID=e.MenuID
					and c.UserGroupID=e.UserGroupID
					and d.UserLevelID=e.UserLevelID
				Left Outer Join [dbo].[Templates] f On e.TemplateID=f.TemplateID
				Where c.UserGroupID=@UserGroupID and d.UserLevelID=@UserLevelID
					and (a.PadID=@PadID or @PadID=0)
		Else
			Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
				a.MenuID,MenuName=a.Header,a.OrdNum,
				c.UserGroupID,UserLevelID=0,
				IsVisible=ISNULL(e.IsVisible,0),	
				IsEnabled=ISNULL(e.IsEnabled,0),
				IsShortCut=ISNULL(e.IsShortCut,0),
				TemplateID=ISNULL(e.TemplateID,0),
				TemplateName=ISNULL(f.Name,''),
				IsEnabledQ=ISNULL(e.IsEnabledQ,0),	
				IsEnabledR=ISNULL(e.IsEnabledR,0),	
				IsEnabledI=ISNULL(e.IsEnabledI,0),	
				IsEnabledU=ISNULL(e.IsEnabledU,0),	
				IsEnabledD=ISNULL(e.IsEnabledD,0),	
				IsEnabledS=ISNULL(e.IsEnabledS,0),
				IsExist=isnull(e.IsEnabled,0)
				From [dbo].[Menu] a
				Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
				Left Outer Join [dbo].[UserGroups] c On c.UserGroupID is not null
				Left Outer Join [dbo].[PermissionGroups] e On a.MenuID=e.MenuID
					and c.UserGroupID=e.UserGroupID
					and e.UserLevelID=0
				Left Outer Join [dbo].[Templates] f On e.TemplateID=f.TemplateID
				Where c.UserGroupID=@UserGroupID 
					and (a.PadID=@PadID or @PadID=0)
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

ALTER Procedure [dbo].[uspUpdRegsPermissions]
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
			Delete From [dbo].[Permissions]
				Where UserID in (Select UserID 
				From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int))
				and MenuID in (Select MenuID From [dbo].[Menu]
				Where PadID in (Select PadID From OpenXml (@iDoc,@XmlPath,2)
					With (PadID int) Group By PadID))
			Insert Into [dbo].[Permissions]
				(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)
				Select UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,MenuID int,IsVisible bit,IsEnabled bit,
						UserLevelID int,TemplateID int,IsEnabledQ bit,IsEnabledR bit,
						IsEnabledI bit,IsEnabledU bit,IsEnabledD bit,IsEnabledS bit)
			Insert Into [dbo].[MenuUsers]
				(UserID,UserGroupID,MenuID,OrdNum,IsOpen)
				Select a.UserID,0,a.MenuID,99,0
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,MenuID int,IsShortCut bit) a
					Left Outer Join [dbo].[MenuUsers] b On a.UserID=b.UserID
						and a.MenuID=b.MenuID
					Where a.IsShortCut=1 and b.UserID is null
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
	OBJECT_ID(N'[dbo].[uspGetParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetParameters]
GO

Create Or Alter Procedure [dbo].[uspGetParameters]
(
	@Condition varchar(200)
)
As
Begin
	Select a.SRVFileName,a.SRVFilePath
		From [dbo].[Parameters] a
		Where a.ParameterID=1
End	
GO

