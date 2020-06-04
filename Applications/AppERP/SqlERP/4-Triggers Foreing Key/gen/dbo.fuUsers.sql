IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fuUsersRestrictions]'))
	Drop Trigger [dbo].[fuUsersRestrictions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fiUsersRestrictions]'))
	Drop Trigger [dbo].[fiUsersRestrictions]
GO

Create Trigger [dbo].[fiUsersRestrictions] On [dbo].[Users] For Insert As
Begin
	Set NoCount On
	Begin Try
		Insert Into [sal].[UserAccess]
			(UserName,GroupName,EntityID,IsCustom)
			Select i.UserName,b.GroupName,b.EntityID,0
				From Inserted i
				Left Outer Join [sal].[GroupAccess] b On b.UserGroupID=i.UserGroupID
					and b.UserProfileID=i.UserProfileID	
				Where b.GroupName is not null
		Insert Into [pur].[UserAccess]
			(UserName,GroupName,EntityID,IsCustom)
			Select i.UserName,b.GroupName,b.EntityID,0
				From Inserted i
				Left Outer Join [pur].[GroupAccess] b On b.UserGroupID=i.UserGroupID
					and b.UserProfileID=i.UserProfileID	
			Where b.GroupName is not null
		Insert Into [fin].[UserAccess]
			(UserName,GroupName,EntityID,IsCustom)
			Select i.UserName,b.GroupName,b.EntityID,0
				From Inserted i
				Left Outer Join [fin].[GroupAccess] b On b.UserGroupID=i.UserGroupID
					and b.UserProfileID=i.UserProfileID	
				Where b.GroupName is not null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

Create Trigger [dbo].[fuUsersRestrictions] On [dbo].[Users] For Update As
Begin
	Set NoCount On
	Begin Try
		If Update(UserName)			
			Begin
				Update [sal].[UserAccess]
					Set UserName=z.UserName
					From [sal].[UserAccess] y,
					(Select i.UserName,UserOld=d.UserName From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Where i.UserName<>d.UserName) z
					Where y.UserName=z.UserOld
				Update [pur].[UserAccess]
					Set UserName=z.UserName
					From [pur].[UserAccess] y,
					(Select i.UserName,UserOld=d.UserName From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Where i.UserName<>d.UserName) z
					Where y.UserName=z.UserOld
				Update [fin].[UserAccess]
					Set UserName=z.UserName
					From [fin].[UserAccess] y,
					(Select i.UserName,UserOld=d.UserName From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Where i.UserName<>d.UserName) z
					Where y.UserName=z.UserOld
			End
		If Update(UserGroupID) or Update(UserProfileID)
			Begin
				Delete From [sal].[UserAccess] 
					Where UserName In (Select i.UserName
						From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Where i.UserGroupID<>d.UserGroupID or 
							i.UserProfileID<>d.UserProfileID)
				Insert Into [sal].[UserAccess]
					(UserName,GroupName,EntityID,IsCustom)
					Select i.UserName,b.GroupName,b.EntityID,0
						From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Left Outer Join [sal].[GroupAccess] b On b.UserGroupID=i.UserGroupID
							and b.UserProfileID=i.UserProfileID	
						Where b.GroupName is not null and
							(i.UserGroupID<>d.UserGroupID or 
							i.UserProfileID<>d.UserProfileID)
				Delete From [pur].[UserAccess] 
					Where UserName In (Select i.UserName
						From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Where i.UserGroupID<>d.UserGroupID or 
							i.UserProfileID<>d.UserProfileID)
				Insert Into [pur].[UserAccess]
					(UserName,GroupName,EntityID,IsCustom)
					Select i.UserName,b.GroupName,b.EntityID,0
						From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Left Outer Join [pur].[GroupAccess] b On b.UserGroupID=i.UserGroupID
							and b.UserProfileID=i.UserProfileID	
						Where b.GroupName is not null and
							(i.UserGroupID<>d.UserGroupID or 
							i.UserProfileID<>d.UserProfileID)
				Delete From [fin].[UserAccess] 
					Where UserName In (Select i.UserName
						From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Where i.UserGroupID<>d.UserGroupID or 
							i.UserProfileID<>d.UserProfileID)
				Insert Into [fin].[UserAccess]
					(UserName,GroupName,EntityID,IsCustom)
					Select i.UserName,b.GroupName,b.EntityID,0
						From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Left Outer Join [fin].[GroupAccess] b On b.UserGroupID=i.UserGroupID
							and b.UserProfileID=i.UserProfileID	
						Where b.GroupName is not null and
							(i.UserGroupID<>d.UserGroupID or 
							i.UserProfileID<>d.UserProfileID)
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO
