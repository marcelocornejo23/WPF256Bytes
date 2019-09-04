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
	Select GroupName='FORMAS DE PAGO',OrdNum=3,
		EntityID=a.PayTypeID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [acc].[PaymentTypes] a
		Left Outer Join [sal].[CustomerGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='FORMAS DE PAGO'
			and b.EntityID=a.PayTypeID
	Union
	Select GroupName='PROVINCIAS',OrdNum=4,
		EntityID=a.ProvinceID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [gen].[Provinces] a
		Left Outer Join [sal].[CustomerGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='PROVINCIAS'
			and b.EntityID=a.ProvinceID
)
GO
