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
				(z.GroupName='TIPOS DE COMPRAS' and a.InvTypeID=z.EntityID) or 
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
						(z.GroupName='TIPOS DE COMPRAS' and a.InvTypeID=z.EntityID) or 
						(z.GroupName='LOCALIDADES' and a.CityID=z.EntityID) or
						(z.GroupName='PROVINCIAS' and b.ProvinceID=z.EntityID))
					and z.Include=0
				Where z.Include Is Not Null)
)
GO
