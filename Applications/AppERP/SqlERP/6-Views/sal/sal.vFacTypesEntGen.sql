IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntGeneral' and type='v')
	DROP VIEW [sal].[vFacTypesEntGeneral]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntAccounting' and type='v')
	DROP VIEW [sal].[vFacTypesEntAccounting]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntCommissions' and type='v')
	DROP VIEW [sal].[vFacTypesEntCommissions]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntCommercials' and type='v')
	DROP VIEW [sal].[vFacTypesEntCommercials]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntPayTypeDaysExp' and type='v')
	DROP VIEW [sal].[vFacTypesEntPayTypeDaysExp]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntPayType' and type='v')
	DROP VIEW [sal].[vFacTypesEntPayType]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntPayMeth' and type='v')
	DROP VIEW [sal].[vFacTypesEntPayMeth]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntDaysExp' and type='v')
	DROP VIEW [sal].[vFacTypesEntDaysExp]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntFDiscount' and type='v')
	DROP VIEW [sal].[vFacTypesEntFDiscount]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntAccounting' and type='v')
	DROP VIEW [sal].[vFacTypesEntAccounting]
GO

Create View [sal].[vFacTypesEntGeneral]
As
	Select a.FacTypeID,a.FacComID,a.FacAccID,a.FacDocID,a.FacSalID,a.FacExtID,
		ItemsA=sum(case when b.Active=0 then 0 else 1 end),
		ItemsI=sum(case when b.Active=1 then 0 else 1 end)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[Customers] b On a.EntityID=b.CustomerID
	Group By a.FacTypeID,a.FacComID,a.FacAccID,a.FacDocID,a.FacSalID,a.FacExtID
	Having count(a.EntityID)>0
GO

Create View [sal].[vFacTypesEntPayTypeDaysExp]
As
	Select FilterID=Right('00'+Convert(varchar(2),b.PayTypeID),2)+
		Right('00'+Convert(varchar(3),b.DaysExp),3)+
		Convert(char(1),b.FDiscount),
		Name=case when rtrim(b.PayTypeName)='' then 'SIN DEFINIR' else + rtrim(b.PayTypeName) end+
		' - VTO: '+str(b.DaysExp,3)+' DIAS'+
		case when b.FDiscount=1 then ' - DTOFINC' else '' end,
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end),
		b.PayTypeName,b.DaysExp,b.FDiscount
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Left Outer Join [sal].[Customers] c On a.EntityID=c.CustomerID
	Group By b.PayTypeID,b.PayTypeName,b.DaysExp,b.FDiscount
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntPayType]
As
	Select b.PayTypeID,Name=case when rtrim(b.PayTypeName)='' then 'SIN DEFINIR' else + rtrim(b.PayTypeName) end,
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Left Outer Join [sal].[Customers] c On a.EntityID=c.CustomerID
	Group By b.PayTypeID,b.PayTypeName
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntPayMeth]
As
	Select b.PayMethID,Name=case when rtrim(b.PayMethName)='' then 'SIN DEFINIR' else + rtrim(b.PayMethName) end,
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Left Outer Join [sal].[Customers] c On a.EntityID=c.CustomerID
	Group By b.PayMethID,b.PayMethName
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntDaysExp]
As
	Select b.DaysExp,Name='PLAZO: '+str(b.DaysExp,3)+' DIAS',
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Left Outer Join [sal].[Customers] c On a.EntityID=c.CustomerID
	Group By b.DaysExp
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntFDiscount]
As
	Select FilterID=case when b.FDiscount=0 then 1 else 0 end,
		Name='DESCUENTO FINANCIERO: '+
		case when b.FDiscount=1 then '(SI)' else '(NO)' end,
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Left Outer Join [sal].[Customers] c On a.EntityID=c.CustomerID
	Group By b.FDiscount
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntCommissions]
As
	Select FilterID=a.FacSalID,
		Name=isnull(c.Name,'SIN ASIGNAR'),
		ItemsA=sum(case when d.Active=0 then 0 else 1 end),
		ItemsI=sum(case when d.Active=1 then 0 else 1 end)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[FacCommissions] b On a.FacSalID=b.FacSalID
	Left Outer Join [sal].[SalesPersons] c On b.SPersonID=c.SPersonID
	Left Outer Join [sal].[Customers] d On a.EntityID=d.CustomerID
	Group By a.FacSalID,b.SPersonID,c.Name
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntAccounting]
As
	Select FilterID=Right('00000'+Convert(varchar(5),a.FacAccID),5)+
		b.AccAcrID+b.AccDeuID,
		Name=rtrim(b.AccAcrName)+
		' - '+rtrim(b.AccDeuName),
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacAccounting] b On a.FacAccID=b.FacAccID
	Left Outer Join [sal].[Customers] c On a.EntityID=c.CustomerID
	Group By a.FacAccID,
		b.AccDeuID,b.AccDeuName,b.AccAcrID,b.AccAcrName
	Having count(EntityID)>0
GO

IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntCommercials' and type='v')
	DROP VIEW [sal].[vFacTypesEntCommercials]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntPriceList' and type='v')
	DROP VIEW [sal].[vFacTypesEntPriceList]
GO

Create View [sal].[vFacTypesEntCommercials]
As
	Select FilterID=Right('00000'+Convert(varchar(5),a.FacComID),5)+
		Right('00'+Convert(varchar(2),b.PayTypeID),2)+
		Right('00'+Convert(varchar(2),b.PayMethID),2)+
		Right('00'+Convert(varchar(3),b.DaysExp),3),
		Name=case when rtrim(b.PayTypeName)='' then 'SIN DEFINIR' else + rtrim(b.PayTypeName) end+
		' - VTO: '+str(b.DaysExp,3)+' DIAS'+
		case when b.FDiscount=1 then ' - DTOFINC' else '' end+
		' - '+rtrim(b.PayMethName),
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end),
		b.PayTypeName,b.PayMethName,b.DaysExp,b.FDiscount
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Left Outer Join [sal].[Customers] c On a.EntityID=c.CustomerID
	Group By a.FacComID,b.PayTypeID,b.PayTypeName,b.PayMethID,b.PayMethName,
		b.DaysExp,b.FDiscount
	Having count(EntityID)>0
GO

