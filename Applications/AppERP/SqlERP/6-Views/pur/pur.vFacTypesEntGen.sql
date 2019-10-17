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
	Select FacTypeID,FacComID,FacAccID,FacExtID,Items=count(EntityID)
	From [pur].[FacTypesEnt]
	Group By FacTypeID,FacComID,FacAccID,FacExtID
	Having count(EntityID)>0
GO

Create View [pur].[vFacTypesEntCommercials]
As
	Select a.FacComID,b.PayTypeID,b.PayMethID,b.DaysExp,
		Name=rtrim(b.PayTypeName)+
		' - VTO: '+Convert(char(3),b.DaysExp)+' DIAS'+
		' - '+rtrim(b.PayMethName),
		Items=count(a.EntityID)
	From [pur].[FacTypesEnt] a
	Left Outer Join [pur].[vFacCommercials] b On a.FacComID=b.FacComID
	Group By a.FacComID,b.PayTypeID,b.PayTypeName,
		b.PayMethID,b.PayMethName,b.DaysExp
	Having count(EntityID)>0
GO

Create View [pur].[vFacTypesEntPayTypeDaysExp]
As
	Select b.PayTypeID,b.DaysExp,b.FDiscount,
		Name=rtrim(b.PayTypeName)+
		' - VTO: '+Convert(char(3),b.DaysExp)+' DIAS',
		Items=count(a.EntityID)
	From [pur].[FacTypesEnt] a
	Left Outer Join [pur].[vFacCommercials] b On a.FacComID=b.FacComID
	Group By b.PayTypeID,b.PayTypeName,b.DaysExp,b.FDiscount
	Having count(EntityID)>0
GO

Create View [pur].[vFacTypesEntPayType]
As
	Select b.PayTypeID,Name=rtrim(b.PayTypeName),
		Items=count(a.EntityID)
	From [pur].[FacTypesEnt] a
	Left Outer Join [pur].[vFacCommercials] b On a.FacComID=b.FacComID
	Group By b.PayTypeID,b.PayTypeName
	Having count(EntityID)>0
GO

Create View [pur].[vFacTypesEntPayMeth]
As
	Select b.PayMethID,Name=rtrim(b.PayMethName),
		Items=count(a.EntityID)
	From [pur].[FacTypesEnt] a
	Left Outer Join [pur].[vFacCommercials] b On a.FacComID=b.FacComID
	Group By b.PayMethID,b.PayMethName
	Having count(EntityID)>0
GO

Create View [pur].[vFacTypesEntDaysExp]
As
	Select Name='PLAZO: '+Convert(char(3),b.DaysExp)+' DIAS',
		b.DaysExp,
		Items=count(a.EntityID)
	From [pur].[FacTypesEnt] a
	Left Outer Join [pur].[vFacCommercials] b On a.FacComID=b.FacComID
	Group By b.DaysExp
	Having count(EntityID)>0
GO

Create View [pur].[vFacTypesEntAccounting]
As
	Select a.FacAccID,b.AccDeuID,b.AccAcrID,
		Name=rtrim(b.AccDeuName)+' - '+rtrim(b.AccAcrName)+
		' - GCIA: '+Convert(char(3),b.GciaTypeID),
		Items=count(a.EntityID)
	From [pur].[FacTypesEnt] a
	Left Outer Join [pur].[vFacAccounting] b On a.FacAccID=b.FacAccID
	Group By a.FacAccID,b.GciaTypeID,
		b.AccDeuID,b.AccDeuName,b.AccAcrID,b.AccAcrName
	Having count(EntityID)>0
GO

