IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnGetProductGroupsDetail]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pro].[ufnGetProductGroupsDetail]
GO

Create Function [pro].[ufnGetProductGroupsDetail]
(
	@GroupID int
)
Returns Table
As
Return
(
	Select GroupID=@GroupID,GroupName='PRODUCTOS',OrdNum=0,
		EntityID=a.ProductID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [pro].[Products] a
		Left Outer Join [pro].[ProductGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='PRODUCTOS'
			and b.EntityID=a.ProductID
		Where b.EntityID is not null
	Union
	Select GroupID=@GroupID,GroupName='LABORATORIOS',OrdNum=0,
		EntityID=a.LaboratoryID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [alf].[Laboratories] a
		Left Outer Join [pro].[ProductGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='LABORATORIOS'
			and b.EntityID=a.LaboratoryID
		Where b.EntityID is not null
	Union
	Select GroupID=@GroupID,GroupName='DROGAS',OrdNum=0,
		EntityID=a.DrugID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [alf].[Drugs] a
		Left Outer Join [pro].[ProductGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='DROGAS'
			and b.EntityID=a.DrugID
		Where b.EntityID is not null
	Union
	Select GroupID=@GroupID,GroupName='TIPOS DE PRODUCTOS',OrdNum=1,
		EntityID=a.PTypeID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [pro].[ProductTypes] a
		Left Outer Join [pro].[ProductGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='TIPOS DE COMPRAS'
			and b.EntityID=a.PTypeID
	Union
	Select GroupID=@GroupID,GroupName='TIPO DE CONSERVACION',OrdNum=2,
		EntityID=a.CTempID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [pro].[ConservationTemps] a
		Left Outer Join [pro].[ProductGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='TIPO DE CONSERVACION'
			and b.EntityID=a.CTempID
)
GO
