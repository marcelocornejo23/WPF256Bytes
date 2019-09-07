IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnGetSupplierGroups]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnGetSupplierGroups]
GO

Create Function [pur].[ufnGetSupplierGroups]
(
	@GroupID int
)
Returns Table
As
Return
(	
	Select a.SupplierID From [pur].[Suppliers] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Left Outer Join [pur].[SupplierGroupsDetail] z On z.GroupID=@GroupID
			and ((z.GroupName='PROVEEDORES' and a.SupplierID=z.EntityID) or  
				(z.GroupName='FORMAS DE PAGO' and a.PayTypeID=z.EntityID) or 
				(z.GroupName='TIPOS DE PROVEEDORES' and a.SuppTypeID=z.EntityID) or 
				(z.GroupName='LOCALIDADES' and a.CityID=z.EntityID) or
				(z.GroupName='PROVINCIAS' and b.ProvinceID=z.EntityID))
			and z.Include=1
		Where (z.Include Is Not Null OR (Select Count(EntityID) From [pur].[SupplierGroupsDetail] Where GroupID=@GroupID and Include=1)=0)
			and a.SupplierID Not In (Select a.SupplierID From [pur].[Suppliers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Left Outer Join [pur].[SupplierGroupsDetail] z On z.GroupID=@GroupID
					and ((z.GroupName='PROVEEDORES' and a.SupplierID=z.EntityID) or  
						(z.GroupName='FORMAS DE PAGO' and a.PayTypeID=z.EntityID) or 
						(z.GroupName='TIPOS DE PROVEEDORES' and a.SuppTypeID=z.EntityID) or 
						(z.GroupName='LOCALIDADES' and a.CityID=z.EntityID) or
						(z.GroupName='PROVINCIAS' and b.ProvinceID=z.EntityID))
					and z.Include=0
				Where z.Include Is Not Null)
			and a.SupplierID Not In (Select a.SupplierID From [pur].[Suppliers] a
				Left Outer Join [pur].[SupplierGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='FORMAS DE PAGOS' and a.PayTypeID=z.EntityID and z.Include=1
				Where z.Include Is Null
				and (Select Count(EntityID) From [pur].[SupplierGroupsDetail] Where GroupID=@GroupID and GroupName='FORMAS DE PAGOS' and Include=1)>0)
			and a.SupplierID Not In (Select a.SupplierID From [pur].[Suppliers] a
				Left Outer Join [pur].[SupplierGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='TIPOS DE PROVEEDORES' and a.SuppTypeID=z.EntityID and z.Include=1
				Where z.Include Is Null
				and (Select Count(EntityID) From [pur].[SupplierGroupsDetail] Where GroupID=@GroupID and GroupName='TIPOS DE PROVEEDORES' and Include=1)>0)
			and a.SupplierID Not In (Select a.SupplierID From [pur].[Suppliers] a
				Left Outer Join [pur].[SupplierGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='LOCALIDADES' and a.CityID=z.EntityID and z.Include=1
				Where z.Include Is Null
				and (Select Count(EntityID) From [pur].[SupplierGroupsDetail] Where GroupID=@GroupID and GroupName='LOCALIDADES' and Include=1)>0)
			and a.SupplierID Not In (Select a.SupplierID From [pur].[Suppliers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Left Outer Join [pur].[SupplierGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='PROVINCIAS' and b.ProvinceID=z.EntityID and z.Include=1
				Where z.Include Is Null
				and (Select Count(EntityID) From [pur].[SupplierGroupsDetail] Where GroupID=@GroupID and GroupName='PROVINCIAS' and Include=1)>0)
	Group By a.SupplierID
	Union
	Select EntityID	From [pur].[SupplierGroupsDetail] 
		Where GroupName='PROVEEDORES' and GroupID=@GroupID	and Include=1
)
GO

IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnGetSupplierGroupsDetail]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnGetSupplierGroupsDetail]
GO

Create Function [pur].[ufnGetSupplierGroupsDetail]
(
	@GroupID int
)
Returns Table
As
Return
(
	Select GroupName='PROVEEDORES',OrdNum=0,
		EntityID=a.SupplierID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [pur].[Suppliers] a
		Left Outer Join [pur].[SupplierGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='PROVEEDORES'
			and b.EntityID=a.SupplierID
		Where b.EntityID is not null
	Union
	Select GroupName='LOCALIDADES',OrdNum=0,
		EntityID=a.CityID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [gen].[Cities] a
		Left Outer Join [pur].[SupplierGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='LOCALIDADES'
			and b.EntityID=a.CityID
		Where b.EntityID is not null
	Union
	Select GroupName='TIPOS DE COMPRAS',OrdNum=1,
		EntityID=a.InvTypeID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [pur].[InvTypes] a
		Left Outer Join [pur].[SupplierGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='TIPOS DE COMPRAS'
			and b.EntityID=a.InvTypeID
	Union
	Select GroupName='TIPOS DE PROVEEDORES',OrdNum=2,
		EntityID=a.SuppTypeID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [pur].[SupplierTypes] a
		Left Outer Join [pur].[SupplierGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='TIPOS DE PROVEEDORES'
			and b.EntityID=a.SuppTypeID
	Union
	Select GroupName='FORMAS DE PAGO',OrdNum=3,
		EntityID=a.PayTypeID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [acc].[PaymentTypes] a
		Left Outer Join [pur].[SupplierGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='FORMAS DE PAGO'
			and b.EntityID=a.PayTypeID
	Union
	Select GroupName='PROVINCIAS',OrdNum=4,
		EntityID=a.ProvinceID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [gen].[Provinces] a
		Left Outer Join [pur].[SupplierGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='PROVINCIAS'
			and b.EntityID=a.ProvinceID
)
GO
