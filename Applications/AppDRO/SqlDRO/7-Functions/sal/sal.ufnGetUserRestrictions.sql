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

Create Function [sal].[ufnGetCustomerGroups]
(
	@GroupID int
)
Returns Table
As
Return
(	
	Select a.CustomerID From [sal].[vCustomersBase] a
		Left Outer Join [sal].[CustomerGroupsDetail] z On z.GroupID=@GroupID
			and ((z.GroupName='CLIENTES' and a.CustomerID=z.EntityID) or  
				(z.GroupName='FORMAS DE PAGO' and a.PayTypeID=z.EntityID) or 
				(z.GroupName='TIPOS DE CLIENTES' and a.CustTypeID=z.EntityID) or 
				(z.GroupName='TIPOS DE VENTAS' and a.InvTypeID=z.EntityID) or 
				(z.GroupName='REPRESENTANTES COMERCIALES' and a.SPersonID=z.EntityID) or 
				(z.GroupName='AGENTES DE VENTA' and a.SManagerID=z.EntityID) or 
				(z.GroupName='AGENTES DE CUENTA' and a.AManagerID=z.EntityID) or 
				(z.GroupName='LOCALIDADES' and a.CityID=z.EntityID) or
				(z.GroupName='PROVINCIAS' and a.ProvinceID=z.EntityID))
			and z.Include=1
		Where (z.Include Is Not Null OR (Select Count(EntityID) From [sal].[CustomerGroupsDetail] Where GroupID=@GroupID and Include=1)=0)
			and a.CustomerID Not In 
			(Select a.CustomerID From [sal].[vCustomersBase] a
				Left Outer Join [sal].[CustomerGroupsDetail] z On z.GroupID=@GroupID
					and ((z.GroupName='CLIENTES' and a.CustomerID=z.EntityID) or  
						(z.GroupName='FORMAS DE PAGO' and a.PayTypeID=z.EntityID) or 
						(z.GroupName='TIPOS DE CLIENTES' and a.CustTypeID=z.EntityID) or 
						(z.GroupName='TIPOS DE VENTAS' and a.InvTypeID=z.EntityID) or 
						(z.GroupName='REPRESENTANTES COMERCIALES' and a.SPersonID=z.EntityID) or 
						(z.GroupName='AGENTES DE VENTA' and a.SManagerID=z.EntityID) or 
						(z.GroupName='AGENTES DE CUENTA' and a.AManagerID=z.EntityID) or 
						(z.GroupName='LOCALIDADES' and a.CityID=z.EntityID) or
						(z.GroupName='PROVINCIAS' and a.ProvinceID=z.EntityID))
					and z.Include=0
				Where z.Include Is Not Null
			Union
			Select a.CustomerID From [sal].[vCustomersBase] a
				Left Outer Join [sal].[CustomerGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='FORMAS DE PAGOS' and a.PayTypeID=z.EntityID and z.Include=1
				Where z.Include Is Null
					and (Select Count(EntityID) From [sal].[CustomerGroupsDetail] Where GroupID=@GroupID and GroupName='FORMAS DE PAGOS' and Include=1)>0
			Union
			Select a.CustomerID From [sal].[Customers] a
				Left Outer Join [sal].[CustomerGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='TIPOS DE CLIENTES' and a.CustTypeID=z.EntityID and z.Include=1
				Where z.Include Is Null
					and (Select Count(EntityID) From [sal].[CustomerGroupsDetail] Where GroupID=@GroupID and GroupName='TIPOS DE CLIENTES' and Include=1)>0
			Union 
			Select a.CustomerID From [sal].[Customers] a
				Left Outer Join [sal].[CustomerGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='TIPOS DE VENTAS' and a.InvTypeID=z.EntityID and z.Include=1
				Where z.Include Is Null
					and (Select Count(EntityID) From [sal].[CustomerGroupsDetail] Where GroupID=@GroupID and GroupName='TIPOS DE VENTAS' and Include=1)>0
			Union
			Select a.CustomerID From [sal].[vCustomersBase] a
				Left Outer Join [sal].[CustomerGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='REPRESENTANTES COMERCIALES' and a.SPersonID=z.EntityID and z.Include=1
				Where z.Include Is Null
					and (Select Count(EntityID) From [sal].[CustomerGroupsDetail] Where GroupID=@GroupID and GroupName='REPRESENTANTES COMERCIALES' and Include=1)>0
			Union
			Select a.CustomerID From [sal].[Customers] a
				Left Outer Join [sal].[CustomerGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='AGENTES DE VENTA' and a.SManagerID=z.EntityID and z.Include=1
				Where z.Include Is Null
					and (Select Count(EntityID) From [sal].[CustomerGroupsDetail] Where GroupID=@GroupID and GroupName='AGENTES DE VENTA' and Include=1)>0
			Union
			Select a.CustomerID From [sal].[Customers] a
				Left Outer Join [sal].[CustomerGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='AGENTES DE CUENTA' and a.AManagerID=z.EntityID and z.Include=1
				Where z.Include Is Null
					and (Select Count(EntityID) From [sal].[CustomerGroupsDetail] Where GroupID=@GroupID and GroupName='AGENTES DE CUENTA' and Include=1)>0
			Union
			Select a.CustomerID From [sal].[Customers] a
				Left Outer Join [sal].[CustomerGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='LOCALIDADES' and a.CityID=z.EntityID and z.Include=1
				Where z.Include Is Null
					and (Select Count(EntityID) From [sal].[CustomerGroupsDetail] Where GroupID=@GroupID and GroupName='LOCALIDADES' and Include=1)>0
			Union
			Select a.CustomerID From [sal].[vCustomersBase] a
				Left Outer Join [sal].[CustomerGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='PROVINCIAS' and a.ProvinceID=z.EntityID and z.Include=1
				Where z.Include Is Null
					and (Select Count(EntityID) From [sal].[CustomerGroupsDetail] Where GroupID=@GroupID and GroupName='PROVINCIAS' and Include=1)>0
			Group By a.CustomerID
					)
	Group By a.CustomerID
	Union
	Select EntityID	From [sal].[CustomerGroupsDetail] 
		Where GroupName='CLIENTES' and GroupID=@GroupID	and Include=1
)
GO

IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnGetUserCustRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnGetUserCustRestrictions]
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
		Select Distinct CustomerID From [sal].[vCustomersBase] Where SPersonID In 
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
		Select Distinct CustomerID From [sal].[Customers] Where SManagerID In 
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
		Select Distinct CustomerID From [sal].[Customers] Where AManagerID In 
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
