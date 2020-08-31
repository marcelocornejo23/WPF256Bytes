IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetProductGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetProductGroups]
GO

Create Or Alter Procedure [pro].[uspGetProductGroups]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.GroupID,a.Name
			From [pro].[ProductGroups] a
			Where a.GroupID not in 
				(Select GroupID From [pro].[ProductGroupsUserAccess] Where UserName=@UserLog and UnLocked=0)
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
	OBJECT_ID(N'[pro].[uspUpdRegsProductGroupsProfAccess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdRegsProductGroupsProfAccess]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetRegsProductGroupsProfAccess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetRegsProductGroupsProfAccess]
GO

Create Or Alter Procedure [pro].[uspGetRegsProductGroupsProfAccess] 
(
	@UserGroupID int,@UserProfileID int,
	@SUserGroupID int,@SUserProfileID int,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try     
		Select UserGroupID=@UserGroupID,UserProfileID=@UserProfileID,
			a.GroupID,GroupName=a.Name,
			b.UnLocked,Locked=case when b.UnLocked=0 then 1 
			when b.UnLocked=1 then 0 else null end
			From [pro].[ProductGroups] a
			Left Outer Join [pro].[ProductGroupsProfAccess] b On a.GroupID=b.GroupID
				and b.UserGroupID=@SUserGroupID 
				and b.UserProfileID=@SUserProfileID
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

Create Or Alter Procedure [pro].[uspUpdRegsProductGroupsProfAccess]
(
	@UserGroupID int,@UserProfileID int,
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
			Delete a From [pro].[ProductGroupsProfAccess] a
				Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserProfileID int,GroupID int) x
					On a.UserGroupid=x.UserGroupID
						and a.UserProfileID=x.UserProfileID
						and a.GroupID=x.GroupID
				Where a.UserGroupID=@UserGroupID
					and a.UserProfileID=@UserProfileID
					and x.GroupID is null

			Update [pro].[ProductGroupsProfAccess]
				Set UnLocked=case when x.UnLocked='True' then 1
						when x.Locked='True' then 0 end,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[ProductGroupsProfAccess] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserProfileID int,
						GroupID int,UnLocked varchar(5),Locked varchar(5)) x
				Where a.UserGroupID=x.UserGroupID
					and a.UserProfileID=x.UserProfileID
					and a.GroupID=x.GroupID

			Insert Into [pro].[ProductGroupsProfAccess]
				(UserGroupID,UserProfileID,GroupID,UnLocked,UpdUser)
				Select x.UserGroupID,x.UserProfileID,x.GroupID,
					UnLocked=case when x.UnLocked='True' then 1
						when x.Locked='True' then 0 end,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserProfileID int,
						GroupID int,UnLocked varchar(5),Locked varchar(5)) x
					Left Outer Join [pro].[ProductGroupsProfAccess] y On x.UserGroupID=y.UserGroupID
						and x.UserProfileID=y.UserProfileID
						and x.GroupID=y.GroupID
					Where case 
						when x.UnLocked='True' and x.Locked='False' then 1 
						when x.UnLocked='False' and x.Locked='True' then 1 
						else 0 end=1 
						and y.UserGroupID Is Null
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
	OBJECT_ID(N'[pro].[uspUpdRegsProductGroupsUserAccess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdRegsProductGroupsUserAccess]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetRegsProductGroupsUserAccess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetRegsProductGroupsUserAccess]
GO

Create Or Alter Procedure [pro].[uspGetRegsProductGroupsUserAccess] 
(
	@UserID int,@SUserID int,
	@UserLog varchar(20)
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

		Select UserName=@UserName,a.GroupID,GroupName=a.Name,
			b.UnLocked,Locked=case when b.UnLocked=0 then 1 
			when b.UnLocked=1 then 0 else null end,
			IsCustom=isnull(b.IsCustom,0)
			From [pro].[ProductGroups] a
			Left Outer Join [pro].[ProductGroupsUserAccess] b On a.GroupID=b.GroupID
				and b.UserName=@SUserName 
		Union
		Select UserName='',	a.GroupID,GroupName=a.Name,
			b.UnLocked,Locked=case when b.UnLocked=0 then 1 
			when b.UnLocked=1 then 0 else null end,
			IsCustom=0
			From [pro].[ProductGroups] a
			Left Outer Join [pro].[ProductGroupsProfAccess] b On a.GroupID=b.GroupID
				and b.UserGroupID=@UserGroupID 
				and b.UserProfileID=@UserProfileID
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

Create Or Alter Procedure [pro].[uspUpdRegsProductGroupsUserAccess]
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
			Delete a From [pro].[ProductGroupsUserAccess] a
				Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (UserName varchar(20),GroupID int) x
					On a.UserName=x.UserName
						and a.GroupID=x.GroupID
				Where a.UserName=@UserName
					and x.GroupID is null

			Update [pro].[ProductGroupsUserAccess]
				Set UnLocked=case when x.UnLocked='True' then 1
						when x.Locked='True' then 0 end,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[ProductGroupsUserAccess] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserName varchar(20),GroupID int,
						UnLocked varchar(5),Locked varchar(5)) x
				Where a.UserName=x.UserName
					and a.GroupID=x.GroupID

			Insert Into [pro].[ProductGroupsUserAccess]
				(UserName,GroupID,UnLocked,UpdUser)
				Select x.UserName,x.GroupID,
					UnLocked=case when x.UnLocked='True' then 1
						when x.Locked='True' then 0 end,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserName varchar(20),GroupID int,
						UnLocked varchar(5),Locked varchar(5)) x
					Left Outer Join [pro].[ProductGroupsUserAccess] y On x.UserName=y.UserName
						and x.GroupID=y.GroupID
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
