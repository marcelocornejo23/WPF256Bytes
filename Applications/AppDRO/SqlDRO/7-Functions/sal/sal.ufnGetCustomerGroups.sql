IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[sal].[ufnGetCustomerGroups]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnGetCustomerGroups]
GO

Create Function [sal].[ufnGetCustomerGroups]
(
	@GroupID int
)
Returns Table
As
Return
(	
	Select a.CustomerID From [sal].[Customers] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Left Outer Join [sal].[CustomerGroupsDetail] z On z.GroupID=@GroupID
			and ((z.GroupName='CLIENTES' and a.CustomerID=z.EntityID) or  
				(z.GroupName='FORMAS DE PAGO' and a.PayTypeID=z.EntityID) or 
				(z.GroupName='TIPOS DE CLIENTES' and a.CustTypeID=z.EntityID) or 
				(z.GroupName='TIPOS DE VENTAS' and a.InvTypeID=z.EntityID) or 
				(z.GroupName='REPRESENTANTES COMERCIALES' and a.SPersonID=z.EntityID) or 
				(z.GroupName='AGENTES DE VENTA' and a.SManagerID=z.EntityID) or 
				(z.GroupName='AGENTES DE CUENTA' and a.AManagerID=z.EntityID) or 
				(z.GroupName='LOCALIDADES' and a.CityID=z.EntityID) or
				(z.GroupName='PROVINCIAS' and b.ProvinceID=z.EntityID))
			and z.Include=1
		Where (z.Include Is Not Null OR (Select Count(EntityID) From [sal].[CustomerGroupsDetail] Where GroupID=@GroupID and Include=1)=0)
			and a.CustomerID Not In 
			(Select a.CustomerID From [sal].[Customers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Left Outer Join [sal].[CustomerGroupsDetail] z On z.GroupID=@GroupID
					and ((z.GroupName='CLIENTES' and a.CustomerID=z.EntityID) or  
						(z.GroupName='FORMAS DE PAGO' and a.PayTypeID=z.EntityID) or 
						(z.GroupName='TIPOS DE CLIENTES' and a.CustTypeID=z.EntityID) or 
						(z.GroupName='TIPOS DE VENTAS' and a.InvTypeID=z.EntityID) or 
						(z.GroupName='REPRESENTANTES COMERCIALES' and a.SPersonID=z.EntityID) or 
						(z.GroupName='AGENTES DE VENTA' and a.SManagerID=z.EntityID) or 
						(z.GroupName='AGENTES DE CUENTA' and a.AManagerID=z.EntityID) or 
						(z.GroupName='LOCALIDADES' and a.CityID=z.EntityID) or
						(z.GroupName='PROVINCIAS' and b.ProvinceID=z.EntityID))
					and z.Include=0
				Where z.Include Is Not Null
			Union
			Select a.CustomerID From [sal].[Customers] a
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
			Select a.CustomerID From [sal].[Customers] a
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
			Select a.CustomerID From [sal].[Customers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Left Outer Join [sal].[CustomerGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='PROVINCIAS' and b.ProvinceID=z.EntityID and z.Include=1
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
	object_id(N'[sal].[ufnGetCustomerGroupsDetail]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [sal].[ufnGetCustomerGroupsDetail]
GO

Create Function [sal].[ufnGetCustomerGroupsDetail]
(
	@GroupID int
)
Returns Table
As
Return
(
	Select GroupName='CLIENTES',OrdNum=0,
		EntityID=a.CustomerID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [sal].[Customers] a
		Left Outer Join [sal].[CustomerGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='CLIENTES'
			and b.EntityID=a.CustomerID
		Where b.EntityID is not null
	Union
	Select GroupName='LOCALIDADES',OrdNum=0,
		EntityID=a.CityID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [gen].[Cities] a
		Left Outer Join [sal].[CustomerGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='LOCALIDADES'
			and b.EntityID=a.CityID
		Where b.EntityID is not null
	Union
	Select GroupName='TIPOS DE VENTAS',OrdNum=1,
		EntityID=a.InvTypeID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [sal].[InvTypes] a
		Left Outer Join [sal].[CustomerGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='TIPOS DE VENTAS'
			and b.EntityID=a.InvTypeID
	Union
	Select GroupName='TIPOS DE CLIENTES',OrdNum=2,
		EntityID=a.CustTypeID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [sal].[CustomerTypes] a
		Left Outer Join [sal].[CustomerGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='TIPOS DE CLIENTES'
			and b.EntityID=a.CustTypeID
	Union
	Select GroupName='REPRESENTANTES COMERCIALES',OrdNum=3,
		EntityID=a.SPersonID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [sal].[SalesPersons] a
		Left Outer Join [sal].[CustomerGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='REPRESENTANTES COMERCIALES'
			and b.EntityID=a.SPersonID
	Union
	Select GroupName='AGENTES DE VENTA',OrdNum=3,
		EntityID=a.UserID,EntityName=c.UserName,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [sal].[SalesManagers] a
		Left Outer Join [sal].[CustomerGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='AGENTES DE VENTA'
			and b.EntityID=a.UserID
		Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
	Union
	Select GroupName='AGENTES DE CUENTA',OrdNum=3,
		EntityID=a.UserID,EntityName=c.UserName,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [sal].[AccountsManagers] a
		Left Outer Join [sal].[CustomerGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='AGENTES DE CUENTA'
			and b.EntityID=a.UserID
		Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
	Union
	Select GroupName='FORMAS DE PAGO',OrdNum=6,
		EntityID=a.PayTypeID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [acc].[PaymentTypes] a
		Left Outer Join [sal].[CustomerGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='FORMAS DE PAGO'
			and b.EntityID=a.PayTypeID
	Union
	Select GroupName='PROVINCIAS',OrdNum=7,
		EntityID=a.ProvinceID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [gen].[Provinces] a
		Left Outer Join [sal].[CustomerGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='PROVINCIAS'
			and b.EntityID=a.ProvinceID
)
GO
