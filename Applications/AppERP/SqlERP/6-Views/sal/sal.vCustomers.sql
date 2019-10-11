IF EXISTS(SELECT 1 from sys.views where name='vCustomers' and type='v')
	DROP VIEW [sal].[vCustomers]
GO

Create View [sal].[vCustomers]
As
	Select a.Customerid,a.name,a.active,a.enabled,a.custtypeid,
		a.admdoc,a.taxname,a.cuit,a.ivaid,IvaName=isnull(d.Name,''),
		a.gciatypeid,a.gciainsc,a.ingbtypeid,a.ingbinsc,
		a.addressstreet,a.addressnumber,a.addressfloor,
		a.addressnote,a.cityid,a.postalcode,
		ProvCode=isnull(b.ProvCode,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		a.email,a.phone,a.fax,a.contact,a.schedule,a.note,a.OwnChecks,
		a.LimCredCtr,a.LimCredInv,a.LimCredVal,a.LimCredDay,
		a.upduser,a.upddate,a.creuser,a.credate,
		Vacations=case when a.VacationsDateIni is not null and a.VacationsDateEnd is not null
			and Convert(varchar(8),GetDate(),112)>=Convert(varchar(8),a.VacationsDateIni,112)
			and Convert(varchar(8),GetDate(),112)<=Convert(varchar(8),a.VacationsDateEnd,112)
			then 1 else 0 end,a.VacationsDateIni,a.VacationsDateEnd,
		a.NoteInv,a.CustPayID,CustPayName=isnull(c.Name,''),
		PayTypeID=isnull(z.PayTypeID,0),PayTypeName=isnull(z.PayTypeName,''),
		PayMethID=isnull(z.PayMethID,0),PayMethName=isnull(z.PayMethName,''),
		DaysExp=isnull(z.DaysExp,0),
		AccDeuID=isnull(z.AccDeuID,''),AccDeuName=isnull(z.AccDeuName,''),
		AccAcrID=isnull(z.AccAcrID,''),AccAcrName=isnull(z.AccAcrName,''),
		SPersonID=isnull(z.SPersonID,0),PerSale=isnull(z.PerSale,0),PerPaid=isnull(z.PerPaid,0)
		From [sal].[Customers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [sal].[Customers] c On a.CustPayID=c.CustomerID 
		Left Outer Join [acc].[Iva] d On a.IvaID=d.IvaID
		Left Outer Join [sal].[vFacTypesDef] y On a.CustomerID=y.EntityID
		Left Outer Join [sal].[vFacTypesEnt] z On y.EntityID=z.EntityID 
			and y.FacTypeID=z.FacTypeID and y.Description=z.Description
GO