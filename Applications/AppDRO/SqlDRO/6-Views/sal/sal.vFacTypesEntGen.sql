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
		Right('00'+Convert(varchar(3),b.DaysExp),3)+
		Right('00'+Convert(varchar(2),b.PListID),2),
		Name=case when rtrim(b.PayTypeName)='' then 'SIN DEFINIR' else + rtrim(b.PayTypeName) end+
		' - VTO: '+str(b.DaysExp,3)+' DIAS'+
		case when b.FDiscount=1 then ' - (DF)' else '' end+
		case when b.PListID>0 then ' - LISTA '+Right('00'+Convert(varchar(2),b.PListID),2) else '' end+
		' - '+rtrim(b.PayMethName),
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end),
		b.PayTypeName,b.PayMethName,b.DaysExp,b.FDiscount,b.PListID
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Left Outer Join [sal].[Customers] c On a.EntityID=c.CustomerID
	Group By a.FacComID,b.PayTypeID,b.PayTypeName,b.PayMethID,b.PayMethName,
		b.DaysExp,b.FDiscount,b.PListID
	Having count(EntityID)>0
GO

Create View [sal].[vFacTypesEntPriceList]
As
	Select b.PListID,Name=case when c.Name is null then 'SIN ASIGNAR' else c.Name end,
		ItemsA=sum(case when c.Active=0 then 0 else 1 end),
		ItemsI=sum(case when c.Active=1 then 0 else 1 end)
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Left Outer Join sal.PriceList c On b.PListID=c.PListID
	Left Outer Join [sal].[Customers] d On a.EntityID=d.CustomerID
	Group By b.PListID,c.Name
	Having count(EntityID)>0
GO
