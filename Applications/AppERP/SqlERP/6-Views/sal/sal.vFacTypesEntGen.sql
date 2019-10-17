IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntGeneral' and type='v')
	DROP VIEW [sal].[vFacTypesEntGeneral]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntAccounting' and type='v')
	DROP VIEW [pur].[vFacTypesEntAccounting]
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
GO

Create View [sal].[vFacTypesEntGeneral]
As
	Select FacTypeID,FacComID,FacAccID,FacDocID,FacSalID,FacExtID,Items=count(EntityID)
	From [sal].[FacTypesEnt]
	Group By FacTypeID,FacComID,FacAccID,FacDocID,FacSalID,FacExtID
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntPayTypeDaysExp]
As
	Select b.PayTypeID,b.DaysExp,b.FDiscount,
		Name=rtrim(b.PayTypeName)+
		' - VTO: '+Convert(char(3),b.DaysExp)+' DIAS'+
		case when b.FDiscount=1 then ' - DTOFINC' else '' end,
		Items=count(a.EntityID)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Group By b.PayTypeID,b.PayTypeName,b.DaysExp,b.FDiscount
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntPayType]
As
	Select b.PayTypeID,Name=rtrim(b.PayTypeName),
		Items=count(a.EntityID)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Group By b.PayTypeID,b.PayTypeName
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntPayMeth]
As
	Select b.PayMethID,Name=rtrim(b.PayMethName),
		Items=count(a.EntityID)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Group By b.PayMethID,b.PayMethName
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntDaysExp]
As
	Select Name='PLAZO: '+Convert(char(3),b.DaysExp)+' DIAS',
		b.DaysExp,
		Items=count(a.EntityID)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Group By b.DaysExp
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntFDiscount]
As
	Select Name='DESCUENTO FINANCIERO: '+
		case when b.FDiscount=1 then '(SI)' else '(NO)' end,
		b.FDiscount,
		Items=count(a.EntityID)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Group By b.FDiscount
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntCommissions]
As
	Select a.FacSalID,b.SPersonID,SPersonName=isnull(c.Name,''),Items=count(a.EntityID)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[FacCommissions] b On a.FacSalID=b.FacSalID
	Left Outer Join [sal].[SalesPersons] c On b.SPersonID=c.SPersonID
	Group By a.FacSalID,b.SPersonID,c.Name
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntCommercials]
As
	Select a.FacComID,b.PayTypeID,b.PayMethID,b.DaysExp,b.FDiscount,
		Name=rtrim(b.PayTypeName)+
		' - VTO: '+Convert(char(3),b.DaysExp)+' DIAS'+
		case when b.FDiscount=1 then ' - DTOFINC' else '' end+
		' - '+rtrim(b.PayMethName),
		Items=count(a.EntityID)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Group By a.FacComID,b.PayTypeID,b.PayTypeName,b.PayMethID,b.PayMethName,
		b.DaysExp,b.FDiscount
	Having count(EntityID)>0
GO




