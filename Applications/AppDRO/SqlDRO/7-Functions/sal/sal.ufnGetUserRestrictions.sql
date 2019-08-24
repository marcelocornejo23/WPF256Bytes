IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnGetUserCustRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnGetUserCustRestrictions]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnGetUserCTypRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnGetUserCTypRestrictions]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnGetUserSPerRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnGetUserSPerRestrictions]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnGetUserSManRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnGetUserSManRestrictions]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnGetUserAManRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnGetUserAManRestrictions]
GO

Create Function [sal].[ufnGetUserCustRestrictions]
	(
		@UserLog varchar(20)
	)
Returns Table
As
Return
(	Select CustomerID From 
	(
		Select Distinct CustomerID From [sal].[Customers] Where InvTypeID In 
			(Select InvTypeID From [sal].[InvTypes] a
				Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='TIPOS DE VENTAS' 
					and a.InvTypeID=b.EntityID
				Where b.UnLocked=0
			Union
			Select InvTypeID From [sal].[InvTypes] a
				Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='TIPOS DE VENTAS' 
					and a.InvTypeID=b.EntityID
					and b.UnLocked=1
				Left Outer Join [sal].[UserAccess] c On c.UserName=@UserLog
					and c.GroupName='TIPOS DE VENTAS' 
					and c.UnLocked=1
				Where b.UserName Is Null and c.UnLocked=1)
		Union
		Select Distinct CustomerID From [sal].[Customers] Where CustTypeID In 
			(Select CustTypeID From [sal].[CustomerTypes] a
				Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='TIPOS DE CLIENTES' 
					and a.CustTypeID=b.EntityID
				Where b.UnLocked=0
			Union
			Select CustTypeID From [sal].[CustomerTypes] a
				Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='TIPOS DE CLIENTES' 
					and a.CustTypeID=b.EntityID
					and b.UnLocked=1
				Left Outer Join [sal].[UserAccess] c On c.UserName=@UserLog
					and c.GroupName='TIPOS DE CLIENTES' 
					and c.UnLocked=1
				Where b.UserName Is Null and c.UnLocked=1)
		Union
		Select Distinct CustomerID From [sal].[Customers] Where SPersonID In 
			(Select SPersonID From [sal].[SalesPersons] a
				Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='REPRESENTANTES COMERCIALES' 
					and a.SPersonID=b.EntityID
				Where b.UnLocked=0
			Union
			Select SPersonID From [sal].[SalesPersons] a
				Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='REPRESENTANTES COMERCIALES' 
					and a.SPersonID=b.EntityID
					and b.UnLocked=1
				Left Outer Join [sal].[UserAccess] c On c.UserName=@UserLog
					and c.GroupName='REPRESENTANTES COMERCIALES' 
					and c.UnLocked=1
				Where b.UserName Is Null and c.UnLocked=1)
		Union
		Select Distinct CustomerID From [sal].[Customers] Where SPersonID In 
			(Select UserID From [sal].[SalesManagers] a
				Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='AGENTES DE VENTA' 
					and a.UserID=b.EntityID
				Where b.UnLocked=0
			Union
			Select UserID From [sal].[SalesManagers] a
				Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='AGENTES DE VENTA' 
					and a.UserID=b.EntityID
					and b.UnLocked=1
				Left Outer Join [sal].[UserAccess] c On c.UserName=@UserLog
					and c.GroupName='AGENTES DE VENTA' 
					and c.UnLocked=1
				Where b.UserName Is Null and c.UnLocked=1)
		Union
		Select Distinct CustomerID From [sal].[Customers] Where SPersonID In 
			(Select UserID From [sal].[AccountsManagers] a
				Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='AGENTES DE CUENTA' 
					and a.UserID=b.EntityID
				Where b.UnLocked=0
			Union
			Select UserID From [sal].[AccountsManagers] a
				Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='AGENTES DE CUENTA' 
					and a.UserID=b.EntityID
					and b.UnLocked=1
				Left Outer Join [sal].[UserAccess] c On c.UserName=@UserLog
					and c.GroupName='AGENTES DE CUENTA' 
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

Create Function [sal].[ufnGetUserCTypRestrictions]
	(
		@UserLog varchar(20)
	)
Returns Table
As
Return
(	Select CustTypeID From 
	(
		(Select CustTypeID From [sal].[CustomerTypes] a
			Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
				and b.GroupName='TIPOS DE CLIENTES' 
				and a.CustTypeID=b.EntityID
			Where b.UnLocked=0
		Union
		Select CustTypeID From [sal].[CustomerTypes] a
			Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
				and b.GroupName='TIPOS DE CLIENTES' 
				and a.CustTypeID=b.EntityID
				and b.UnLocked=1
			Left Outer Join [sal].[UserAccess] c On c.UserName=@UserLog
				and c.GroupName='TIPOS DE CLIENTES' 
				and c.UnLocked=1
			Where b.UserName Is Null and c.UnLocked=1)
	) z
)
GO

Create Function [sal].[ufnGetUserSPerRestrictions]
	(
		@UserLog varchar(20)
	)
Returns Table
As
Return
(	Select SPersonID From 
	(
		(Select SPersonID From [sal].[SalesPersons] a
			Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
				and b.GroupName='REPRESENTANTES COMERCIALES' 
				and a.SPersonID=b.EntityID
			Where b.UnLocked=0
		Union
		Select SPersonID From [sal].[SalesPersons] a
			Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
				and b.GroupName='REPRESENTANTES COMERCIALES' 
				and a.SPersonID=b.EntityID
				and b.UnLocked=1
			Left Outer Join [sal].[UserAccess] c On c.UserName=@UserLog
				and c.GroupName='REPRESENTANTES COMERCIALES' 
				and c.UnLocked=1
			Where b.UserName Is Null and c.UnLocked=1)
	) z
)
GO

Create Function [sal].[ufnGetUserSManRestrictions]
	(
		@UserLog varchar(20)
	)
Returns Table
As
Return
(	Select UserID From 
	(
		(Select UserID From [sal].[SalesManagers] a
			Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
				and b.GroupName='AGENTES DE VENTA' 
				and a.UserID=b.EntityID
			Where b.UnLocked=0
		Union
		Select UserID From [sal].[SalesManagers] a
			Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
				and b.GroupName='AGENTES DE VENTA' 
				and a.UserID=b.EntityID
				and b.UnLocked=1
			Left Outer Join [sal].[UserAccess] c On c.UserName=@UserLog
				and c.GroupName='AGENTES DE VENTA' 
				and c.UnLocked=1
			Where b.UserName Is Null and c.UnLocked=1)
	) z
)
GO

Create Function [sal].[ufnGetUserAManRestrictions]
	(
		@UserLog varchar(20)
	)
Returns Table
As
Return
(	Select UserID From 
	(
		(Select UserID From [sal].[AccountsManagers] a
			Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
				and b.GroupName='AGENTES DE CUENTA' 
				and a.UserID=b.EntityID
			Where b.UnLocked=0
		Union
		Select UserID From [sal].[AccountsManagers] a
			Left Outer Join [sal].[UserAccess] b On b.UserName=@UserLog
				and b.GroupName='AGENTES DE CUENTA' 
				and a.UserID=b.EntityID
				and b.UnLocked=1
			Left Outer Join [sal].[UserAccess] c On c.UserName=@UserLog
				and c.GroupName='AGENTES DE CUENTA' 
				and c.UnLocked=1
			Where b.UserName Is Null and c.UnLocked=1)
	) z
)
GO
