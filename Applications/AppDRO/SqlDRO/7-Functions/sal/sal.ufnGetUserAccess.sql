IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnGetUserAccess]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnGetUserAccess]
GO

Create Function [sal].[ufnGetUserAccess]
	(
		@UserName varchar(20)
	)
Returns Table
As
Return
(	
	Select UserName=@UserName,GroupName='TIPOS DE VENTAS',
		EntityID=a.InvTypeID,EntityName=a.Name,IsCustom=isnull(b.IsCustom,0),
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [sal].[InvTypes] a
		Left Outer Join [sal].[UserAccess] b On b.GroupName='TIPOS DE VENTAS'
			and b.UserName=@UserName and a.InvTypeID=b.EntityID
	Union
	Select UserName=@UserName,GroupName='TIPOS DE CLIENTES',
		EntityID=a.CustTypeID,EntityName=a.Name,IsCustom=isnull(b.IsCustom,0),
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [sal].[CustomerTypes] a
		Left Outer Join [sal].[UserAccess] b On b.GroupName='TIPOS DE CLIENTES'
			and b.UserName=@UserName and a.CustTypeID=b.EntityID
	Union
	Select UserName=@UserName,GroupName='REPRESENTANTES COMERCIALES',
		EntityID=a.SPersonID,EntityName=a.Name,IsCustom=isnull(b.IsCustom,0),
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [sal].[SalesPersons] a
		Left Outer Join [sal].[UserAccess] b On b.GroupName='REPRESENTANTES COMERCIALES'
			and b.UserName=@UserName and a.SPersonID=b.EntityID
	Union
	Select UserName=@UserName,GroupName='AGENTES DE VENTA',
		EntityID=a.UserID,EntityName=C.UserName,IsCustom=isnull(b.IsCustom,0),
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [sal].[SalesManagers] a
		Left Outer Join [sal].[UserAccess] b On b.GroupName='AGENTES DE VENTA'
			and b.UserName=@UserName and a.UserID=b.EntityID
		Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
	Union
	Select UserName=@UserName,GroupName='AGENTES DE CUENTA',
		EntityID=a.UserID,EntityName=c.UserName,IsCustom=isnull(b.IsCustom,0),
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [sal].[AccountsManagers] a
		Left Outer Join [sal].[UserAccess] b On b.GroupName='AGENTES DE CUENTA'
			and b.UserName=@UserName and a.UserID=b.EntityID
		Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
	Union
	Select UserName=@UserName,GroupName='CLIENTES',
		EntityID=a.CustomerID,EntityName=a.Name,IsCustom=isnull(b.IsCustom,0),
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [sal].[Customers] a
		Left Outer Join [sal].[UserAccess] b On b.GroupName='CLIENTES'
			and b.UserName=@UserName and a.CustomerID=b.EntityID
		Where b.EntityID is not null
)
GO
