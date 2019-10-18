IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntGeneral' and type='v')
	DROP VIEW [pur].[vFacTypesEntGeneral]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntCommercials' and type='v')
	DROP VIEW [pur].[vFacTypesEntCommercials]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntPayTypeDaysExp' and type='v')
	DROP VIEW [pur].[vFacTypesEntPayTypeDaysExp]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntPayType' and type='v')
	DROP VIEW [pur].[vFacTypesEntPayType]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntPayMeth' and type='v')
	DROP VIEW [pur].[vFacTypesEntPayMeth]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntDaysExp' and type='v')
	DROP VIEW [pur].[vFacTypesEntDaysExp]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntAccounting' and type='v')
	DROP VIEW [pur].[vFacTypesEntAccounting]
GO


Create View [pur].[vFacTypesEntGeneral]
As
	Select a.FacTypeID,a.FacComID,a.FacAccID,a.FacExtID,
		ItemsA=sum(case when b.Active=0 then 0 else 1 end),
		ItemsI=sum(case when b.Active=1 then 0 else 1 end)
	From [pur].[FacTypesEnt] a
	Left Outer Join [pur].[Suppliers] b On a.EntityID=b.SupplierID
	Group By a.FacTypeID,a.FacComID,a.FacAccID,a.FacExtID
	Having count(EntityID)>0
GO

Create View [pur].[vFacTypesEntCommercials]
As
	Select FilterID=Right('00000'+Convert(varchar(5),a.FacComID),5)+
		Right('00'+Convert(varchar(2),b.PayTypeID),2)+
		Right('00'+Convert(varchar(2),b.PayMethID),2)+
		Right('00'+Convert(varchar(3),b.DaysExp),3),
		Name=case when rtrim(b.PayTypeName)='' then 'SIN DEFINIR' else + rtrim(b.PayTypeName) end+
		' - VTO: '+str(b.DaysExp,3)+' DIAS'+
		' - '+rtrim(b.PayMethName),
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end),
		b.PayTypeName,b.PayMethName,b.DaysExp
	From [pur].[FacTypesEnt] a
	Left Outer Join [pur].[vFacCommercials] b On a.FacComID=b.FacComID
	Left Outer Join [pur].[Suppliers] c On a.EntityID=c.SupplierID
	Group By a.FacComID,b.PayTypeID,b.PayTypeName,
		b.PayMethID,b.PayMethName,b.DaysExp
	Having count(EntityID)>0
GO
                   
Create View [pur].[vFacTypesEntPayTypeDaysExp]
As
	Select FilterID=Right('00'+Convert(varchar(2),b.PayTypeID),2)+
		Right('00'+Convert(varchar(3),b.DaysExp),3)+
		Convert(char(1),b.FDiscount),
		Name=case when rtrim(b.PayTypeName)='' then 'SIN DEFINIR' else + rtrim(b.PayTypeName) end+
		' - VTO: '+str(b.DaysExp,3)+' DIAS',
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end),
		b.PayTypeName,b.DaysExp
	From [pur].[FacTypesEnt] a
	Left Outer Join [pur].[vFacCommercials] b On a.FacComID=b.FacComID
	Left Outer Join [pur].[Suppliers] c On a.EntityID=c.SupplierID
	Group By b.PayTypeID,b.PayTypeName,b.DaysExp,b.FDiscount
	Having count(EntityID)>0
GO

Create View [pur].[vFacTypesEntPayType]
As
	Select b.PayTypeID,Name=case when rtrim(b.PayTypeName)='' then 'SIN DEFINIR' else + rtrim(b.PayTypeName) end,
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end)
	From [pur].[FacTypesEnt] a
	Left Outer Join [pur].[vFacCommercials] b On a.FacComID=b.FacComID
	Left Outer Join [pur].[Suppliers] c On a.EntityID=c.SupplierID
	Group By b.PayTypeID,b.PayTypeName
	Having count(EntityID)>0
GO

Create View [pur].[vFacTypesEntPayMeth]
As
	Select b.PayMethID,Name=case when rtrim(b.PayMethName)='' then 'SIN DEFINIR' else + rtrim(b.PayMethName) end,
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end)
	From [pur].[FacTypesEnt] a
	Left Outer Join [pur].[vFacCommercials] b On a.FacComID=b.FacComID
	Left Outer Join [pur].[Suppliers] c On a.EntityID=c.SupplierID
	Group By b.PayMethID,b.PayMethName
	Having count(EntityID)>0
GO

Create View [pur].[vFacTypesEntDaysExp]
As
	Select b.DaysExp,Name='PLAZO: '+str(b.DaysExp,3)+' DIAS',
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end)
	From [pur].[FacTypesEnt] a
	Left Outer Join [pur].[vFacCommercials] b On a.FacComID=b.FacComID
	Left Outer Join [pur].[Suppliers] c On a.EntityID=c.SupplierID
	Group By b.DaysExp
	Having count(EntityID)>0
GO

Create View [pur].[vFacTypesEntAccounting]
As
	Select FilterID=Right('00000'+Convert(varchar(5),a.FacAccID),5)+
		b.AccAcrID+b.AccDeuID,
		Name=rtrim(b.AccAcrName)+
		' - GCIA: '+Convert(char(3),b.GciaTypeID)+
		' - '+rtrim(b.AccDeuName),
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end)
	From [pur].[FacTypesEnt] a
	Left Outer Join [pur].[vFacAccounting] b On a.FacAccID=b.FacAccID
	Left Outer Join [pur].[Suppliers] c On a.EntityID=c.SupplierID
	Group By a.FacAccID,b.GciaTypeID,
		b.AccDeuID,b.AccDeuName,b.AccAcrID,b.AccAcrName
	Having count(EntityID)>0
GO
