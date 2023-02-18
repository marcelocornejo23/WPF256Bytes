Create or Alter Procedure [dbo].[uspGetThemesApp]
As
Begin
	Select ThemeID,Name,Skin,Active
		From [dbo].[Themes] 
End	
GO

Create or Alter Procedure [dbo].[uspGetThemes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select ThemeID,Name,Skin,Active
			From [dbo].[Themes] 
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [dbo].[uspGetComputers]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select ComputerID,Name
			From [dbo].[Computers]
			Where Enabled=1 and Active=1 and Maintenance=0 
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [dbo].[uspGetPaperSizes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PaperSizeID,Name
			From [dbo].[PaperSizes]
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

Create or Alter Procedure [dbo].[uspGetPaperTypes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PaperTypeID,Name
			From [dbo].[PaperTypes]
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

Create or Alter Procedure [dbo].[uspGetPrinters]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PrinterID,Name
			From [dbo].[Printers]
			Where Enabled=1 and Active=1 and Maintenance=0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [dbo].[uspGetPrintForms]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PrintFormID,a.Name,PaperSize=isnull(b.Name,''),
			PaperType=isnull(c.Name,''),a.Orientation,
			a.BothSides,a.PagesPerSheet
			From [dbo].[PrintForms] a
			Left Outer Join [dbo].[PaperSizes] b On a.PaperSizeID=b.PaperSizeID
			Left Outer Join [dbo].[PaperTypes] c On a.PaperTypeID=c.PaperTypeID
			Where a.Active=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [dbo].[uspGetPrintServers]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PrintServerID,Name,Location
			From [dbo].[PrintServers]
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

Create or Alter Procedure [dbo].[uspGetCrudProcess] 
	(
		@Condition varchar(200),@UserLog varchar(20)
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
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create or Alter Procedure [dbo].[uspGetTemplates]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select TemplateID,Name
			From [dbo].[Templates]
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

Create or Alter Procedure [dbo].[uspGetUserGroups]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select UserGroupID,Name,Active
			From [dbo].[UserGroups]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [dbo].[uspGetUserLevels]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select UserLevelID,Name
			From [dbo].[UserLevels]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [dbo].[uspGetUsers]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select UserID,UserName,UserGroupID,Active,UpdUser,UpdDate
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

Create or Alter Procedure [dbo].[uspGetCrudPrintForms] 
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
		Set @Columns='PrintFormID,name,active,enabled,papersizeid,papertypeid,bothsides,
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

Create or ALTER Procedure [dbo].[uspGetRegsMenuUsers] 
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

Create or ALTER Procedure [dbo].[uspGetUser]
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

Create or Alter Procedure [dbo].[uspGetUsers]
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
