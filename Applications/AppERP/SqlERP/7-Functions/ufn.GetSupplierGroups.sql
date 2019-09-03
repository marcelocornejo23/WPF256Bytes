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
	Select GroupID=@GroupID,GroupName='PROVEEDORES',OrdNum=0,
		EntityID=a.SupplierID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [pur].[Suppliers] a
		Left Outer Join [pur].[SupplierGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='PROVEEDORES'
			and b.EntityID=a.SupplierID
		Where b.EntityID is not null
	Union
	Select GroupID=@GroupID,GroupName='LOCALIDADES',OrdNum=0,
		EntityID=a.CityID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [gen].[Cities] a
		Left Outer Join [pur].[SupplierGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='LOCALIDADES'
			and b.EntityID=a.CityID
		Where b.EntityID is not null
	Union
	Select GroupID=@GroupID,GroupName='TIPOS DE COMPRAS',OrdNum=1,
		EntityID=a.InvTypeID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [pur].[InvTypes] a
		Left Outer Join [pur].[SupplierGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='TIPOS DE COMPRAS'
			and b.EntityID=a.InvTypeID
	Union
	Select GroupID=@GroupID,GroupName='TIPOS DE PROVEEDORES',OrdNum=2,
		EntityID=a.SuppTypeID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [pur].[SupplierTypes] a
		Left Outer Join [pur].[SupplierGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='TIPOS DE PROVEEDORES'
			and b.EntityID=a.SuppTypeID
	Union
	Select GroupID=@GroupID,GroupName='FORMAS DE PAGO',OrdNum=3,
		EntityID=a.PayTypeID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [acc].[PaymentTypes] a
		Left Outer Join [pur].[SupplierGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='FORMAS DE PAGO'
			and b.EntityID=a.PayTypeID
	Union
	Select GroupID=@GroupID,GroupName='PROVINCIAS',OrdNum=4,
		EntityID=a.ProvinceID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [gen].[Provinces] a
		Left Outer Join [pur].[SupplierGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='PROVINCIAS'
			and b.EntityID=a.ProvinceID
)
GO
