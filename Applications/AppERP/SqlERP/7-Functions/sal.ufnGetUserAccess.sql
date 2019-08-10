IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnGetUserAccess]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnGetUserAccess]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnGetUserRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnGetUserRestrictions]
GO

Create Function [sal].[ufnGetUserAccess]
	(
		@UserName varchar(20)
	)
Returns Table
As
Return
(	
	Select UserName=@UserName,GroupName='TIPOS DE CLIENTES',
		EntityID=a.CustTypeID,EntityName=a.Name,
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [sal].[CustomerTypes] a
		Left Outer Join [sal].[UserAccess] b On b.GroupName='TIPOS DE CLIENTES'
			and b.UserName=@UserName and a.CustTypeID=b.EntityID
	--Union
	--Select UserName=@UserName,GroupName='GRUPOS DE CLIENTES',
	--	EntityID=a.CustGroupID,EntityName=a.Name,
	--	b.UnLocked,Locked=case when b.UnLocked=0 then 1 
	--	when b.UnLocked=1 then 0 else null end
	--	From [sal].[CustomerGroups] a
	--	Left Outer Join [sal].[UserAccess] b On b.GroupName='GRUPOS DE CLIENTES'
	--		and b.UserName=@UserName and a.CustGroupID=b.EntityID
	Union
	Select UserName=@UserName,GroupName='CLIENTES',
		EntityID=a.CustomerID,EntityName=a.Name,
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [sal].[Customers] a
		Left Outer Join [sal].[UserAccess] b On b.GroupName='CLIENTES'
			and b.UserName=@UserName and a.CustomerID=b.EntityID
		Where b.EntityID is not null
)
GO

Create Function [sal].[ufnGetUserRestrictions]
	(
		@UserLog varchar(20)
	)
Returns Table
As
Return
(	Select CustomerID From 
	(
		Select Distinct CustomerID From [sal].[Customers] Where CustTypeID In 
			(Select CustTypeID From [sal].[CustomerTypes] a
				Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='TIPOS DE CLIENTES' 
					and a.CustTypeID=b.EntityID
					and b.UnLocked=1
				Left Outer Join [sal].[UserAccess] c On c.UserName=@UserLog
					and c.GroupName='TIPOS DE CLIENTES' 
					and c.UnLocked=1
				Where b.UserName Is Null and c.UnLocked=1)
		Union
		Select CustomerID From [sal].[Customers] a
			Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='CLIENTES' 
					and a.CustomerID=b.EntityID
					and b.UnLocked=0
				Where b.UserName Is Not Null
	) z
	Where CustomerID Not In 
		(Select CustomerID From [sal].[Customers] a
			Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='CLIENTES' 
					and a.CustomerID=b.EntityID
					and b.UnLocked=1
				Where b.UserName Is Not Null)
)
GO
