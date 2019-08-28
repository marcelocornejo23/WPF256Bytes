IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdRegsUserAccess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdRegsUserAccess]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsUserAccess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsUserAccess]
GO

Create Procedure [sal].[uspGetRegsUserAccess] 
(
		@UserID int,@SUserID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @UserName varchar(20),@SUserName varchar(20),
			@UserGroupID int,@UserProfileID int
		Select @UserName=UserName From [dbo].[Users] Where UserID=@UserID
		Select @SUserName=UserName,
			@UserGroupID=UserGroupID,@UserProfileID=UserProfileID
			From [dbo].[Users] Where UserID=@SUserID
		Select UserName=@UserName,GroupName,EntityID,EntityName,UnLocked,Locked,IsCustom
			From [sal].[ufnGetUserAccess](@SUserName)
		Union
		Select UserName='',GroupName,EntityID,EntityName,UnLocked,Locked,IsCustom=0
			From [sal].[ufnGetGroupAccess](@UserGroupID,@UserProfileID)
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

Create Procedure [sal].[uspUpdRegsUserAccess]
(
	@EntityID int,
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @UserName varchar(20)=(Select UserName From [dbo].[Users] Where UserID=@EntityID)
			Delete a From [sal].[UserAccess] a
				Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (UserName varchar(20),GroupName varchar(30),
						EntityID int) x
					On a.UserName=x.UserName
						and a.GroupName=x.GroupName
						and a.EntityID=x.EntityID
				Where a.UserName=@UserName and x.EntityID is null

			Update [sal].[UserAccess]
				Set UnLocked=case when x.UnLocked='True' then 1
						when x.Locked='True' then 0 end,
					IsCustom=x.IsCustom,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[UserAccess] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserName varchar(20),GroupName varchar(30),
						EntityID int,IsCustom bit,
						UnLocked varchar(5),Locked varchar(5)) x
				Where a.UserName=x.UserName
					and a.GroupName=x.GroupName
					and a.EntityID=x.EntityID

			Insert Into [sal].[UserAccess]
				(UserName,GroupName,EntityID,IsCustom,UnLocked,UpdUser)
				Select x.UserName,x.GroupName,x.EntityID,x.IsCustom,
					UnLocked=case when x.UnLocked='True' then 1
						when x.Locked='True' then 0 end,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserName varchar(20),GroupName varchar(30),
						EntityID int,IsCustom bit,
						UnLocked varchar(5),Locked varchar(5)) x
					Left Outer Join [sal].[UserAccess] y On x.UserName=y.UserName
						and x.GroupName=y.GroupName
						and x.EntityID=y.EntityID
					Where case 
						when x.UnLocked='True' and x.Locked='False' then 1 
						when x.UnLocked='False' and x.Locked='True' then 1 
						else 0 end=1 
						and y.UserName Is Null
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


