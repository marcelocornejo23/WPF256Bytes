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
