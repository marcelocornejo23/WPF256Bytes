IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnGetUserSuppRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnGetUserSuppRestrictions]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnGetUserSTypRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnGetUserSTypRestrictions]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnGetUserInvTRestrictions]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnGetUserInvTRestrictions]
GO

Create Function [pur].[ufnGetUserSuppRestrictions]
	(
		@UserLog varchar(20)
	)
Returns Table
As
Return
(	Select SupplierID From 
	(
		Select Distinct SupplierID From [pur].[Suppliers] Where InvTypeID In 
			(Select InvTypeID From [pur].[InvTypes] a
				Left Outer Join [pur].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='TIPOS DE COMPRAS' 
					and a.InvTypeID=b.EntityID
				Where b.UnLocked=0
			Union
			Select InvTypeID From [pur].[InvTypes] a
				Left Outer Join [pur].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='TIPOS DE COMPRAS' 
					and a.InvTypeID=b.EntityID
					and b.UnLocked=1
				Left Outer Join [pur].[UserAccess] c On c.UserName=@UserLog
					and c.GroupName='TIPOS DE COMPRAS' 
					and c.UnLocked=1
				Where b.UserName Is Null and c.UnLocked=1)
		Union
		Select Distinct SupplierID From [pur].[Suppliers] Where SuppTypeID In 
			(Select SuppTypeID From [pur].[SupplierTypes] a
				Left Outer Join [pur].[UserAccess] b On b.UserName=@UserLog
					and b.GroupName='TIPOS DE PROVEEDORES' 
					and a.SuppTypeID=b.EntityID
				Where b.UnLocked=0
			Union
			Select SuppTypeID From [pur].[SupplierTypes] a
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

Create Function [pur].[ufnGetUserSTypRestrictions]
	(
		@UserLog varchar(20)
	)
Returns Table
As
Return
(	Select SuppTypeID From 
	(
		(Select SuppTypeID From [pur].[SupplierTypes] a
			Left Outer Join [pur].[UserAccess] b On b.UserName=@UserLog
				and b.GroupName='TIPOS DE PROVEEDORES' 
				and a.SuppTypeID=b.EntityID
			Where b.UnLocked=0
		Union
		Select SuppTypeID From [pur].[SupplierTypes] a
			Left Outer Join [pur].[UserAccess] b On b.UserName=@UserLog
				and b.GroupName='TIPOS DE PROVEEDORES' 
				and a.SuppTypeID=b.EntityID
				and b.UnLocked=1
			Left Outer Join [pur].[UserAccess] c On c.UserName=@UserLog
				and c.GroupName='TIPOS DE PROVEEDORES' 
				and c.UnLocked=1
			Where b.UserName Is Null and c.UnLocked=1)
	) z
)
GO

Create Function [pur].[ufnGetUserInvTRestrictions]
	(
		@UserLog varchar(20)
	)
Returns Table
As
Return
(	Select InvTypeID From 
	(
		(Select InvTypeID From [pur].[InvTypes] a
			Left Outer Join [pur].[UserAccess] b On b.UserName=@UserLog
				and b.GroupName='TIPOS DE COMPRAS' 
				and a.InvTypeID=b.EntityID
			Where b.UnLocked=0
		Union
		Select InvTypeID From [pur].[InvTypes] a
			Left Outer Join [pur].[UserAccess] b On b.UserName=@UserLog
				and b.GroupName='TIPOS DE COMPRAS' 
				and a.InvTypeID=b.EntityID
				and b.UnLocked=1
			Left Outer Join [pur].[UserAccess] c On c.UserName=@UserLog
				and c.GroupName='TIPOS DE COMPRAS' 
				and c.UnLocked=1
			Where b.UserName Is Null and c.UnLocked=1)
	) z
)
GO
