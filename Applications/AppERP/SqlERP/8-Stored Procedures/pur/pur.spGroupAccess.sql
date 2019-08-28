IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdRegsGroupAccess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdRegsGroupAccess]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetRegsGroupAccess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetRegsGroupAccess]
GO

Create Procedure [pur].[uspGetRegsGroupAccess] 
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
		Select UserGroupID=@SUserGroupID,UserProfileID=@UserProfileID,
			GroupName,EntityID,EntityName,UnLocked,Locked
			From [pur].[ufnGetGroupAccess](@SUserGroupID,@SUserProfileID)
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

Create Procedure [pur].[uspUpdRegsGroupAccess]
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
			Delete a From [pur].[GroupAccess] a
				Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserProfileID int,
						GroupName varchar(30),EntityID int) x
					On a.UserGroupid=x.UserGroupID
						and a.UserProfileID=x.UserProfileID
						and a.GroupName=x.GroupName
						and a.EntityID=x.EntityID
				Where a.UserGroupID=@UserProfileID
					and a.UserProfileID=@UserProfileID
					and x.EntityID is null

			Update [pur].[GroupAccess]
				Set UnLocked=case when x.UnLocked='True' then 1
						when x.Locked='True' then 0 end,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[GroupAccess] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserProfileID int,GroupName varchar(30),
						EntityID int,UnLocked varchar(5),Locked varchar(5)) x
				Where a.UserGroupID=x.UserGroupID
					and a.UserProfileID=x.UserProfileID
					and a.GroupName=x.GroupName
					and a.EntityID=x.EntityID

			Insert Into [pur].[GroupAccess]
				(UserGroupID,UserProfileID,GroupName,EntityID,UnLocked,UpdUser)
				Select x.UserGroupID,x.UserProfileID,x.GroupName,x.EntityID,
					UnLocked=case when x.UnLocked='True' then 1
						when x.Locked='True' then 0 end,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserProfileID int,GroupName varchar(30),
						EntityID int,UnLocked varchar(5),Locked varchar(5)) x
					Left Outer Join [pur].[GroupAccess] y On x.UserGroupID=y.UserGroupID
						and x.UserProfileID=y.UserProfileID
						and x.GroupName=y.GroupName
						and x.EntityID=y.EntityID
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


