IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntCommercials' and type='v')
	DROP VIEW [sal].[vFacTypesEntCommercials]
IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntPriceList' and type='v')
	DROP VIEW [sal].[vFacTypesEntPriceList]
GO

Create View [sal].[vFacTypesEntCommercials]
As
	Select a.FacComID,b.PayTypeID,b.PayMethID,b.DaysExp,b.FDiscount,b.PListID,
		Name=rtrim(b.PayTypeName)+
		' - VTO: '+Convert(char(3),b.DaysExp)+' DIAS'+
		case when b.FDiscount=1 then ' - DTOFINC' else '' end+
		case when b.PListID>0 then ' - LISTA '+Right('00'+Convert(varchar(2),b.PListID),2) else '' end+
		' - '+rtrim(b.PayMethName),
		Items=count(a.EntityID)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Group By a.FacComID,b.PayTypeID,b.PayTypeName,b.PayMethID,b.PayMethName,
		b.DaysExp,b.FDiscount,b.PListID
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntPriceList]
As
	Select b.PListID,Name=case when c.Name is null then 'SIN ASIGNAR' else c.Name end,
		Items=count(a.EntityID)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Left Outer Join sal.PriceList c On b.PListID=c.PListID
	Group By b.PListID,c.Name
	Having count(EntityID)>0
GO
