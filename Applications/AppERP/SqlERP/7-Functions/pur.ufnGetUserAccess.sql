IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnGetUserAccess]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnGetUserAccess]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnGetUserRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnGetUserRestrictions]
GO

Create Function [pur].[ufnGetUserAccess]
	(
		@UserName varchar(20)
	)
Returns Table
As
Return
(	
	Select UserName=@UserName,GroupName='TIPOS DE PROVEEDORES',
		EntityID=a.SuppTypeID,EntityName=a.Name,
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [pur].[SupplierTypes] a
		Left Outer Join [pur].[UserAccess] b On b.GroupName='TIPOS DE PROVEEDORES'
			and b.UserName=@UserName and a.SuppTypeID=b.EntityID
	Union
	Select UserName=@UserName,GroupName='PROVEEDORES',
		EntityID=a.SupplierID,EntityName=a.Name,
		b.UnLocked,Locked=case when b.UnLocked=0 then 1 
		when b.UnLocked=1 then 0 else null end
		From [pur].[Suppliers] a
		Left Outer Join [pur].[UserAccess] b On b.GroupName='PROVEEDORES'
			and b.UserName=@UserName and a.SupplierID=b.EntityID
		Where b.EntityID is not null
)
GO

Create Function [pur].[ufnGetUserRestrictions]
	(
		@UserLog varchar(20)
	)
Returns Table
As
Return
(	Select SupplierID From 
	(
		Select Distinct SupplierID From [pur].[Suppliers] Where SuppTypeID In 
			(Select SuppTypeID From [pur].[SupplierTypes] a
				Left Outer Join [pur].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='TIPOS DE PROVEEDORES' 
					and a.SuppTypeID=b.EntityID
					and b.UnLocked=1
				Left Outer Join [pur].[UserAccess] c On c.UserName=@UserLog
					and c.GroupName='TIPOS DE PROVEEDORES' 
					and c.UnLocked=1
				Where b.UserName Is Null and c.UnLocked=1)
		Union
		Select SupplierID From [pur].[Suppliers] a
			Left Outer Join [pur].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='PROVEEDORES' 
					and a.SupplierID=b.EntityID
					and b.UnLocked=0
				Where b.UserName Is Not Null
	) z
	Where SupplierID Not In 
		(Select SupplierID From [pur].[Suppliers] a
			Left Outer Join [pur].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='PROVEEDORES' 
					and a.SupplierID=b.EntityID
					and b.UnLocked=1
				Where b.UserName Is Not Null)
)
GO