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
			a.Resolution,a.FormZoom,a.OpenMenu,a.DocAdmin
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
			Active,Enabled,ThemeID,Resolution,FormZoom,
			OpenMenu,DocAdmin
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
					DocAdmin=x.DocAdmin,
					Resolution=x.Resolution,FormZoom=x.FormZoom,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Users] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,ThemeID int,DocAdmin bit,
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


