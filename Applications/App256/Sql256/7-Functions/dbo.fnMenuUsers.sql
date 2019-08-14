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
	Select UserID,MenuID,IsOpen,OrdNum
		From [dbo].[MenuUsers]
		Where UserID=@UserID
)
GO
