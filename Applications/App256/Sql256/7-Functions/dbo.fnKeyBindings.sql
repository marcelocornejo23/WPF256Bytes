IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[dbo].[ufnKeyBindings]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[ufnKeyBindings]
GO

Create Function [dbo].[ufnKeyBindings]
	(
		@UserID int
	)
Returns Table
As
Return
(	
	Select UserGroupID,UserID,KeyGesture,[WriteText]
		From [dbo].[KeyBindings]
		Where UserID=@UserID
	Union
	Select UserGroupID,UserID,KeyGesture,[WriteText]
		From [dbo].[KeyBindings]
		Where UserID=0 and UserGroupID=(Select UserGroupID From [dbo].[Users] Where UserID=@UserID)
			and KeyGesture Not In (Select KeyGesture From [dbo].[KeyBindings] Where UserID=@UserID)
	Union
	Select UserGroupID,UserID,KeyGesture,[WriteText]
		From [dbo].[KeyBindings]
		Where UserID=0 and UserGroupID=0
			and KeyGesture Not In (Select KeyGesture From [dbo].[KeyBindings] Where UserID=@UserID)
			and KeyGesture Not In (Select KeyGesture From [dbo].[KeyBindings]	Where UserID=0 
				and UserGroupID=(Select UserGroupID From [dbo].[Users] Where UserID=@UserID)
				and KeyGesture Not In (Select KeyGesture From [dbo].[KeyBindings] Where UserID=@UserID))
)
GO
