IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnGetGroupAccess]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnGetGroupAccess]
GO

Create Function [pur].[ufnGetGroupAccess]
	(
		@UserGroupID int,@UserProfileID int
	)
Returns Table
As
Return
(	
	Select UserGroupID=@UserGroupID,UserProfileID=@UserProfileID,
		GroupName='TIPOS DE PROVEEDORES',
		EntityID=a.SuppTypeID,EntityName=a.Name,
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [pur].[SupplierTypes] a
		Left Outer Join [pur].[GroupAccess] b On b.GroupName='TIPOS DE PROVEEDORES'
			and b.UserGroupID=@UserGroupID 
			and b.UserProfileID=@UserProfileID
			and a.SuppTypeID=b.EntityID
	Union
	Select UserGroupID=@UserGroupID,UserProfileID=@UserProfileID,
		GroupName='PROVEEDORES',
		EntityID=a.SupplierID,EntityName=a.Name,
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [pur].[Suppliers] a
		Left Outer Join [pur].[GroupAccess] b On b.GroupName='PROVEEDORES'
			and b.UserGroupID=@UserGroupID 
			and b.UserProfileID=@UserProfileID
			and a.SupplierID=b.EntityID
		Where b.EntityID is not null
)
GO

