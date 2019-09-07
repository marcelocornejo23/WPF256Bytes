IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnGetProductGroups]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pro].[ufnGetProductGroups]
GO

Create Function [pro].[ufnGetProductGroups]
(
	@GroupID int
)
Returns Table
As
Return
(	
	Select a.ProductID From [pro].[Products] a
		Left Outer Join [pro].[ProductGroupsDetail] z On z.GroupID=@GroupID
			and ((z.GroupName='PRODUCTOS' and a.ProductID=z.EntityID) or  
				(z.GroupName='TIPOS DE CONSERVACION' and a.CTempID=z.EntityID) or 
				(z.GroupName='TIPOS DE PRODUCTOS' and a.PTypeID=z.EntityID) or 
				(z.GroupName='LABORATORIOS' and a.LaboratoryID=z.EntityID) or
				(z.GroupName='DROGAS' and a.DrugID=z.EntityID))
			and z.Include=1
		Where (z.Include Is Not Null OR (Select Count(EntityID) From [pro].[ProductGroupsDetail] Where GroupID=@GroupID and Include=1)=0)
			and a.ProductID Not In (Select a.ProductID From [pro].[Products] a
				Left Outer Join [pro].[ProductGroupsDetail] z On z.GroupID=@GroupID
					and ((z.GroupName='PRODUCTOS' and a.ProductID=z.EntityID) or  
						(z.GroupName='TIPOS DE CONSERVACION' and a.CTempID=z.EntityID) or 
						(z.GroupName='TIPOS DE PRODUCTOS' and a.PTypeID=z.EntityID) or 
						(z.GroupName='LABORATORIOS' and a.LaboratoryID=z.EntityID) or
						(z.GroupName='DROGAS' and a.DrugID=z.EntityID))
					and z.Include=0
				Where z.Include Is Not Null)
			and a.ProductID Not In (Select a.ProductID From [pro].[Products] a
				Left Outer Join [pro].[ProductGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='TIPOS DE CONSERVACION' and a.CTempID=z.EntityID and z.Include=1
				Where z.Include Is Null
				and (Select Count(EntityID) From [pro].[ProductGroupsDetail] Where GroupID=@GroupID and GroupName='TIPOS DE CONSERVACION' and Include=1)>0)
			and a.ProductID Not In (Select a.ProductID From [pro].[Products] a
				Left Outer Join [pro].[ProductGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='TIPOS DE PRODUCTOS' and a.PTypeID=z.EntityID and z.Include=1
				Where z.Include Is Null
				and (Select Count(EntityID) From [pro].[ProductGroupsDetail] Where GroupID=@GroupID and GroupName='TIPOS DE PRODUCTOS' and Include=1)>0)
			and a.ProductID Not In (Select a.ProductID From [pro].[Products] a
				Left Outer Join [pro].[ProductGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='LABORATORIOS' and a.LaboratoryID=z.EntityID and z.Include=1
				Where z.Include Is Null
				and (Select Count(EntityID) From [pro].[ProductGroupsDetail] Where GroupID=@GroupID and GroupName='LABORATORIOS' and Include=1)>0)
			and a.ProductID Not In (Select a.ProductID From [pro].[Products] a
				Left Outer Join [pro].[ProductGroupsDetail] z On z.GroupID=@GroupID
					and z.GroupName='DROGAS' and a.DrugID=z.EntityID and z.Include=1
				Where z.Include Is Null
				and (Select Count(EntityID) From [pro].[ProductGroupsDetail] Where GroupID=@GroupID and GroupName='DROGAS' and Include=1)>0)
	Group By a.ProductID
	Union
	Select EntityID	From [pro].[ProductGroupsDetail]
		Where GroupName='PRODUCTOS' and GroupID=@GroupID	and Include=1
)
GO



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
	Select GroupName='PRODUCTOS',OrdNum=0,
		EntityID=a.ProductID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [pro].[Products] a
		Left Outer Join [pro].[ProductGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='PRODUCTOS'
			and b.EntityID=a.ProductID
		Where b.EntityID is not null
	Union
	Select GroupName='LABORATORIOS',OrdNum=0,
		EntityID=a.LaboratoryID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [alf].[Laboratories] a
		Left Outer Join [pro].[ProductGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='LABORATORIOS'
			and b.EntityID=a.LaboratoryID
		Where b.EntityID is not null
	Union
	Select GroupName='DROGAS',OrdNum=0,
		EntityID=a.DrugID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [alf].[Drugs] a
		Left Outer Join [pro].[ProductGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='DROGAS'
			and b.EntityID=a.DrugID
		Where b.EntityID is not null
	Union
	Select GroupName='TIPOS DE PRODUCTOS',OrdNum=1,
		EntityID=a.PTypeID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [pro].[ProductTypes] a
		Left Outer Join [pro].[ProductGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='TIPOS DE PRODUCTOS'
			and b.EntityID=a.PTypeID
	Union
	Select GroupName='TIPO DE CONSERVACION',OrdNum=2,
		EntityID=a.CTempID,EntityName=a.Name,
		b.Include,Exclude=case when b.Include=0 then 1 else null end
		From [pro].[ConservationTemps] a
		Left Outer Join [pro].[ProductGroupsDetail] b On GroupID=@GroupID
			and b.GroupName='TIPO DE CONSERVACION'
			and b.EntityID=a.CTempID
)
GO
