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
	Select a.UserID,a.KeyGesture,[WriteText]
		From [dbo].[KeyBindings] a
		Where a.UserID=@UserID
	Union
	Select b.UserID,b.KeyGesture,b.[WriteText]
		From [dbo].[KeyBindings] b
		Left Outer Join [dbo].[KeyBindings] c On c.UserID=@UserID and b.KeyGesture=c.KeyGesture
		Where b.UserID in (Select UserID From [dbo].[Users] Where UserGroupID=(Select UserGroupID From [dbo].[Users] Where UserID=@UserID) and UserID<>@UserID)
			and c.KeyGesture is null
)
GO
