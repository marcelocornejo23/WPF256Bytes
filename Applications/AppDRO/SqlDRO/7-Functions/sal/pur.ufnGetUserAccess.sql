IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnGetUserAccess]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnGetUserAccess]
GO

Create Function [pur].[ufnGetUserAccess]
	(
		@UserName varchar(20)
	)
Returns Table
As
Return
(	
	Select UserName=@UserName,GroupName='TIPOS DE COMPRAS',
		EntityID=a.InvTypeID,EntityName=a.Name,IsCustom=isnull(b.IsCustom,0),
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [pur].[InvTypes] a
		Left Outer Join [pur].[UserAccess] b On b.GroupName='TIPOS DE COMPRAS'
			and b.UserName=@UserName and a.InvTypeID=b.EntityID
	Union
	Select UserName=@UserName,GroupName='TIPOS DE PROVEEDORES',
		EntityID=a.SuppTypeID,EntityName=a.Name,IsCustom=isnull(b.IsCustom,0),
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [pur].[SupplierTypes] a
		Left Outer Join [pur].[UserAccess] b On b.GroupName='TIPOS DE PROVEEDORES'
			and b.UserName=@UserName and a.SuppTypeID=b.EntityID
	Union
	Select UserName=@UserName,GroupName='PROVEEDORES',
		EntityID=a.SupplierID,EntityName=a.Name,IsCustom=isnull(b.IsCustom,0),
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [pur].[Suppliers] a
		Left Outer Join [pur].[UserAccess] b On b.GroupName='PROVEEDORES'
			and b.UserName=@UserName and a.SupplierID=b.EntityID
		Where b.EntityID is not null
)
GO
