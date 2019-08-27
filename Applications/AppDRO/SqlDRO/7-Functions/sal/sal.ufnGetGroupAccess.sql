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
		GroupName='TIPOS DE VENTAS',
		EntityID=a.InvTypeID,EntityName=a.Name,
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [sal].[InvTypes] a
		Left Outer Join [sal].[GroupAccess] b On b.GroupName='TIPOS DE VENTAS'
			and b.UserGroupID=@UserGroupID 
			and b.UserProfileID=@UserProfileID
			and a.InvTypeID=b.EntityID
	Union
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
		GroupName='REPRESENTANTES COMERCIALES',
		EntityID=a.SPersonID,EntityName=a.Name,
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [sal].[SalesPersons] a
		Left Outer Join [sal].[GroupAccess] b On b.GroupName='REPRESENTANTES COMERCIALES'
			and b.UserGroupID=@UserGroupID 
			and b.UserProfileID=@UserProfileID
			and a.SPersonID=b.EntityID
	Union
	Select UserGroupID=@UserGroupID,UserProfileID=@UserProfileID,
		GroupName='AGENTES DE VENTA',
		EntityID=a.UserID,EntityName=C.UserName,
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [sal].[SalesManagers] a
		Left Outer Join [sal].[GroupAccess] b On b.GroupName='AGENTES DE VENTA'
			and b.UserGroupID=@UserGroupID 
			and b.UserProfileID=@UserProfileID
			and a.UserID=b.EntityID
		Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
	Union
	Select UserGroupID=@UserGroupID,UserProfileID=@UserProfileID,
		GroupName='AGENTES DE CUENTA',
		EntityID=a.UserID,EntityName=c.UserName,
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [sal].[AccountsManagers] a
		Left Outer Join [sal].[GroupAccess] b On b.GroupName='AGENTES DE CUENTA'
			and b.UserGroupID=@UserGroupID 
			and b.UserProfileID=@UserProfileID
			and a.UserID=b.EntityID
		Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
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
