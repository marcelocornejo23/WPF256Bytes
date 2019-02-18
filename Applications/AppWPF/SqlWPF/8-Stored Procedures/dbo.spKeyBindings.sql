IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsKeyBindings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsKeyBindings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsKeyBindings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsKeyBindings]
GO

Create Procedure [dbo].[uspGetRegsKeyBindings] 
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
