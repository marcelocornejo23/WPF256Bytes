IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[dbo].[ufnMenuUsers]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [dbo].[ufnMenuUsers]
GO

Create Function [dbo].[ufnMenuUsers]
	(
		@UserID int
	)
Returns Table
As
Return
(	
	Select UserGroupID,UserID,MenuID,IsOpen,OrdNum
		From [dbo].[MenuUsers]
		Where UserID=@UserID
	Union
	Select UserGroupID,UserID,MenuID,IsOpen,OrdNum
		From [dbo].[MenuUsers]
		Where UserID=0 and UserGroupID=(Select UserGroupID From [dbo].[Users] Where UserID=@UserID)
			and MenuID Not In (Select MenuID From [dbo].[MenuUsers] Where UserID=@UserID)
	Union
	Select UserGroupID,UserID,MenuID,IsOpen,OrdNum
		From [dbo].[MenuUsers]
		Where UserID=0 and UserGroupID=0
			and MenuID Not In (Select MenuID From [dbo].[MenuUsers] Where UserID=@UserID)
			and MenuID Not In (Select MenuID From [dbo].[MenuUsers]	Where UserID=0 
				and UserGroupID=(Select UserGroupID From [dbo].[Users] Where UserID=@UserID)
				and MenuID Not In (Select MenuID From [dbo].[MenuUsers] Where UserID=@UserID))
)
GO
