IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[dbo].[ufnGetCustomUserAccess]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[ufnGetCustomUserAccess]
GO
Create Function [dbo].[ufnGetCustomUserAccess]
(
	@UserID int,@FilterID int
)
Returns TinyInt
As
Begin
	Declare @UserName varchar(20),@UserGroupID int,@UserProfileID int
	Select @UserName=UserName,
		@UserGroupID=UserGroupID,@UserProfileID=UserProfileID
		From [dbo].[Users] Where UserID=@UserID
	Declare @RetVal tinyint=0
	If @FilterID=0
		Return @RetVal
	If @FilterID=1
		Begin
			Set @RetVal=(Select case when count(username)>0 then 1 else 0 end 
				From [sal].[UserAccess] where username=@UserName)
			If (Select Count(*) From [sal].[UserAccess] Where UserName=@UserName and IsCustom=1)>0
				Set @RetVal=2
			Else
				If (Select Count(*) From [sal].[UserAccess] Where UserName=@UserName)<>
					(Select Count(*) From [sal].[GroupAccess]
						Where UserGroupID=@UserGroupID 
							and UserProfileID=@UserProfileID)
				Set @RetVal=2
		End
	If @FilterID=2
		Begin
			Set @RetVal=(Select case when count(username)>0 then 1 else 0 end 
				From [pur].[UserAccess] where username=@UserName)
			If (Select Count(*) From [pur].[UserAccess] Where UserName=@UserName and IsCustom=1)>0
				Set @RetVal=2
			Else
				If (Select Count(*) From [pur].[UserAccess] Where UserName=@UserName)<>
					(Select Count(*) From [pur].[GroupAccess]
						Where UserGroupID=@UserGroupID 
							and UserProfileID=@UserProfileID)
				Set @RetVal=2
		End
	If @FilterID=3
		Begin
			Set @RetVal=(Select case when count(username)>0 then 1 else 0 end 
				From [fin].[UserAccess] where username=@UserName)
			If (Select Count(*) From [fin].[UserAccess] Where UserName=@UserName and IsCustom=1)>0
				Set @RetVal=2
			Else
				If (Select Count(*) From [fin].[UserAccess] Where UserName=@UserName)<>
					(Select Count(*) From [fin].[GroupAccess]
						Where UserGroupID=@UserGroupID 
							and UserProfileID=@UserProfileID)
				Set @RetVal=2
		End
	Return @RetVal
End
GO


IF EXISTS(SELECT 1 from sys.views where name='vUsersAccessFilters' and type='v')
	DROP VIEW [dbo].[vUsersAccessFilters]
GO

Create View [dbo].[vUsersAccessFilters]
As
	Select a.UserID,AccessFilterID=1,IsFilter=[dbo].[ufnGetCustomUserAccess](a.UserID,1)
	From [dbo].[Users] a
	Union
	Select a.UserID,AccessFilterID=2,IsFilter=[dbo].[ufnGetCustomUserAccess](a.UserID,2)
	From [dbo].[Users] a
	Union
	Select a.UserID,AccessFilterID=3,IsFilter=[dbo].[ufnGetCustomUserAccess](a.UserID,3)
	From [dbo].[Users] a
GO
