IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnGetGroupAccess]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnGetGroupAccess]
GO

Create Function [sal].[ufnGetGroupAccess]
	(
		@UserGroupID int,@UserProfileID int
	)
Returns Table
As
Return
(	
	Select UserGroupID=@UserGroupID,UserProfileID=@UserProfileID,
		GroupName='TIPOS DE CLIENTES',
		EntityID=a.CustTypeID,EntityName=a.Name,
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [sal].[CustomerTypes] a
		Left Outer Join [sal].[GroupAccess] b On b.GroupName='TIPOS DE CLIENTES'
			and b.UserGroupID=@UserGroupID 
			and b.UserProfileID=@UserProfileID
			and a.CustTypeID=b.EntityID
	Union
	Select UserGroupID=@UserGroupID,UserProfileID=@UserProfileID,
		GroupName='CLIENTES',
		EntityID=a.CustomerID,EntityName=a.Name,
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [sal].[Customers] a
		Left Outer Join [sal].[GroupAccess] b On b.GroupName='CLIENTES'
			and b.UserGroupID=@UserGroupID 
			and b.UserProfileID=@UserProfileID
			and a.CustomerID=b.EntityID
		Where b.EntityID is not null
)
GO
